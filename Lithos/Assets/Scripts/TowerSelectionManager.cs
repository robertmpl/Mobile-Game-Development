using UnityEngine;
using TMPro;

public class TowerSelectionManager : MonoBehaviour
{
    [SerializeField] private GameObject towerUpgradePanel;
    [SerializeField] private CashManager cashManager;
    [SerializeField] private IOSHaptics IosHaptics;
    [SerializeField] private TMP_Text towerStatsText;
    [SerializeField] private TMP_Text upgradeButtonText;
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

        UpdateUpgradePanel();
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

    public void UpgradeSelectedTower()
    {
        TowerUpgrades towerUpgrades = selectedTower.GetComponent<TowerUpgrades>();

        if (towerUpgrades.IsMaxLevel())
        {
            return;
        }

        if (cashManager.Transaction(towerUpgrades.NextUpgradeCost()))
        {
            towerUpgrades.ApplyUpgrade();
            IosHaptics.Medium();
        }
        else
        {
            IosHaptics.Heavy();
        }

        UpdateUpgradePanel();
    }

    void UpdateUpgradePanel()
    {
        TowerAttack towerAttack = selectedTower.GetComponent<TowerAttack>();
        TowerUpgrades towerUpgrades = selectedTower.GetComponent<TowerUpgrades>();

        towerStatsText.text = "Level " +towerUpgrades.currentUpgrade + "/" + towerUpgrades.upgrades.Length + "\nDamage: " + towerAttack.damage + "\nAttack Speed: " + towerAttack.fireRate + "s" + "\nRange: " + towerAttack.range;

        if (towerUpgrades.IsMaxLevel())
        {
            
            upgradeButtonText.text = "Max Level";
        }
        else
        {
            upgradeButtonText.text = "Upgrade $" +towerUpgrades.NextUpgradeCost();
        }
    }

    void Start()
    {
        
    }

        void Update()
    {


    }
}
