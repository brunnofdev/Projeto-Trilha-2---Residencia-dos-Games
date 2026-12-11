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

    private int currentToolIndex;
    private float currentAngle;
    private GameObject previewRoot;

    private Vector3 hammerBaseLocalPos;
    private Vector3 chiselBasePosInAnimator;

    public ChiselTool CurrentTool => (tools != null && tools.Count > 0) ? tools[currentToolIndex] : null;
    public bool IsDoubleStrikeTool => currentToolIndex == 2;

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
    }
}