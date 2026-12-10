using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using Unity.VisualScripting;

public class TowerPlacement : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IDragHandler
{
    private Button button;

    [SerializeField] private GameObject towerPrefab;
    [SerializeField] private GameObject towerPreviewPrefab;
    [SerializeField] private Camera mainCamera;
    [SerializeField] private IOSHaptics IosHaptics;
    [SerializeField] private CashManager cashManager;

    [SerializeField] private LayerMask blockedLayers;
    [SerializeField] private float towerRadius = 0.5f;

    [SerializeField] private float towerCost = 10f;

    private GameObject towerPreview;
    private Vector2 pointerPosition;
    private bool isDragging = false;
    private float towerRange;

    private SpriteRenderer previewRenderer;
    private SpriteRenderer rangeRenderer;
    private Color previewColor;
    private Color rangeColor;

    void Awake()
    {
        cashManager = cashManager.GetComponent<CashManager>();
        IosHaptics = IosHaptics.GetComponent<IOSHaptics>();

        towerRange = towerPrefab.GetComponent<TowerAttack>().range;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isDragging = true;
        pointerPosition = eventData.position;

        towerPreview = Instantiate(towerPreviewPrefab);

        Transform rangeIndicator = towerPreview.transform.Find("RangeIndicator");
        rangeIndicator.localScale = new Vector3(towerRange * 2.0f, towerRange*2.0f, 1.0f);

        previewRenderer = towerPreview.GetComponent<SpriteRenderer>();
        rangeRenderer = rangeIndicator.GetComponent<SpriteRenderer>();
        previewColor = previewRenderer.color;
        rangeColor = rangeRenderer.color;

        IosHaptics.Light();
    }

    public void OnDrag(PointerEventData eventData)
    {
        pointerPosition = eventData.position;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(pointerPosition.x, pointerPosition.y, 10f));

        worldPosition.z = 0f;

        if (CanPlaceTower(worldPosition) && cashManager.Transaction(towerCost))
        {
            GameObject placedTower = Instantiate(towerPrefab, worldPosition, Quaternion.identity);

            IosHaptics.Medium();
        }
        else
        {
            IosHaptics.Heavy();
        }

        Destroy(towerPreview);
        towerPreview = null;
    }

    void Update()
    {
        if (!isDragging || towerPreview == null)
        {
            return;
        }

        Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(pointerPosition.x, pointerPosition.y, 10f));

        worldPosition.z = 0f;

        towerPreview.transform.position = worldPosition;

        if (CanPlaceTower(worldPosition))
        {
            previewRenderer.color = previewColor;
            rangeRenderer.color = rangeColor;
        }
        else
        {
            previewRenderer.color = new Color(1f, 0f, 0f, previewColor.a);
            rangeRenderer.color = new Color(1f, 0f, 0f, rangeColor.a);
        }
    }

    bool CanPlaceTower(Vector3 worldPosition)
    {

        if (Physics2D.OverlapCircle(worldPosition, towerRadius, blockedLayers))
        {
            return false;
        }

        return true;
    }
}
