using TMPro;
using UnityEngine;

public class RecordsController : MonoBehaviour
{
    public Transform tabla;   // arrastra aquí "Tabla"
    static readonly Color cian = new Color32(0x00, 0xE5, 0xFF, 255);
    static readonly Color texto = new Color32(0xE8, 0xEC, 0xF4, 255);

    void OnEnable()
    {
        var lista = Estadisticas.Mejores();
        int i = 0;
        foreach (Transform fila in tabla)
        {
            if (!fila.name.StartsWith("FilaRecord")) continue;
            var pos = fila.Find("Posicion").GetComponent<TMP_Text>();
            var pts = fila.Find("Puntos").GetComponent<TMP_Text>();
            var fecha = fila.Find("Fecha").GetComponent<TMP_Text>();

            pos.text = (i + 1).ToString();
            bool hay = i < lista.Count;
            pts.text = hay ? lista[i].puntos.ToString() : "-";
            fecha.text = hay ? lista[i].fecha : "-";
            pts.color = (i == 0 && hay) ? cian : texto;   // primera fila resaltada
            i++;
        }
    }

    public void Cerrar() { gameObject.SetActive(false); }
}