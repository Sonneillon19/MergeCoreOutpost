using UnityEngine;

namespace MergeCore.Enemies
{
    public class EnemySpawner : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Enemy enemyPrefab;
        [SerializeField] private Transform enemiesParent;
        [SerializeField] private Transform crystalTarget;

        [Header("Wave Timing")]
        [SerializeField] private float waveDurationSeconds = 20f; // cada 20s sube oleada

        [Header("Spawn Rate")]
        [SerializeField] private float spawnEverySecondsStart = 1.6f;
        [SerializeField] private float spawnEverySecondsMin = 0.55f;
        [SerializeField] private float spawnRateMultiplierPerWave = 0.93f; // baja 7% cada oleada

        [Header("Enemy Scaling")]
        [SerializeField] private int baseHp = 10;
        [SerializeField] private int hpAddPerWave = 4;

        [SerializeField] private float baseSpeed = 1.4f;
        [SerializeField] private float speedAddPerWave = 0.08f;

        [SerializeField] private int baseGoldOnKill = 2;
        [SerializeField] private int goldAddEveryWaves = 3; // cada N oleadas aumenta oro
        [SerializeField] private int goldAddAmount = 1;

        [Header("Spawn Area")]
        [SerializeField] private float spawnXRange = 2.2f;

        private float _spawnTimer;
        private float _waveTimer;

        private bool _enabledSpawning = true;
        private int _wave = 1;
        private float _currentSpawnEvery;

        private void Start()
        {
            if (enemyPrefab == null) Debug.LogError("[EnemySpawner] enemyPrefab no asignado.");
            if (crystalTarget == null) Debug.LogError("[EnemySpawner] crystalTarget no asignado.");

            _currentSpawnEvery = spawnEverySecondsStart;

            NotifyWaveChanged();
        }

        private void Update()
        {
            if (!_enabledSpawning) return;
            if (enemyPrefab == null || crystalTarget == null) return;

            // Subir oleada por tiempo
            _waveTimer += Time.deltaTime;
            if (_waveTimer >= waveDurationSeconds)
            {
                _waveTimer = 0f;
                NextWave();
            }

            // Spawn
            _spawnTimer += Time.deltaTime;
            if (_spawnTimer >= _currentSpawnEvery)
            {
                _spawnTimer = 0f;
                SpawnEnemyForCurrentWave();
            }
        }

        private void NextWave()
        {
            _wave++;

            // Ajusta spawn rate (más rápido) con límite mínimo
            _currentSpawnEvery = Mathf.Max(spawnEverySecondsMin, _currentSpawnEvery * spawnRateMultiplierPerWave);

            NotifyWaveChanged();
        }

        private void SpawnEnemyForCurrentWave()
        {
            float x = Random.Range(-spawnXRange, spawnXRange);
            Vector3 pos = new Vector3(x, transform.position.y, 0f);

            Enemy e = Instantiate(enemyPrefab, pos, Quaternion.identity, enemiesParent);

            int hp = baseHp + hpAddPerWave * (_wave - 1);
            float speed = baseSpeed + speedAddPerWave * (_wave - 1);

            int gold = baseGoldOnKill;
            if (goldAddEveryWaves > 0)
            {
                int bonusSteps = (_wave - 1) / goldAddEveryWaves;
                gold += bonusSteps * goldAddAmount;
            }

            e.Configure(hp, speed, gold, crystalDamage: 1);
            e.SetTarget(crystalTarget);
        }

        public void SetSpawning(bool value)
        {
            _enabledSpawning = value;
        }

        public int GetWave() => _wave;

        public void ResetWaves()
        {
            _wave = 1;
            _waveTimer = 0f;
            _spawnTimer = 0f;
            _currentSpawnEvery = spawnEverySecondsStart;
            NotifyWaveChanged();
        }

        private void NotifyWaveChanged()
        {
            if (MergeCore.Core.GameManager.Instance != null)
                MergeCore.Core.GameManager.Instance.NotifyWaveChanged(_wave);
        }
    }
}
