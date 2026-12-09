using UnityEngine;
using UnityEngine.EventSystems;

public class TowerSelect : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private GameObject rangeIndicator;
    private TowerSelectionManager towerSelectionManager;

    void Awake()
    {
        towerSelectionManager = GameObject.Find("TowerSelectionManager").GetComponent<TowerSelectionManager>();
    }

    void Start()
    {
        UpdateRange();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        towerSelectionManager.SelectTower(gameObject);
    }

    public void ShowRange(bool showRange)
    {
        rangeIndicator.SetActive(showRange);
    }

    public void UpdateRange()
    {
        float range = GetComponent<TowerAttack>().range;

        rangeIndicator.transform.localScale = new Vector3(range * 2.0f, range * 2.0f, 1.0f);
    }
}
