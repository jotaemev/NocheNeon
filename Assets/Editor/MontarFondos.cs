using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

// Herramienta de un solo uso: configura los PNG y monta las capas de fondo en la escena abierta.
public static class MontarFondos
{
    struct Capa { public string nombre; public float dist; public float baseImg; public float factor; public int orden; }

    [MenuItem("NocheNeon/Montar fondos en la escena")]
    static void Montar()
    {
        string escena = EditorSceneManager.GetActiveScene().name;
        string pre = escena == "Nivel1" ? "n1" : escena == "Nivel2" ? "n2" : null;
        if (pre == null) { Debug.LogError("Abre Nivel1 o Nivel2"); return; }

        // 1) importacion: Sprite, Repeat, FullRect, sin compresion
        foreach (string g in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Fondos/Capas" }))
        {
            string p = AssetDatabase.GUIDToAssetPath(g);
            var ti = (TextureImporter)AssetImporter.GetAtPath(p);
            ti.textureType = TextureImporterType.Sprite;
            ti.spriteImportMode = SpriteImportMode.Single;
            ti.spritePixelsPerUnit = 100;
            ti.wrapMode = TextureWrapMode.Repeat;
            ti.mipmapEnabled = false;
            ti.alphaIsTransparency = true;
            ti.textureCompression = TextureImporterCompression.Uncompressed;
            ti.maxTextureSize = 2048;
            var s = new TextureImporterSettings();
            ti.ReadTextureSettings(s);
            s.spriteMeshType = SpriteMeshType.FullRect;
            s.spriteAlignment = (int)SpriteAlignment.Center;
            ti.SetTextureSettings(s);
            ti.SaveAndReimport();
        }

        Capa[] capas = pre == "n1"
            ? new[] {
                new Capa{nombre="n1_01_cielo", dist=90, baseImg=-1,  factor=1, orden=0},
                new Capa{nombre="n1_02_lejos", dist=45, baseImg=790, factor=1, orden=1},
                new Capa{nombre="n1_03_medio", dist=26, baseImg=860, factor=1, orden=2},
                new Capa{nombre="n1_04_suelo", dist=14.5f, baseImg=896, factor=1, orden=3},
                new Capa{nombre="n1_05_cerca", dist=13.5f, baseImg=900, factor=1, orden=4} }
            : new[] {
                new Capa{nombre="n2_01_cielo", dist=90, baseImg=-1,  factor=1, orden=0},
                new Capa{nombre="n2_02_ojo",   dist=80, baseImg=-1,  factor=0, orden=1},
                new Capa{nombre="n2_03_lejos", dist=45, baseImg=800, factor=1, orden=2},
                new Capa{nombre="n2_04_lluvia",dist=20, baseImg=-1,  factor=1, orden=3},
                new Capa{nombre="n2_05_azotea",dist=14.5f, baseImg=830, factor=1, orden=4},
                new Capa{nombre="n2_06_cerca", dist=13.5f, baseImg=830, factor=1, orden=5} };

        var viejo = GameObject.Find("Fondo");
        if (viejo != null) Object.DestroyImmediate(viejo);

        Camera cam = Camera.main;
        var raiz = new GameObject("Fondo");
        Undo.RegisterCreatedObjectUndo(raiz, "Montar fondos");
        float tan = Mathf.Tan(cam.fieldOfView * 0.5f * Mathf.Deg2Rad);

        foreach (var c in capas)
        {
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Fondos/Capas/" + c.nombre + ".png");
            if (sprite == null) { Debug.LogError("Falta " + c.nombre); continue; }
            var go = new GameObject(c.nombre);
            go.transform.SetParent(raiz.transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = sprite; sr.sortingOrder = c.orden - 10;
            float altoVis = 2f * c.dist * tan;
            float hs = altoVis * 1.05f;
            Vector3 pos = cam.transform.position + cam.transform.forward * c.dist;
            // la linea de base de la imagen se coloca en y=0 (suelo del juego)
            pos.y = c.baseImg < 0 ? cam.transform.position.y : (c.baseImg / 1080f - 0.5f) * hs;
            go.transform.position = pos;
            go.transform.rotation = cam.transform.rotation;
            go.transform.localScale = Vector3.one * (hs / sprite.bounds.size.y);
            var par = go.AddComponent<ParallaxCapa>();
            par.factor = c.factor;
        }
        EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
        Debug.Log("Fondos montados en " + escena);
    }
}
