using UnityEngine;

namespace MergeCore.Core
{
    public class CrystalHealth : MonoBehaviour
    {
        [SerializeField] private int maxHp = 20;

        public int MaxHp => maxHp;
        public int CurrentHp { get; private set; }

        private void Awake()
        {
            CurrentHp = maxHp;
        }

        public void ResetHP()
        {
            CurrentHp = maxHp;
        }

        public void TakeDamage(int dmg)
        {
            if (CurrentHp <= 0) return;

            CurrentHp -= Mathf.Max(1, dmg);
            CurrentHp = Mathf.Max(0, CurrentHp);

            // Notificar HUD
            if (GameManager.Instance != null)
                GameManager.Instance.NotifyCrystalHpChanged();

            if (CurrentHp == 0)
            {
                if (GameManager.Instance != null)
                    GameManager.Instance.GameOver();
            }
        }
    }
}
