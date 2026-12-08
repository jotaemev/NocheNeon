// Herramienta de un solo uso. Menú: NocheNeon > ...
//  1) Configurar Android: orientación horizontal, IL2CPP, ARM64, nombre del paquete.
//  2) Preparar escena (en Nivel1 y en Nivel2): mete el HUD y los botones táctiles en ZonaSegura
//     y añade el componente BarraVida al prefab de la barra de vida.
// Se puede borrar después de usarla.
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class PrepararAndroidYUI
{
    [MenuItem("NocheNeon/1 Configurar Android")]
    static void Android()
    {
        PlayerSettings.companyName = "VoltioEstudio";
        PlayerSettings.productName = "NocheNeon";
        PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.voltioestudio.nocheneon");
        PlayerSettings.SetScriptingBackend(NamedBuildTarget.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARM64;
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.AutoRotation;
        PlayerSettings.allowedAutorotateToPortrait = false;
        PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
        PlayerSettings.allowedAutorotateToLandscapeLeft = true;
        PlayerSettings.allowedAutorotateToLandscapeRight = true;
        PlayerSettings.Android.renderOutsideSafeArea = true;   // la zona segura la gestiona ZonaSegura.cs
        AssetDatabase.SaveAssets();
        Debug.Log("Android configurado: horizontal, IL2CPP, ARM64, com.voltioestudio.nocheneon");
    }

    [MenuItem("NocheNeon/2 Preparar escena (ZonaSegura y BarraVida)")]
    static void Escena()
    {
        var canvasGO = GameObject.Find("Canvas");
        if (canvasGO == null) { Debug.LogError("No hay Canvas en esta escena"); return; }
        Transform canvas = canvasGO.transform;

        // BarraVida en el prefab (una sola vez)
        const string ruta = "Assets/UI/Prefabs/BarraVida.prefab";
        var contenido = PrefabUtility.LoadPrefabContents(ruta);
        if (contenido.GetComponent<BarraVida>() == null) contenido.AddComponent<BarraVida>();
        PrefabUtility.SaveAsPrefabAsset(contenido, ruta);
        PrefabUtility.UnloadPrefabContents(contenido);

        if (canvas.Find("ZonaSegura") != null) { Debug.LogWarning("Ya existe ZonaSegura en esta escena"); return; }

        var zs = new GameObject("ZonaSegura", typeof(RectTransform), typeof(ZonaSegura));
        Undo.RegisterCreatedObjectUndo(zs, "ZonaSegura");
        zs.transform.SetParent(canvas, false);
        var rt = (RectTransform)zs.transform;
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.offsetMin = rt.offsetMax = Vector2.zero;
        zs.transform.SetAsFirstSibling();

        // HUD y controles táctiles dentro; los paneles (pausa, game over...) se quedan fuera
        foreach (string nombre in new[] { "BarraVida", "BarraBoss", "TextoMunicion", "TextoPuntos", "TextoRecord", "TextoMensaje", "Controles" })
        {
            var t = canvas.Find(nombre);
            if (t != null) t.SetParent(zs.transform, false);
        }
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("ZonaSegura creada en " + SceneManager.GetActiveScene().name + ". Guarda con Ctrl+S.");
    }
}
