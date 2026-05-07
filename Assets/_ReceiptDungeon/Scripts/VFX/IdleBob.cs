using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class IdleBob : MonoBehaviour
    {
        [SerializeField] private float amplitude = 0.08f;
        [SerializeField] private float speed = 2.4f;
        [SerializeField] private float scaleAmount = 0.025f;

        private Vector3 basePosition;
        private Vector3 baseScale;
        private float offset;

        private void Awake()
        {
            basePosition = transform.localPosition;
            baseScale = transform.localScale;
            offset = Random.Range(0f, 10f);
        }

        private void Update()
        {
            var wave = Mathf.Sin(Time.time * speed + offset);
            transform.localPosition = basePosition + Vector3.up * (wave * amplitude);
            transform.localScale = baseScale * (1f + wave * scaleAmount);
        }
    }
}
