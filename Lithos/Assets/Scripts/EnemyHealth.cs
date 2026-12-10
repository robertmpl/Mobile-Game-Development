using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [SerializeField] private float health = 10f;
    [SerializeField] private float cashReward = 1f;

    public bool isDead = false;

    private GameObject waveManager;
    private GameObject cashManager;
    
    void Awake()
    {
        cashManager = GameObject.Find("Base");
        waveManager = GameObject.Find("WaveManager");
    }

    public void TakeDamage(float damage)
    {
        if (isDead)
        {
            return;
        }

        health = health - damage;

        if (health <= 0)
        {
            isDead = true;
            cashManager.GetComponent<CashManager>().AddCash(cashReward);
            waveManager.GetComponent<WaveManager>().EnemyDestroyed();
            Destroy(gameObject);
        }
    }
}
