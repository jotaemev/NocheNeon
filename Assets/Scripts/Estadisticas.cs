using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

[Serializable]
public class Partida { public int puntos; public string fecha; }

[Serializable]
class ListaPartidas { public List<Partida> items = new List<Partida>(); }

// Las 5 mejores partidas se guardan en partidas.json dentro de Application.persistentDataPath
// (funciona igual en PC y en Android).
public static class Estadisticas
{
    const int Max = 5;

    static string Ruta { get { return Path.Combine(Application.persistentDataPath, "partidas.json"); } }

    public static List<Partida> Mejores()
    {
        try
        {
            if (File.Exists(Ruta))
            {
                var lista = JsonUtility.FromJson<ListaPartidas>(File.ReadAllText(Ruta));
                if (lista != null && lista.items != null) return lista.items;
            }
            else if (PlayerPrefs.HasKey("partidas"))   // migra lo guardado con la versión anterior
            {
                var lista = JsonUtility.FromJson<ListaPartidas>(PlayerPrefs.GetString("partidas"));
                if (lista != null && lista.items != null) return lista.items;
            }
        }
        catch (Exception e) { Debug.LogWarning("No se pudo leer partidas.json: " + e.Message); }
        return new List<Partida>();
    }

    public static int Record
    {
        get { var l = Mejores(); return l.Count > 0 ? l[0].puntos : 0; }
    }

    // Devuelve true si la partida supera el récord anterior
    public static bool Guardar(int puntos)
    {
        bool nuevoRecord = puntos > 0 && puntos > Record;
        var lista = Mejores();
        lista.Add(new Partida { puntos = puntos, fecha = DateTime.Now.ToString("yyyy-MM-dd HH:mm") });
        lista.Sort((a, b) => b.puntos.CompareTo(a.puntos));
        if (lista.Count > Max) lista.RemoveRange(Max, lista.Count - Max);
        try { File.WriteAllText(Ruta, JsonUtility.ToJson(new ListaPartidas { items = lista }, true)); }
        catch (Exception e) { Debug.LogWarning("No se pudo guardar partidas.json: " + e.Message); }
        return nuevoRecord;
    }
}
