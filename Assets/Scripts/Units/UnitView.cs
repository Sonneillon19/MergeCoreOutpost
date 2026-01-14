using TMPro;
using UnityEngine;
using UnityEngine.UI;
using MergeCore.Board;
using MergeCore.Enemies;

namespace MergeCore.Units
{
    public enum UnitType
    {
        Archer = 0,
        Mage = 1,
        Warrior = 2
    }

    public class UnitView : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TMP_Text label;
        [SerializeField] private Button button;

        public UnitType Type { get; private set; }
        public int Level { get; private set; }
        public bool IsSelected { get; private set; }

        // Combat simple
        public float AttackCooldown => GetAttackCooldown(Type);
        public int Damage => GetDamage(Type, Level);

        private float _attackTimer;

        private BoardSlot _slot;
        private System.Action<UnitView> _onClicked;

        private void Reset()
        {
            button = GetComponent<Button>();
            label = GetComponentInChildren<TMP_Text>();
        }

        public void Setup(UnitType type, int level, System.Action<UnitView> onClicked)
        {
            Type = type;
            Level = Mathf.Max(1, level);
            _onClicked = onClicked;

            if (button == null) button = GetComponent<Button>();
            if (label == null) label = GetComponentInChildren<TMP_Text>();

            RefreshLabel();

            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(() => _onClicked?.Invoke(this));

            SetSelected(false);
            _attackTimer = Random.Range(0f, 0.35f); // desfasar un poquito ataques
        }

        private void Update()
        {
            // Ataque automático (MVP)
            _attackTimer += Time.deltaTime;
            if (_attackTimer >= AttackCooldown)
            {
                _attackTimer = 0f;

                // Pregunta al GameManager por un enemigo para atacar
                var gm = MergeCore.Core.GameManager.Instance;
                if (gm == null) return;

                Enemy target = gm.GetAnyAliveEnemy();
                if (target != null)
                {
                    target.TakeDamage(Damage);
                }
            }
        }

        public void SetSlot(BoardSlot slot) => _slot = slot;
        public BoardSlot GetSlot() => _slot;

        public void SetSelected(bool selected)
        {
            IsSelected = selected;
            transform.localScale = selected ? Vector3.one * 1.05f : Vector3.one;
        }

        public void UpgradeTo(int newLevel)
        {
            Level = Mathf.Max(1, newLevel);
            RefreshLabel();
        }

        private void RefreshLabel()
        {
            if (label != null)
                label.text = $"{Type.ToString().ToUpper()} L{Level}";
        }

        private static int GetDamage(UnitType type, int level)
        {
            int baseDmg = type switch
            {
                UnitType.Archer => 2,
                UnitType.Mage => 3,
                UnitType.Warrior => 4,
                _ => 2
            };
            return baseDmg * Mathf.Max(1, level);
        }

        private static float GetAttackCooldown(UnitType type)
        {
            return type switch
            {
                UnitType.Archer => 0.75f,
                UnitType.Mage => 1.10f,
                UnitType.Warrior => 1.40f,
                _ => 1.0f
            };
        }
    }
}
