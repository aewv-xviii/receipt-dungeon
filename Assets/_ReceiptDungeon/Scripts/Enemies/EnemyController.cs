using System.Collections;
using UnityEngine;

namespace ReceiptDungeon
{
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class EnemyController : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer spriteRenderer;

        private EnemySpawner spawner;
        private EnemyDefinition definition;
        private Transform target;
        private Font uiFont;
        private Sprite barSprite;
        private float health;
        private float speedMultiplier = 1f;
        private Coroutine flashRoutine;
        private Transform overheadRoot;
        private TextMesh nameText;
        private TextMesh healthText;
        private SpriteRenderer healthBack;
        private SpriteRenderer healthFill;

        public EnemyDefinition Definition => definition;
        public float Health => health;
        public bool IsActive { get; private set; }
        public bool IsBoss => definition != null && definition.isBoss;

        private void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
        }

        private void Update()
        {
            if (!IsActive || target == null || GameManager.Instance == null || !GameManager.Instance.IsCombatRunning)
            {
                return;
            }

            var direction = target.position - transform.position;
            if (direction.sqrMagnitude < 0.15f)
            {
                GameManager.Instance.OnEnemyReachedHero(this);
                spawner.Release(this);
                return;
            }

            transform.position += direction.normalized * definition.moveSpeed * speedMultiplier * spawner.GlobalSpeedMultiplier * Time.deltaTime;
            transform.Rotate(0f, 0f, Mathf.Sin(Time.time * 3f + transform.position.x) * 8f * Time.deltaTime);
            UpdateOverheadUi();
        }

        public void Initialize(EnemyDefinition enemyDefinition, Transform heroTarget, EnemySpawner owner, Font labelFont, Sprite healthBarSprite)
        {
            definition = enemyDefinition;
            target = heroTarget;
            spawner = owner;
            uiFont = labelFont;
            barSprite = healthBarSprite;
            health = definition.maxHealth;
            speedMultiplier = 1f;
            IsActive = true;
            gameObject.SetActive(true);

            spriteRenderer.sprite = definition.sprite;
            spriteRenderer.color = definition.tint;
            transform.localScale = new Vector3(definition.visualScale.x, definition.visualScale.y, 1f);
            name = definition.koreanName;
            EnsureOverheadUi();
            UpdateOverheadUi();
        }

        public void TakeDamage(float amount)
        {
            if (!IsActive)
            {
                return;
            }

            health -= Mathf.Max(0f, amount);
            if (flashRoutine != null)
            {
                StopCoroutine(flashRoutine);
            }

            flashRoutine = StartCoroutine(FlashRoutine());
            GameManager.Instance.Effects.SpawnHitSpark(transform.position);
            UpdateOverheadUi();

            if (health <= 0f)
            {
                Die();
            }
        }

        public void ApplyTemporarySlow(float multiplier, float duration)
        {
            StartCoroutine(SlowRoutine(multiplier, duration));
        }

        public void Deactivate()
        {
            IsActive = false;
            gameObject.SetActive(false);
        }

        private void Die()
        {
            IsActive = false;
            GameManager.Instance.Score.RegisterKill(definition);
            GameManager.Instance.Effects.SpawnPop(transform.position, definition.isBoss ? 1.8f : 1f);
            GameManager.Instance.Effects.SpawnFloatingText(transform.position + Vector3.up * 0.35f, "+" + definition.scoreValue, definition.isBoss ? Color.yellow : Color.white);
            spawner.Release(this);
        }

        private IEnumerator FlashRoutine()
        {
            var original = definition.tint;
            spriteRenderer.color = Color.white;
            transform.localScale *= 1.08f;
            yield return new WaitForSeconds(0.08f);
            if (IsActive)
            {
                spriteRenderer.color = original;
                transform.localScale = new Vector3(definition.visualScale.x, definition.visualScale.y, 1f);
                UpdateOverheadUi();
            }
        }

        private IEnumerator SlowRoutine(float multiplier, float duration)
        {
            speedMultiplier = Mathf.Clamp(multiplier, 0.2f, 1f);
            yield return new WaitForSeconds(duration);
            speedMultiplier = 1f;
        }

        private void EnsureOverheadUi()
        {
            if (overheadRoot == null)
            {
                overheadRoot = new GameObject("Enemy Overhead UI").transform;
                overheadRoot.SetParent(transform, false);

                healthText = CreateText("Health Value", 0.18f, TextAnchor.MiddleCenter, Color.white, 82);
                nameText = CreateText("Name", 0.15f, TextAnchor.MiddleCenter, Color.white, 82);

                healthBack = CreateBar("Health Track", new Color32(22, 22, 30, 230), 80);
                healthFill = CreateBar("Health Fill", new Color32(255, 78, 82, 255), 81);
            }

            if (healthText != null)
            {
                ApplyFont(healthText);
            }

            if (nameText != null)
            {
                ApplyFont(nameText);
            }
        }

        private TextMesh CreateText(string objectName, float size, TextAnchor anchor, Color color, int sortingOrder)
        {
            var textObject = new GameObject(objectName);
            textObject.transform.SetParent(overheadRoot, false);
            var mesh = textObject.AddComponent<TextMesh>();
            mesh.anchor = anchor;
            mesh.alignment = TextAlignment.Center;
            mesh.characterSize = size;
            mesh.fontSize = 42;
            mesh.color = color;
            var renderer = textObject.GetComponent<MeshRenderer>();
            renderer.sortingOrder = sortingOrder;
            return mesh;
        }

        private SpriteRenderer CreateBar(string objectName, Color color, int sortingOrder)
        {
            var bar = new GameObject(objectName);
            bar.transform.SetParent(overheadRoot, false);
            var renderer = bar.AddComponent<SpriteRenderer>();
            renderer.sprite = barSprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return renderer;
        }

        private void ApplyFont(TextMesh mesh)
        {
            if (mesh == null || uiFont == null)
            {
                return;
            }

            mesh.font = uiFont;
            var renderer = mesh.GetComponent<MeshRenderer>();
            renderer.sharedMaterial = uiFont.material;
        }

        private void UpdateOverheadUi()
        {
            if (definition == null || overheadRoot == null)
            {
                return;
            }

            var y = definition.isBoss ? 1.55f : 1.02f;
            var barWidth = definition.isBoss ? 1.85f : 1.1f;
            var healthRatio = definition.maxHealth <= 0f ? 0f : Mathf.Clamp01(health / definition.maxHealth);

            overheadRoot.localPosition = new Vector3(0f, y, 0f);
            overheadRoot.rotation = Quaternion.identity;
            overheadRoot.localScale = new Vector3(
                1f / Mathf.Max(0.1f, transform.localScale.x),
                1f / Mathf.Max(0.1f, transform.localScale.y),
                1f);

            if (healthText != null)
            {
                var displayValue = Mathf.Max(0f, healthRatio * definition.scoreValue * 8f);
                healthText.text = Mathf.CeilToInt(displayValue).ToString("N0");
                healthText.transform.localPosition = new Vector3(0f, 0.26f, 0f);
            }

            if (nameText != null)
            {
                nameText.text = definition.koreanName;
                nameText.transform.localPosition = new Vector3(0f, -0.03f, 0f);
            }

            if (healthBack != null)
            {
                healthBack.sprite = barSprite;
                healthBack.transform.localPosition = new Vector3(0f, 0.11f, 0f);
                healthBack.transform.localScale = new Vector3(barWidth, 0.08f, 1f);
            }

            if (healthFill != null)
            {
                healthFill.sprite = barSprite;
                healthFill.transform.localPosition = new Vector3((healthRatio - 1f) * barWidth * 0.5f, 0.11f, -0.01f);
                healthFill.transform.localScale = new Vector3(barWidth * healthRatio, 0.055f, 1f);
            }
        }
    }
}
