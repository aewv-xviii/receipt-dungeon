using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class BossController : MonoBehaviour
    {
        [SerializeField] private EnemyController enemy;

        private void Reset()
        {
            enemy = GetComponent<EnemyController>();
        }

        private void Update()
        {
            if (enemy == null || !enemy.IsActive)
            {
                return;
            }

            transform.localScale += Vector3.one * (Mathf.Sin(Time.time * 4f) * 0.0015f);
        }
    }
}
