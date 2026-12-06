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

    private GameObject towerPreview;
    private Vector2 pointerPosition;
    private bool isDragging = false;
    private float towerRange;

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

        IosHaptics.Light();
    }

    public void OnDrag(PointerEventData eventData)
    {
        pointerPosition = eventData.position;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isDragging = false;
        
        if (cashManager.Transaction(10f))
        {
            Vector3 worldPosition = mainCamera.ScreenToWorldPoint(new Vector3(pointerPosition.x, pointerPosition.y, 10f));

            worldPosition.z = 0f;

            GameObject placedTower = Instantiate(towerPrefab, worldPosition, Quaternion.identity);
        }

        IosHaptics.Medium();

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
    }
}
