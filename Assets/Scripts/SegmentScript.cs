using System.Collections;
using UnityEngine;

public class SegmentScript : MonoBehaviour
{
    [Header("Hit Flash")]
    [SerializeField] private Color flashColor = Color.white;
    [SerializeField] private Color completedColor = Color.black;
    [SerializeField] private float flashDuration = 0.06f;

    private bool completed;
    private Renderer segmentRenderer;

    private void Awake()
    {
        segmentRenderer = GetComponent<Renderer>();
    }

    public bool Complete()
    {
        if (completed)
            return false;

        completed = true;

        if (segmentRenderer != null)
        {
            StartCoroutine(HitFlashRoutine());
        }

        Debug.Log("Segmento clicado");
        return true;
    }

    private IEnumerator HitFlashRoutine()
    {
        Material mat = segmentRenderer.material;
        mat.color = flashColor;
        mat.EnableKeyword("_EMISSION");
        mat.SetColor("_EmissionColor", flashColor * 1.5f);

        yield return new WaitForSeconds(flashDuration);

        mat.SetColor("_EmissionColor", Color.black);
        mat.DisableKeyword("_EMISSION");
        mat.color = completedColor;
    }
}