using System.Collections;
using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class ScreenShake : MonoBehaviour
    {
        [SerializeField] private Transform target;

        private Vector3 basePosition;
        private Coroutine shakeRoutine;

        private void Awake()
        {
            if (target == null)
            {
                target = transform;
            }

            basePosition = target.localPosition;
        }

        public void Shake(float intensity, float duration)
        {
            if (shakeRoutine != null)
            {
                StopCoroutine(shakeRoutine);
            }

            shakeRoutine = StartCoroutine(ShakeRoutine(intensity, duration));
        }

        private IEnumerator ShakeRoutine(float intensity, float duration)
        {
            var elapsed = 0f;
            while (elapsed < duration)
            {
                elapsed += Time.unscaledDeltaTime;
                var strength = Mathf.Lerp(intensity, 0f, elapsed / duration);
                target.localPosition = basePosition + new Vector3(Random.Range(-strength, strength), Random.Range(-strength, strength), 0f);
                yield return null;
            }

            target.localPosition = basePosition;
        }
    }
}
