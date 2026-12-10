using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] public float enemySpeed = 1.0f;
    [SerializeField] private float baseDamage = 1f;
    private WaveManager waveManager;
    private EnemyPath enemyPath;
    private BaseHealth baseHealth;
    private EnemyHealth enemyHealth;
    private Transform[] nodes;

    private int currentNode = 0;

    void Awake()
    {
        baseHealth = GameObject.Find("Base").GetComponent<BaseHealth>();
        enemyPath = GameObject.Find("EnemyPath").GetComponent<EnemyPath>();
        waveManager = GameObject.Find("WaveManager").GetComponent<WaveManager>();
        enemyHealth = GetComponent<EnemyHealth>();
    }

    void Start()
    {
        nodes = enemyPath.nodes;   
    }

    void Update()
    {
        if (currentNode >= nodes.Length)
        {
            if (!enemyHealth.isDead)
            {
                enemyHealth.isDead = true;
                baseHealth.DamageBase(baseDamage);
                waveManager.EnemyDestroyed();
            }
            Destroy(gameObject);
            return;
        }

        Transform targetNode = nodes[currentNode];

        transform.position = Vector2.MoveTowards(transform.position, targetNode.position, enemySpeed * Time.deltaTime);

        if (transform.position == targetNode.position)
        {
            currentNode++;
        }
    }
}
