using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class FloatingText : MonoBehaviour
    {
        [SerializeField] private TextMesh textMesh;

        private float lifetime = 0.75f;
        private float elapsed;
        private Color startColor;

        private void Awake()
        {
            if (textMesh == null)
            {
                textMesh = GetComponent<TextMesh>();
            }
        }

        public void Initialize(string text, Color color, Font font)
        {
            textMesh.text = text;
            textMesh.color = color;
            textMesh.fontSize = 54;
            textMesh.anchor = TextAnchor.MiddleCenter;
            if (font != null)
            {
                textMesh.font = font;
            }

            startColor = color;
            elapsed = 0f;
        }

        private void Update()
        {
            elapsed += Time.deltaTime;
            transform.position += Vector3.up * (1.35f * Time.deltaTime);
            var t = Mathf.Clamp01(elapsed / lifetime);
            var color = startColor;
            color.a = 1f - t;
            textMesh.color = color;

            if (elapsed >= lifetime)
            {
                Destroy(gameObject);
            }
        }
    }
}
