
using UnityEngine;
using System.Collections;
using TMPro;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WaveManager : MonoBehaviour
{
    [Header("Wave Settings")]
    [SerializeField] private WaveData[] waves;
    [SerializeField] private Transform spawnNode;

    [SerializeField] private GameObject nextWaveButton;
    [SerializeField] private GameObject levelCompletedPanel;
    [SerializeField] private Button autoSkipButton;
    [SerializeField] private TMP_Text autoSkipText;

    [SerializeField] private Sprite tickSprite;
    [SerializeField] private Sprite crossSprite;

    public bool autoSkipWaves = false;

    private int currentWave = 0;
    private int aliveEnemies = 0;

    private bool isSpawning = false;
    private bool waveInProgress = false;

    public void StartNextWave()
    {
        if (waveInProgress)
        {
            return;
        }

        if (currentWave >= waves.Length)
        {
            levelCompletedPanel.SetActive(true);
            return;
        }
        waveInProgress = true;

        StartCoroutine(SpawnWave(waves[currentWave]));

        currentWave++;
    }

    private IEnumerator SpawnWave(WaveData wave)
    {
        nextWaveButton.SetActive(false);
        isSpawning = true;

        foreach (EnemySpawnData group in wave.enemies)
        {
            for (int i = 0; i < group.amount; i++)
            {
                GameObject enemy = Instantiate(group.enemyPrefab, spawnNode.position, Quaternion.identity);
                RegisterEnemy();

                if (i < group.amount - 1)
                {
                    yield return new WaitForSeconds(group.spawnInterval);
                }
            }
        }

        isSpawning = false;

        CheckWaveComplete();
    }

    public void EnemyDestroyed()
    {
        aliveEnemies--;
        CheckWaveComplete();
    }

    public void RegisterEnemy()
    {
        aliveEnemies++;
    }

    public void ToggleAutoSkip()
    {
        autoSkipWaves = !autoSkipWaves;

        if (autoSkipWaves)
        {
            autoSkipButton.image.sprite = tickSprite;
        }
        else
        {
            autoSkipButton.image.sprite = crossSprite;
        }
    }

    private void CheckWaveComplete()
    {
        if (!isSpawning && aliveEnemies <= 0 && waveInProgress)
        {
            waveInProgress = false;
            Debug.Log("wave finished");

            nextWaveButton.SetActive(true);

            if (autoSkipWaves)
            {
                StartNextWave();
            }
        }
    }
}
