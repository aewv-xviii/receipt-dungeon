using UnityEngine;

namespace ReceiptDungeon
{
    public sealed class RunTimer : MonoBehaviour
    {
        [SerializeField] private float duration = 60f;

        public float Elapsed { get; private set; }
        public float Duration => duration;
        public float Remaining => Mathf.Max(0f, duration - Elapsed);
        public float Normalized => duration <= 0f ? 1f : Mathf.Clamp01(Elapsed / duration);

        public void Configure(float seconds)
        {
            duration = Mathf.Max(1f, seconds);
        }

        public void ResetTimer()
        {
            Elapsed = 0f;
        }

        public void Tick(float deltaTime)
        {
            Elapsed = Mathf.Min(duration, Elapsed + deltaTime);
        }
    }
}
