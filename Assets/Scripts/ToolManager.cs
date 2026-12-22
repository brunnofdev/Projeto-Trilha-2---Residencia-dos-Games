using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class ToolController : MonoBehaviour
{
    [System.Serializable]
    public class HitboxSegment
    {
        public Vector3 localOffset = Vector3.zero;
        public Vector3 size = new Vector3(0.14f, 0.08f, 0.08f);
    }

    [System.Serializable]
    public class ChiselTool
    {
        public string toolName = "Goiva";
        public List<HitboxSegment> segments = new List<HitboxSegment>();
        public bool canRotate = false;
        public float rotationStep = 45f;
    }

    [SerializeField] private UIManager uiManager;

    [Header("Ferramentas Disponíveis")]
    [SerializeField] private List<ChiselTool> tools = new List<ChiselTool>();

    [Header("Visual da Hitbox (Preview)")]
    [SerializeField] private Material previewMaterial;
    [SerializeField] private float previewHeightOffset = 0.008f;

    [Header("Martelo e Cinzéis 3D")]
    [SerializeField] private Transform hammerHolder;
    [SerializeField] private Transform chiselHolder;
    [SerializeField] private Transform hammerPivot;
    [SerializeField] private Animator hammerAnimator;
    [SerializeField] private GameObject gougeChiselVisual;
    [SerializeField] private GameObject lineChiselVisual;
    [SerializeField] private Vector3 hammerOffset = Vector3.zero;

    [Header("Modo Dificil")]
    [SerializeField] private float hardChangeInterval = 1f;
    [SerializeField] private float hardMinScale = 0.7f;
    [SerializeField] private float hardMaxScale = 1.4f;

    private GameManager gameManager;
    private float sizeScale = 1f;
    private float hardTimer;
    private Quaternion lastSurfaceRotation = Quaternion.identity;

    private int currentToolIndex;
    private float currentAngle;
    private GameObject previewRoot;

    private Vector3 hammerBaseLocalPos;
    private Vector3 chiselBasePosInAnimator;

    public ChiselTool CurrentTool => (tools != null && tools.Count > 0) ? tools[currentToolIndex] : null;
    public bool IsDoubleStrikeTool => currentToolIndex == 2;

    /// <summary>Multiplicador atual da area de acerto (1 fora do Modo Dificil).</summary>
    public float SizeScale => sizeScale;

    private void Reset()
    {
        tools = new List<ChiselTool>
        {
            new ChiselTool
            {
                toolName = "Goiva (Ponto)",
                segments = new List<HitboxSegment> { new HitboxSegment { size = new Vector3(0.08f, 0.08f, 0.08f) } }
            },
            new ChiselTool
            {
                toolName = "Cinzel (Linha)",
                canRotate = true,
                rotationStep = 45f,
                segments = new List<HitboxSegment>
                {
                    new HitboxSegment { localOffset = new Vector3(-0.15f, 0f, 0f), size = new Vector3(0.13f, 0.08f, 0.07f) },
                    new HitboxSegment { localOffset = Vector3.zero,                size = new Vector3(0.13f, 0.08f, 0.07f) },
                    new HitboxSegment { localOffset = new Vector3( 0.15f, 0f, 0f), size = new Vector3(0.13f, 0.08f, 0.07f) }
                }
            },
            new ChiselTool
            {
                toolName = "Formão em L",
                canRotate = true,
                rotationStep = 90f,
                segments = new List<HitboxSegment>
                {
                    new HitboxSegment { localOffset = new Vector3(0f, 0f, 0.0f),  size = new Vector3(0.11f, 0.08f, 0.11f) },
                    new HitboxSegment { localOffset = new Vector3(0f, 0f, 0.13f), size = new Vector3(0.11f, 0.08f, 0.11f) },
                    new HitboxSegment { localOffset = new Vector3(0f, 0f, 0.26f), size = new Vector3(0.11f, 0.08f, 0.11f) },
                    new HitboxSegment { localOffset = new Vector3(0.13f, 0f, 0f), size = new Vector3(0.11f, 0.08f, 0.11f) }
                }
            }
        };
    }

    private void Start()
    {
        gameManager = FindFirstObjectByType<GameManager>();

        if (hammerPivot != null)
            hammerBaseLocalPos = hammerPivot.localPosition;

        if (hammerAnimator != null && lineChiselVisual != null)
            chiselBasePosInAnimator = hammerAnimator.transform.InverseTransformPoint(lineChiselVisual.transform.position);

        BuildPreviewVisual();
        UpdateToolVisuals();
        UpdateToolNameOnHUD();
    }

    private void Update()
    {
        if (gameManager != null && gameManager.IsPaused)
            return;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame) SelectTool(0);
            if (Keyboard.current.digit2Key.wasPressedThisFrame) SelectTool(1);
            if (Keyboard.current.digit3Key.wasPressedThisFrame) SelectTool(2);
            if (Keyboard.current.rKey.wasPressedThisFrame) RotateTool();
        }

        if (Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame)
            RotateTool();
    }

    private void LateUpdate()
    {
        // No LateUpdate para mudar so DEPOIS do clique do quadro ser processado:
        // o que o jogador ve na tela e o que o proximo golpe vai acertar.
        UpdateHardMode();

        if (hammerPivot == null || hammerAnimator == null || lineChiselVisual == null) return;

        Vector3 pos = hammerPivot.localPosition;

        if (lineChiselVisual.activeInHierarchy)
        {
            Vector3 chiselInAnimator = hammerAnimator.transform.InverseTransformPoint(lineChiselVisual.transform.position);
            Vector3 delta = chiselInAnimator - chiselBasePosInAnimator;

            pos.x = hammerBaseLocalPos.x + delta.x;
            pos.z = hammerBaseLocalPos.z + delta.z;
        }
        else
        {
            pos.x = hammerBaseLocalPos.x;
            pos.z = hammerBaseLocalPos.z;
        }

        hammerPivot.localPosition = pos;
    }

    private void UpdateHardMode()
    {
        bool active = gameManager != null && gameManager.IsPlaying && gameManager.IsHardMode;

        if (!active)
        {
            hardTimer = 0f;
            if (sizeScale != 1f)
            {
                sizeScale = 1f;
                ApplySizeToPreview();
            }
            return;
        }

        if (gameManager.IsPaused) return;

        hardTimer += Time.deltaTime;
        if (hardTimer < hardChangeInterval) return;
        hardTimer = 0f;

        sizeScale = Random.Range(hardMinScale, hardMaxScale);

        if (CurrentTool != null && CurrentTool.canRotate)
        {
            // Sorteia uma das posicoes validas da ferramenta, sempre diferente da atual
            int positions = Mathf.RoundToInt(360f / CurrentTool.rotationStep);
            int jump = Random.Range(1, positions);
            currentAngle = (currentAngle + jump * CurrentTool.rotationStep) % 360f;
        }

        ApplySizeToPreview();

        if (previewRoot != null)
            previewRoot.transform.rotation = lastSurfaceRotation * Quaternion.Euler(0f, currentAngle, 0f);

        if (chiselHolder != null)
            chiselHolder.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
    }

    private void ApplySizeToPreview()
    {
        if (previewRoot == null || CurrentTool == null) return;

        // Um marcador por segmento da ferramenta, na mesma ordem
        for (int i = 0; i < CurrentTool.segments.Count && i < previewRoot.transform.childCount; i++)
        {
            HitboxSegment seg = CurrentTool.segments[i];
            Transform marker = previewRoot.transform.GetChild(i);
            marker.localPosition = seg.localOffset * sizeScale;
            marker.localScale = new Vector3(seg.size.x * sizeScale, 0.003f, seg.size.z * sizeScale);
        }
    }

    public Quaternion GetSurfaceRotation(Vector3 normal, Vector3 forward)
    {
        Vector3 projected = Vector3.ProjectOnPlane(forward, normal);
        if (projected.sqrMagnitude < 0.0001f)
            projected = Vector3.ProjectOnPlane(Vector3.forward, normal);

        return Quaternion.LookRotation(projected.normalized, normal);
    }

    public Quaternion GetWorldRotation(Vector3 normal, Vector3 forward)
    {
        return GetSurfaceRotation(normal, forward) * Quaternion.Euler(0f, currentAngle, 0f);
    }

    public void SelectTool(int index)
    {
        if (tools == null || index < 0 || index >= tools.Count) return;

        currentToolIndex = index;
        currentAngle = 0f;
        BuildPreviewVisual();
        UpdateToolVisuals();
        UpdateToolNameOnHUD();
    }

    private void UpdateToolNameOnHUD()
    {
        if (uiManager != null && CurrentTool != null)
        {
            uiManager.UpdateToolUI(CurrentTool.toolName);
        }
    }

    public void RotateTool()
    {
        if (CurrentTool != null && CurrentTool.canRotate)
            currentAngle = (currentAngle + CurrentTool.rotationStep) % 360f;
    }

    public void UpdatePreview(Vector3 hitPoint, Vector3 normal, Vector3 forward)
    {
        if (previewRoot == null || CurrentTool == null) return;

        Quaternion surfaceRot = GetSurfaceRotation(normal, forward);
        lastSurfaceRotation = surfaceRot;
        Quaternion toolRot = surfaceRot * Quaternion.Euler(0f, currentAngle, 0f);

        previewRoot.SetActive(true);
        previewRoot.transform.SetPositionAndRotation(
            hitPoint + (normal * previewHeightOffset),
            toolRot
        );

        if (hammerHolder != null)
        {
            if (!hammerHolder.gameObject.activeSelf)
                hammerHolder.gameObject.SetActive(true);

            hammerHolder.SetPositionAndRotation(
                hitPoint + (surfaceRot * hammerOffset),
                surfaceRot
            );
        }

        if (chiselHolder != null)
            chiselHolder.localRotation = Quaternion.Euler(0f, currentAngle, 0f);
    }

    public void HidePreview()
    {
        if (previewRoot != null && previewRoot.activeSelf)
            previewRoot.SetActive(false);

        if (hammerHolder != null && hammerHolder.gameObject.activeSelf)
            hammerHolder.gameObject.SetActive(false);
    }

    public void PlayHammerStrike()
    {
        if (hammerAnimator == null) return;

        string triggerName = (currentToolIndex == 2) ? "StrikeDouble" : "StrikeSingle";
        hammerAnimator.SetTrigger(triggerName);
    }

    private void UpdateToolVisuals()
    {
        bool isGouge = currentToolIndex == 0;

        if (gougeChiselVisual != null)
            gougeChiselVisual.SetActive(isGouge);

        if (lineChiselVisual != null)
            lineChiselVisual.SetActive(!isGouge);
    }

    private void BuildPreviewVisual()
    {
        if (previewRoot != null) Destroy(previewRoot);
        if (CurrentTool == null || CurrentTool.segments == null) return;

        previewRoot = new GameObject("ToolHitboxPreview");
        previewRoot.transform.SetParent(transform);
        previewRoot.SetActive(false);

        foreach (var seg in CurrentTool.segments)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Cube);
            marker.transform.SetParent(previewRoot.transform);
            marker.transform.localPosition = seg.localOffset;
            marker.transform.localScale = new Vector3(seg.size.x, 0.003f, seg.size.z);

            Destroy(marker.GetComponent<Collider>());
            if (previewMaterial != null)
                marker.GetComponent<Renderer>().sharedMaterial = previewMaterial;
        }

        ApplySizeToPreview();
    }
}
