namespace ReceiptDungeon
{
    public sealed class CardRuntime
    {
        public CardDefinition Definition { get; }
        public float CooldownRemaining { get; private set; }

        public bool IsReady => CooldownRemaining <= 0f;

        public CardRuntime(CardDefinition definition)
        {
            Definition = definition;
        }

        public void StartCooldown(float multiplier)
        {
            CooldownRemaining = Definition.cooldown * multiplier;
        }

        public void Tick(float deltaTime)
        {
            if (CooldownRemaining > 0f)
            {
                CooldownRemaining -= deltaTime;
                if (CooldownRemaining < 0f)
                {
                    CooldownRemaining = 0f;
                }
            }
        }

        public void Reset()
        {
            CooldownRemaining = 0f;
        }
    }
}
