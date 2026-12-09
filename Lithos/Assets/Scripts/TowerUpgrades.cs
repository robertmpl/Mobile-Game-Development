using UnityEngine;

public class TowerUpgrades : MonoBehaviour
{
    public TowerUpgrade[] upgrades;

    public int currentUpgrade = 0;

    private TowerAttack towerAttack;
    private TowerSelect towerSelect;

    void Awake()
    {
        towerAttack = GetComponent<TowerAttack>();
        towerSelect = GetComponent<TowerSelect>();
    }

    void Start()
    {
        
    }

    public bool IsMaxLevel()
    {
        return currentUpgrade >= upgrades.Length;

    }

    public float NextUpgradeCost()
    {
        return upgrades[currentUpgrade].cost;
    }

    public void ApplyUpgrade()
    {
        TowerUpgrade upgrade = upgrades[currentUpgrade];

        towerAttack.damage = towerAttack.damage + upgrade.damageIncrease;
        towerAttack.fireRate = towerAttack.fireRate + upgrade.fireRateChange;
        towerAttack.range = towerAttack.range + upgrade.rangeIncrease;

        towerSelect.UpdateRange();
        currentUpgrade = currentUpgrade + 1;
    }
}
