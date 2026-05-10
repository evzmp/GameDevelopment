using UnityEngine;

public class HideTextHandles : MonoBehaviour
{
    private void Start()
    {
        TMPro.TMP_Text[] textMeshPros = FindObjectsOfType<TMPro.TMP_Text>();

        foreach (TMPro.TMP_Text textMeshPro in textMeshPros)
        {
            textMeshPro.enabled = !Application.isPlaying;
        }
    }
}