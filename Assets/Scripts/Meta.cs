using UnityEngine;
using UnityEngine.SceneManagement;

public class Meta : MonoBehaviour
{    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
            GameController.instance.Victoria();
    }
}