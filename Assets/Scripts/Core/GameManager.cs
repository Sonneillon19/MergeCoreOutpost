using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using MergeCore.Board;
using MergeCore.Units;
using MergeCore.Enemies;
using MergeCore.UI;

namespace MergeCore.Core
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("References")]
        [SerializeField] private BoardManager board;
        [SerializeField] private UnitView unitPrefab;
        [SerializeField] private CrystalHealth crystal;
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private GameOverUI gameOverUI;

        [Header("UI")]
        [SerializeField] private Button btnSummon;
        [SerializeField] private TMP_Text txtGold;
        [SerializeField] private TMP_Text txtHp;
        [SerializeField] private TMP_Text txtWave;

        [Header("Summon / Economy")]
        [SerializeField] private int summonCost = 5;
        [SerializeField] private int startGold = 30;

        [Header("Revive")]
        [SerializeField] private int reviveHpPercent = 50;

        private int _gold;
        private bool _isGameOver;
        private bool _reviveUsed;
        private int _wave = 1;

        private readonly List<UnitView> _selected = new List<UnitView>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            _gold = startGold;

            if (board == null) Debug.LogError("[GameManager] BoardManager no asignado.");
            if (unitPrefab == null) Debug.LogError("[GameManager] unitPrefab no asignado.");
            if (btnSummon == null) Debug.LogError("[GameManager] btnSummon no asignado.");
            if (crystal == null) Debug.LogError("[GameManager] crystal no asignado.");
            if (txtGold == null) Debug.LogError("[GameManager] txtGold no asignado.");
            if (txtHp == null) Debug.LogError("[GameManager] txtHp no asignado.");
            if (txtWave == null) Debug.LogError("[GameManager] txtWave no asignado.");

            if (gameOverUI != null)
            {
                gameOverUI.Bind(
                    onRetry: RestartScene,
                    onRevive: Revive
                );
                gameOverUI.Hide();
            }

            btnSummon.onClick.RemoveAllListeners();
            btnSummon.onClick.AddListener(SummonRandomUnit);

            RefreshHud();
        }

        // ===== HUD =====
        private void RefreshHud()
        {
            if (txtGold != null) txtGold.text = $"Oro: {_gold}";
            if (txtHp != null && crystal != null) txtHp.text = $"Cristal: {crystal.CurrentHp}/{crystal.MaxHp}";
            if (txtWave != null) txtWave.text = $"Oleada: {_wave}";
        }

        public void NotifyWaveChanged(int wave)
        {
            _wave = Mathf.Max(1, wave);
            RefreshHud();
        }

        public void AddGold(int amount)
        {
            if (_isGameOver) return;
            _gold += Mathf.Max(0, amount);
            RefreshHud();
        }

        public void NotifyCrystalHpChanged()
        {
            RefreshHud();
        }

        // ===== GAME OVER =====
        public void GameOver()
        {
            if (_isGameOver) return;

            _isGameOver = true;

            if (spawner != null) spawner.SetSpawning(false);
            if (btnSummon != null) btnSummon.interactable = false;

            if (gameOverUI != null) gameOverUI.Show();

            Time.timeScale = 0f;
        }

        // ===== REVIVE (MVP) =====
        private void Revive()
        {
            if (!_isGameOver) return;
            if (_reviveUsed) return;

            _reviveUsed = true;

            Time.timeScale = 1f;

            int hp = Mathf.Max(1, Mathf.RoundToInt(crystal.MaxHp * (reviveHpPercent / 100f)));
            crystal.ResetHP();
            int diff = crystal.MaxHp - hp;
            if (diff > 0) crystal.TakeDamage(diff);

            ClearAllEnemies();

            if (spawner != null) spawner.SetSpawning(true);
            if (btnSummon != null) btnSummon.interactable = true;

            if (gameOverUI != null) gameOverUI.Hide();

            _isGameOver = false;
            RefreshHud();
        }

        private void ClearAllEnemies()
        {
            var enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
            foreach (var e in enemies)
                if (e != null) Destroy(e.gameObject);
        }

        // ===== RESTART =====
        public void RestartScene()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        // ===== SUMMON =====
        private void SummonRandomUnit()
        {
            if (_isGameOver) return;
            if (_gold < summonCost) return;

            var slot = board.GetRandomFreeSlot();
            if (slot == null) return;

            _gold -= summonCost;

            UnitType type = (UnitType)Random.Range(0, 3);
            int level = 1;

            var unit = Instantiate(unitPrefab);
            unit.name = $"Unit_{type}_L{level}";
            unit.Setup(type, level, OnUnitClicked);

            slot.SetUnit(unit);

            RefreshHud();
        }

        // ===== MERGE =====
        private void OnUnitClicked(UnitView unit)
        {
            if (_isGameOver) return;
            if (unit == null) return;

            if (unit.IsSelected)
            {
                unit.SetSelected(false);
                _selected.Remove(unit);
                return;
            }

            if (_selected.Count > 0)
            {
                var first = _selected[0];
                if (unit.Type != first.Type || unit.Level != first.Level)
                    return;
            }

            unit.SetSelected(true);
            _selected.Add(unit);

            if (_selected.Count == 3)
                TryMerge3();
        }

        private void TryMerge3()
        {
            if (_selected.Count != 3) return;

            var a = _selected[0];
            var b = _selected[1];
            var c = _selected[2];

            if (a.Type != b.Type || a.Type != c.Type) { ClearSelection(); return; }
            if (a.Level != b.Level || a.Level != c.Level) { ClearSelection(); return; }

            var keep = c;
            int newLevel = keep.Level + 1;

            DestroyUnitAndFreeSlot(a);
            DestroyUnitAndFreeSlot(b);

            keep.UpgradeTo(newLevel);
            keep.SetSelected(false);

            _selected.Clear();

            AddGold(1);
        }

        private void DestroyUnitAndFreeSlot(UnitView unit)
        {
            if (unit == null) return;

            var slot = unit.GetSlot();
            if (slot != null)
                slot.ClearUnit();

            Destroy(unit.gameObject);
        }

        private void ClearSelection()
        {
            foreach (var u in _selected)
                if (u != null) u.SetSelected(false);

            _selected.Clear();
        }

        // ===== ENEMIES =====
        public Enemy GetAnyAliveEnemy()
        {
            if (_isGameOver) return null;

            var enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
            if (enemies == null || enemies.Length == 0) return null;

            foreach (var e in enemies)
                if (e != null && !e.IsDead)
                    return e;

            return null;
        }
    }
}
