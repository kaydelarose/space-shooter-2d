using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    // Enemy Settings //
    [SerializeField] private List<GameObject> _enemyPrefab;
    [SerializeField] private GameObject _enemyContainer;
    [SerializeField] private int _startEnemies = 10;
    [SerializeField] private int _addPerWave = 10;
    [SerializeField] private float _enemyPerSecond = 1.75f;
    [SerializeField] private int _globalMaxAlive = 10;

    // Boss Settings //
    [SerializeField] private GameObject _bossPrefab;
    [SerializeField] private int _bossWave = 1;
    private bool _bossSpawned = false;

    // Power-up Settings //
    [SerializeField] private List<PowerupEntry> _powerups;

    [SerializeField] private UIManager _uiManager;
    [SerializeField] private int _currentWave = 1;

    private int _aliveEnemies = 0;
    private bool _stopSpawning = false;

    void Start()
    {
        _uiManager = GameObject.Find("Canvas").GetComponent<UIManager>();

        if (_uiManager == null)
        {
            Debug.LogError("The UI Manager is NULL");
        }
    }

    [System.Serializable]
    public class PowerupEntry
    {
        public int id;
        public string name;
        public GameObject prefab;
        public float weight = 1f;
    }

    public void StartSpawning()
    {
        StartCoroutine(SpawnWaves());
        StartCoroutine(SpawnPowerupRoutine());
    }

    IEnumerator SpawnWaves()
    {
        yield return new WaitForSeconds(2.0f);

        while (!_stopSpawning)
        {
            int enemiesThisWave = _startEnemies + _addPerWave * (_currentWave - 1);
            _uiManager.UpdateWave(_currentWave);

            for (int i = 0; i < enemiesThisWave && !_stopSpawning; i++)
            {
                SpawnEnemy();
                yield return new WaitForSeconds(2.0f);
            }

            yield return new WaitUntil(() =>
                _stopSpawning ||
                (_enemyContainer != null && _enemyContainer.transform.childCount == 0));

            if (_stopSpawning)
            {
                yield break;
            }

            if (_currentWave == _bossWave && !_bossSpawned)
            {
                SpawnBoss();
                _bossSpawned = true;
                yield break;
            }

            yield return StartCoroutine(_uiManager.ShowWaveComplete());
            yield return new WaitUntil(() => Input.GetKeyDown(KeyCode.G));
            _uiManager.HideWaveComplete();
            yield return new WaitForSeconds(0.25f);

            _currentWave++;
        }
    }

    private void SpawnEnemy()
    {
        int unlockedCount = Mathf.Clamp(_currentWave, 1, _enemyPrefab.Count);
        int randomIndex = Random.Range(0, unlockedCount);

        GameObject prefabToSpawn = _enemyPrefab[randomIndex];
        Vector3 posToSpawn = new Vector3(Random.Range(-8.5f, 8f), 7, 0);
        GameObject newEnemy = Instantiate(prefabToSpawn, posToSpawn, Quaternion.identity);

        if (_enemyContainer != null)
        {
            newEnemy.transform.parent = _enemyContainer.transform;
        }

        _aliveEnemies++;
    }

    public void OnEnemyDestroyed()
    {
        _aliveEnemies = Mathf.Max(0, _aliveEnemies - 1);
    }

    private void SpawnBoss()
    {
        if (_bossPrefab == null)
        {
            Debug.LogWarning("Boss prefab is not assigned on SpawnManager.");
            return;
        }

        Vector3 posToSpawn = new Vector3(0f, 8f, 0f);
        Instantiate(_bossPrefab, posToSpawn, Quaternion.identity);
    }

    IEnumerator SpawnPowerupRoutine()
    {
        yield return new WaitForSeconds(3.0f);

        while (_stopSpawning == false && _bossSpawned == false)
        {
            Vector3 posToSpawn = new Vector3(Random.Range(-8f, 8f), 7, 0);
            GameObject powerupToSpawn = PickWeightedPowerup();
            Instantiate(powerupToSpawn, posToSpawn, Quaternion.identity);
            yield return new WaitForSeconds(Random.Range(3, 12));
        }
    }

    private GameObject PickWeightedPowerup()
    {
        float total = 0;
        foreach (PowerupEntry p in _powerups)
        {
            if (p.weight > 0f)
            {
                total += p.weight;
            }
        }

        float r = Random.value * total;

        foreach (PowerupEntry p in _powerups)
        {
            if (p.weight <= 0f) continue;
            if (r < p.weight)
            {
                return p.prefab;
            }
            r -= p.weight;
        }

        return _powerups[_powerups.Count - 1].prefab;
    }

    public void OnPlayerDeath()
    {
        _stopSpawning = true;
    }
}
