using UnityEngine;

namespace MergeCore.Enemies
{
    public class Enemy : MonoBehaviour
    {
        [Header("Runtime Stats")]
        [SerializeField] private int maxHp = 10;
        [SerializeField] private float moveSpeed = 1.5f;
        [SerializeField] private int damageToCrystal = 1;
        [SerializeField] private int goldOnKill = 2;

        [Header("Refs")]
        [SerializeField] private Transform target; // Crystal

        private int _hp;
        public bool IsDead => _hp <= 0;

        public void Configure(int hp, float speed, int goldReward, int crystalDamage = 1)
        {
            maxHp = Mathf.Max(1, hp);
            moveSpeed = Mathf.Max(0.1f, speed);
            goldOnKill = Mathf.Max(0, goldReward);
            damageToCrystal = Mathf.Max(1, crystalDamage);

            _hp = maxHp;
        }

        public void SetTarget(Transform crystal)
        {
            target = crystal;
        }

        private void Awake()
        {
            _hp = maxHp;
        }

        private void Update()
        {
            if (IsDead) return;
            if (target == null) return;

            transform.position = Vector3.MoveTowards(transform.position, target.position, moveSpeed * Time.deltaTime);

            if (Vector3.Distance(transform.position, target.position) <= 0.35f)
            {
                var ch = target.GetComponent<MergeCore.Core.CrystalHealth>();
                if (ch != null) ch.TakeDamage(damageToCrystal);

                // Si pegó al cristal, muere sin recompensa
                Die(giveReward: false);
            }
        }

        public void TakeDamage(int dmg)
        {
            if (IsDead) return;

            _hp -= Mathf.Max(1, dmg);
            if (_hp <= 0) Die(giveReward: true);
        }

        private void Die(bool giveReward)
        {
            _hp = 0;

            if (giveReward && MergeCore.Core.GameManager.Instance != null)
                MergeCore.Core.GameManager.Instance.AddGold(goldOnKill);

            Destroy(gameObject);
        }
    }
}
