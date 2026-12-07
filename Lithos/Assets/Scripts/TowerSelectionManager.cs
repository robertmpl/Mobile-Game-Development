using UnityEngine;

public class TowerSelectionManager : MonoBehaviour
{
    [SerializeField] private GameObject towerUpgradePanel;
    private GameObject selectedTower;

    public void SelectTower(GameObject tower)
    {
        if (selectedTower == tower)
        {
            DeselectTower();
            return;
        }

        if (selectedTower)
        {
            selectedTower.GetComponent<TowerSelect>().ShowRange(false);
        }

        selectedTower = tower;
        selectedTower.GetComponent<TowerSelect>().ShowRange(true);

        towerUpgradePanel.SetActive(true);
    }

    public void DeselectTower()
    {
        if (selectedTower)
        {
            selectedTower.GetComponent<TowerSelect>().ShowRange(false);
        }

        selectedTower = null;

        towerUpgradePanel.SetActive(false);
    }

    void Start()
    {
        
    }

        void Update()
    {


    }
}
