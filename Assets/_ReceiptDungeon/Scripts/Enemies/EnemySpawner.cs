using System.Collections.Generic;
using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class EnemySpawner : MonoBehaviour
    {
        [SerializeField] private List<EnemyDefinition> enemyDefinitions = new List<EnemyDefinition>();
        [SerializeField] private EnemyDefinition bossDefinition;
        [SerializeField] private Transform heroTarget;
        [SerializeField] private Sprite fallbackSprite;
        [SerializeField] private Sprite healthBarSprite;
        [SerializeField] private Font labelFont;

        private readonly List<EnemyController> activeEnemies = new List<EnemyController>();
        private readonly Stack<EnemyController> pool = new Stack<EnemyController>();
        private float spawnTimer;
        private bool bossSpawned;

        public IReadOnlyList<EnemyController> ActiveEnemies => activeEnemies;
        public float GlobalSpeedMultiplier { get; private set; } = 1f;

        private void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsCombatRunning)
            {
                return;
            }

            spawnTimer -= Time.deltaTime;
            if (spawnTimer <= 0f)
            {
                SpawnRegularEnemy();
                spawnTimer = GetSpawnInterval();
            }
        }

        public void Configure(List<EnemyDefinition> regularEnemies, EnemyDefinition boss, Transform target, Sprite fallback, Font worldFont, Sprite barSprite)
        {
            enemyDefinitions = regularEnemies;
            bossDefinition = boss;
            heroTarget = target;
            fallbackSprite = fallback;
            labelFont = worldFont;
            healthBarSprite = barSprite;
        }

        public void ResetSpawner()
        {
            for (var i = activeEnemies.Count - 1; i >= 0; i--)
            {
                Release(activeEnemies[i]);
            }

            activeEnemies.Clear();
            pool.Clear();
            spawnTimer = 0.25f;
            bossSpawned = false;
            GlobalSpeedMultiplier = 1f;
        }

        public void Release(EnemyController enemy)
        {
            if (enemy == null)
            {
                return;
            }

            activeEnemies.Remove(enemy);
            enemy.Deactivate();
            pool.Push(enemy);
        }

        public EnemyController GetNearestEnemy(Vector3 position)
        {
            EnemyController best = null;
            var bestDistance = float.MaxValue;
            for (var i = 0; i < activeEnemies.Count; i++)
            {
                var enemy = activeEnemies[i];
                if (enemy == null || !enemy.IsActive)
                {
                    continue;
                }

                var distance = (enemy.transform.position - position).sqrMagnitude;
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    best = enemy;
                }
            }

            return best;
        }

        public EnemyController GetHighestHealthEnemy()
        {
            EnemyController best = null;
            var bestHealth = float.MinValue;
            for (var i = 0; i < activeEnemies.Count; i++)
            {
                var enemy = activeEnemies[i];
                if (enemy == null || !enemy.IsActive)
                {
                    continue;
                }

                if (enemy.Health > bestHealth)
                {
                    bestHealth = enemy.Health;
                    best = enemy;
                }
            }

            return best;
        }

        public List<EnemyController> GetEnemiesInRadius(Vector3 center, float radius)
        {
            var result = new List<EnemyController>();
            var radiusSqr = radius * radius;
            for (var i = 0; i < activeEnemies.Count; i++)
            {
                var enemy = activeEnemies[i];
                if (enemy != null && enemy.IsActive && (enemy.transform.position - center).sqrMagnitude <= radiusSqr)
                {
                    result.Add(enemy);
                }
            }

            return result;
        }

        public List<EnemyController> GetEnemiesInSweep(Vector3 center, float width, float height)
        {
            var result = new List<EnemyController>();
            for (var i = 0; i < activeEnemies.Count; i++)
            {
                var enemy = activeEnemies[i];
                if (enemy == null || !enemy.IsActive)
                {
                    continue;
                }

                var delta = enemy.transform.position - center;
                if (Mathf.Abs(delta.x) <= width * 0.5f && Mathf.Abs(delta.y) <= height * 0.5f)
                {
                    result.Add(enemy);
                }
            }

            return result;
        }

        public void SpawnBoss()
        {
            if (bossSpawned || bossDefinition == null)
            {
                return;
            }

            bossSpawned = true;
            SpawnEnemy(bossDefinition, new Vector3(0f, 4.65f, 0f));
        }

        public void AddSlow(float amount)
        {
            GlobalSpeedMultiplier = Mathf.Clamp(GlobalSpeedMultiplier * (1f - amount), 0.45f, 1f);
        }

        private void SpawnRegularEnemy()
        {
            if (enemyDefinitions == null || enemyDefinitions.Count == 0)
            {
                return;
            }

            var progress = GameManager.Instance.Timer.Normalized;
            var maxIndex = Mathf.Clamp(Mathf.FloorToInt(Mathf.Lerp(1f, enemyDefinitions.Count, progress)), 1, enemyDefinitions.Count);
            var definition = enemyDefinitions[Random.Range(0, maxIndex)];
            SpawnEnemy(definition, GetSpawnPosition());
        }

        private void SpawnEnemy(EnemyDefinition definition, Vector3 position)
        {
            var enemy = pool.Count > 0 ? pool.Pop() : CreateEnemy();
            enemy.transform.position = position;
            enemy.Initialize(definition, heroTarget, this, labelFont, healthBarSprite);
            activeEnemies.Add(enemy);
        }

        private EnemyController CreateEnemy()
        {
            var enemyObject = new GameObject("Enemy");
            enemyObject.transform.SetParent(transform);
            var renderer = enemyObject.AddComponent<SpriteRenderer>();
            renderer.sprite = fallbackSprite;
            renderer.sortingOrder = 10;
            var enemy = enemyObject.AddComponent<EnemyController>();
            return enemy;
        }

        private Vector3 GetSpawnPosition()
        {
            const float halfWidth = 5.55f;
            const float topY = 5.9f;
            const float sideMinY = -2.25f;
            var side = Random.Range(0, 3);
            if (side == 0)
            {
                return new Vector3(Random.Range(-halfWidth + 0.6f, halfWidth - 0.6f), topY, 0f);
            }

            var x = side == 1 ? -halfWidth : halfWidth;
            return new Vector3(x, Random.Range(sideMinY, topY), 0f);
        }

        private float GetSpawnInterval()
        {
            var progress = GameManager.Instance.Timer.Normalized;
            return Mathf.Lerp(0.95f, 0.34f, progress);
        }
    }
}
