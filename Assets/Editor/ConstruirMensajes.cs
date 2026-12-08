// Herramienta de un solo uso: crea TextoMensaje y PantallaConfirmar en la escena abierta.
// Menú: NocheNeon > Construir mensajes y confirmacion. Se puede borrar después de usarla.
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class ConstruirMensajes
{
    [MenuItem("NocheNeon/Construir mensajes y confirmacion")]
    static void Construir()
    {
        var gc = Object.FindFirstObjectByType<GameController>(FindObjectsInactive.Include);
        var canvasGO = GameObject.Find("Canvas");
        if (gc == null || canvasGO == null) { Debug.LogError("Falta GameController o Canvas en esta escena"); return; }
        Transform canvas = canvasGO.transform;

        CrearTextoMensaje(canvas);
        CrearConfirmacion(gc, canvas);
        if (SceneManager.GetActiveScene().name == "Nivel2") CambiarVictoria(gc, canvas);

        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Construido en " + SceneManager.GetActiveScene().name + ". Guarda la escena con Ctrl+S.");
    }

    static void CrearTextoMensaje(Transform canvas)
    {
        if (canvas.Find("TextoMensaje") != null) return;
        var origen = canvas.Find("TextoMunicion");
        if (origen == null) { Debug.LogError("Falta TextoMunicion"); return; }
        var go = Object.Instantiate(origen.gameObject, canvas);
        go.name = "TextoMensaje";
        Undo.RegisterCreatedObjectUndo(go, "TextoMensaje");
        var rt = (RectTransform)go.transform;
        rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 1f);
        rt.pivot = new Vector2(0.5f, 1f);
        rt.sizeDelta = new Vector2(1400, 60);
        rt.anchoredPosition = new Vector2(0, -250);
        var tmp = go.GetComponent<TMP_Text>();
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.text = "";
        tmp.raycastTarget = false;
        var m = go.AddComponent<Mensajes>();
        m.texto = tmp;
    }

    static void CrearConfirmacion(GameController gc, Transform canvas)
    {
        var pausa = canvas.Find("PantallaPausa");
        if (pausa == null) { Debug.LogError("Falta PantallaPausa"); return; }
        if (canvas.Find("PantallaConfirmar") != null) return;

        // copia de la pausa
        var go = Object.Instantiate(pausa.gameObject, canvas);
        go.name = "PantallaConfirmar";
        Undo.RegisterCreatedObjectUndo(go, "PantallaConfirmar");
        go.transform.SetSiblingIndex(pausa.GetSiblingIndex() + 1);

        foreach (var t in go.GetComponentsInChildren<TMP_Text>(true))
        {
            if (t.name != "Titulo") continue;
            float max = Mathf.Max(t.fontSize, 32f);
            t.text = "¿Volver al menú? Perderás la partida";
            t.enableAutoSizing = true;
            t.fontSizeMin = 32;
            t.fontSizeMax = max;
            EditorUtility.SetDirty(t);
            PrefabUtility.RecordPrefabInstancePropertyModifications(t);
        }

        // el panel pierde un botón (96 + 32 de separación)
        var panel = go.transform.Find("PanelPausa") as RectTransform;
        if (panel != null)
        {
            panel.sizeDelta = new Vector2(panel.sizeDelta.x, panel.sizeDelta.y - 128f);
            EditorUtility.SetDirty(panel);
            PrefabUtility.RecordPrefabInstancePropertyModifications(panel);
        }

        foreach (var b in go.GetComponentsInChildren<Button>(true))
        {
            string m = Metodo(b);
            if (m == "AlternarPausa") { Reasignar(b, gc.CancelarVolverAlMenu); Etiqueta(b, "Cancelar"); }
            else if (m == "VolverAlMenu" || m == "PedirVolverAlMenu") { Reasignar(b, gc.VolverAlMenu); Etiqueta(b, "Salir al menú"); }
            else Object.DestroyImmediate(b.gameObject);   // el botón de Opciones sobra
        }

        // el botón "menú" de la pausa original ahora pide confirmación
        foreach (var b in pausa.GetComponentsInChildren<Button>(true))
            if (Metodo(b) == "VolverAlMenu") Reasignar(b, gc.PedirVolverAlMenu);

        var so = new SerializedObject(gc);
        so.FindProperty("panelConfirmar").objectReferenceValue = go;
        so.ApplyModifiedProperties();
        go.SetActive(false);
    }

    static void CambiarVictoria(GameController gc, Transform canvas)
    {
        var vic = canvas.Find("PantallaVictoria");
        if (vic == null) { Debug.LogError("Falta PantallaVictoria"); return; }
        bool hecho = false;
        foreach (var b in vic.GetComponentsInChildren<Button>(true))
            if (Metodo(b) == "SiguienteNivel") { Reasignar(b, gc.Jugar); Etiqueta(b, "Jugar de nuevo"); hecho = true; }
        if (!hecho) Debug.LogWarning("No encontré el botón SiguienteNivel en PantallaVictoria de Nivel2");
    }

    static string Metodo(Button b)
    {
        return b.onClick.GetPersistentEventCount() > 0 ? b.onClick.GetPersistentMethodName(0) : "";
    }

    static void Reasignar(Button b, UnityAction accion)
    {
        while (b.onClick.GetPersistentEventCount() > 0) UnityEventTools.RemovePersistentListener(b.onClick, 0);
        UnityEventTools.AddVoidPersistentListener(b.onClick, accion);
        EditorUtility.SetDirty(b);
        PrefabUtility.RecordPrefabInstancePropertyModifications(b);
    }

    static void Etiqueta(Button b, string texto)
    {
        var t = b.GetComponentInChildren<TMP_Text>(true);
        if (t == null) return;
        t.text = texto;
        EditorUtility.SetDirty(t);
        PrefabUtility.RecordPrefabInstancePropertyModifications(t);
    }
}
