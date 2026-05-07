using UnityEngine;
using UnityEngine.UI;

namespace ReceiptDungeon
{
    public sealed class BossHealthUI : MonoBehaviour
    {
        [SerializeField] private EnemySpawner spawner;
        [SerializeField] private GameObject root;
        [SerializeField] private Image fillImage;
        [SerializeField] private Text labelText;

        public void Configure(EnemySpawner enemySpawner, GameObject barRoot, Image fill, Text label)
        {
            spawner = enemySpawner;
            root = barRoot;
            fillImage = fill;
            labelText = label;
            Hide();
        }

        private void Update()
        {
            if (spawner == null)
            {
                Hide();
                return;
            }

            EnemyController boss = null;
            var active = spawner.ActiveEnemies;
            for (var i = 0; i < active.Count; i++)
            {
                if (active[i] != null && active[i].IsActive && active[i].IsBoss)
                {
                    boss = active[i];
                    break;
                }
            }

            if (boss == null || boss.Definition == null)
            {
                Hide();
                return;
            }

            root.SetActive(true);
            fillImage.fillAmount = Mathf.Clamp01(boss.Health / boss.Definition.maxHealth);
            labelText.text = boss.Definition.koreanName;
        }

        private void Hide()
        {
            if (root != null)
            {
                root.SetActive(false);
            }
        }
    }
}
