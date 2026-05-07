using System.Collections;
using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class SimpleVFX : MonoBehaviour
    {
        [SerializeField] private Sprite circleSprite;
        [SerializeField] private Sprite squareSprite;
        [SerializeField] private Sprite starSprite;
        [SerializeField] private Font floatingTextFont;

        public void Configure(Sprite circle, Sprite square, Sprite star, Font font)
        {
            circleSprite = circle;
            squareSprite = square;
            starSprite = star;
            floatingTextFont = font;
        }

        public void SpawnFloatingText(Vector3 position, string text, Color color)
        {
            var obj = new GameObject("FloatingText");
            obj.transform.position = position;
            var mesh = obj.AddComponent<TextMesh>();
            var floating = obj.AddComponent<FloatingText>();
            floating.Initialize(text, color, floatingTextFont);
        }

        public void SpawnHitSpark(Vector3 position)
        {
            StartCoroutine(SpriteBurst(position, starSprite, new Color(1f, 0.82f, 0.18f, 1f), 0.36f, 0.25f, 0.78f));
        }

        public void SpawnPop(Vector3 position, float scale)
        {
            StartCoroutine(SpriteBurst(position, circleSprite, new Color(1f, 0.74f, 0.18f, 0.72f), 0.5f * scale, 0.38f, 1.7f * scale));
        }

        public void SpawnBeam(Vector3 from, Vector3 to)
        {
            var midpoint = (from + to) * 0.5f;
            var delta = to - from;
            var obj = CreateSpriteObject("PointBeam", squareSprite, new Color(1f, 0.82f, 0.12f, 0.96f), midpoint, 50);
            obj.transform.right = delta.normalized;
            obj.transform.localScale = new Vector3(delta.magnitude, 0.13f, 1f);
            StartCoroutine(FadeAndDestroy(obj, 0.18f));
        }

        public void SpawnSweep(Vector3 center, float width, float height)
        {
            var obj = CreateSpriteObject("ReceiptSweep", squareSprite, new Color(0.72f, 1f, 0.58f, 0.44f), center, 49);
            obj.transform.localScale = new Vector3(width, height, 1f);
            StartCoroutine(FadeAndDestroy(obj, 0.22f));
        }

        public void SpawnExplosion(Vector3 center, float radius)
        {
            var obj = CreateSpriteObject("PointBomb", circleSprite, new Color(1f, 0.85f, 0.22f, 0.68f), center, 48);
            obj.transform.localScale = Vector3.one * 0.2f;
            StartCoroutine(ScaleFadeAndDestroy(obj, radius * 2f, 0.36f));
        }

        public void SpawnSlash(Vector3 center)
        {
            var obj = CreateSpriteObject("CouponSlash", squareSprite, new Color(0.95f, 0.42f, 1f, 0.9f), center, 51);
            obj.transform.localScale = new Vector3(2.2f, 0.14f, 1f);
            obj.transform.rotation = Quaternion.Euler(0f, 0f, -28f);
            StartCoroutine(FadeAndDestroy(obj, 0.16f));
        }

        private GameObject CreateSpriteObject(string objectName, Sprite sprite, Color color, Vector3 position, int sortingOrder)
        {
            var obj = new GameObject(objectName);
            obj.transform.SetParent(transform);
            obj.transform.position = position;
            var renderer = obj.AddComponent<SpriteRenderer>();
            renderer.sprite = sprite;
            renderer.color = color;
            renderer.sortingOrder = sortingOrder;
            return obj;
        }

        private IEnumerator SpriteBurst(Vector3 position, Sprite sprite, Color color, float startScale, float duration, float endScale)
        {
            var obj = CreateSpriteObject("SpriteBurst", sprite, color, position, 55);
            obj.transform.localScale = Vector3.one * startScale;
            yield return ScaleFadeAndDestroy(obj, endScale, duration);
        }

        private IEnumerator FadeAndDestroy(GameObject obj, float duration)
        {
            var renderer = obj.GetComponent<SpriteRenderer>();
            var color = renderer.color;
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                color.a = 1f - t;
                renderer.color = color;
                yield return null;
            }

            Destroy(obj);
        }

        private IEnumerator ScaleFadeAndDestroy(GameObject obj, float endScale, float duration)
        {
            var renderer = obj.GetComponent<SpriteRenderer>();
            var startScale = obj.transform.localScale.x;
            var color = renderer.color;
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                var t = Mathf.Clamp01(elapsed / duration);
                obj.transform.localScale = Vector3.one * Mathf.Lerp(startScale, endScale, t);
                color.a = 1f - t;
                renderer.color = color;
                yield return null;
            }

            Destroy(obj);
        }
    }
}
