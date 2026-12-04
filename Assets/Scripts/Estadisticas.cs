using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Partida { public int puntos; public string fecha; }

[Serializable]
class ListaPartidas { public List<Partida> items = new List<Partida>(); }

public static class Estadisticas
{
    const string Clave = "partidas";
    const int Max = 5;

    public static List<Partida> Mejores()
    {
        string json = PlayerPrefs.GetString(Clave, "");
        if (string.IsNullOrEmpty(json)) return new List<Partida>();
        return JsonUtility.FromJson<ListaPartidas>(json).items;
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
        PlayerPrefs.SetString(Clave, JsonUtility.ToJson(new ListaPartidas { items = lista }));
        PlayerPrefs.Save();
        return nuevoRecord;
    }
}