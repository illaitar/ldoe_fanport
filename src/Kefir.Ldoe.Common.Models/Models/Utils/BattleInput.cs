// PORTED_CLASS: Models.Utils.BattleInput
using Models.Maths;

namespace Models.Utils
{
    public readonly struct BattleInput
    {
        // PORTED_RVA: 0x8a876fc
        public bool VelocityInput { get; }

        // PORTED_RVA: 0x8a87704
        public Vector2D Velocity { get; }

        // PORTED_RVA: 0x8a8770c
        public byte TargetType { get; }

        // PORTED_RVA: 0x8a87714
        public int TargetUid { get; }

        // PORTED_RVA: 0x8a8771c
        public Vector2D TargetPoint { get; }

        // PORTED_RVA: 0x8a87724
        public bool SpellCastInput { get; }

        // PORTED_RVA: 0x8a8772c
        public string SpellCastSpellId { get; }

        // PORTED_RVA: 0x8a87734
        public long SpellCastClientStartTs { get; }

        // PORTED_RVA: 0x8a8773c
        public bool StopCastInput { get; }

        // PORTED_RVA: 0x8a87744
        public bool IsInventoryItemSpell => !string.IsNullOrEmpty(SpellCastInventoryId) && !string.IsNullOrEmpty(SpellCastSlotId);

        // PORTED_RVA: 0x8a87780
        public string SpellCastInventoryId { get; }

        // PORTED_RVA: 0x8a87788
        public string SpellCastSlotId { get; }

        // PORTED_RVA: 0x8a87790
        public byte StealthInput { get; }

        // PORTED_RVA: 0x8a87798
        public bool ChatMode { get; }

        // PORTED_RVA: 0x8a877a0
        public BattleInput(bool velocityInput, Vector2D velocity, byte targetType, int targetUid, Vector2D targetPoint, bool spellCastInput, string spellCastSpellId, long spellCastClientStartTs, bool stopCastInput, string spellCastInventoryId, string spellCastSlotId, byte stealthInput, bool chatMode)
        {
            VelocityInput = velocityInput;
            Velocity = velocity;
            TargetType = targetType;
            TargetUid = targetUid;
            TargetPoint = targetPoint;
            SpellCastInput = spellCastInput;
            SpellCastSpellId = spellCastSpellId;
            SpellCastClientStartTs = spellCastClientStartTs;
            StopCastInput = stopCastInput;
            SpellCastInventoryId = spellCastInventoryId;
            SpellCastSlotId = spellCastSlotId;
            StealthInput = stealthInput;
            ChatMode = chatMode;
        }

        // PORTED_RVA: 0x8a87834
        private bool Equals(BattleInput another)
        {
            return VelocityInput == another.VelocityInput
                && Velocity == another.Velocity
                && TargetType == another.TargetType
                && TargetUid == another.TargetUid
                && TargetPoint == another.TargetPoint
                && SpellCastInput == another.SpellCastInput
                && SpellCastSpellId == another.SpellCastSpellId
                && SpellCastClientStartTs == another.SpellCastClientStartTs
                && StopCastInput == another.StopCastInput
                && SpellCastInventoryId == another.SpellCastInventoryId
                && SpellCastSlotId == another.SpellCastSlotId
                && StealthInput == another.StealthInput
                && ChatMode == another.ChatMode;
        }

        // PORTED_RVA: 0x8a879f0
        public override bool Equals(object another)
        {
            return another is BattleInput other && Equals(other);
        }

        // PORTED_RVA: 0x8a87a80
        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        // PORTED_RVA: 0x8a87aec
        public override string ToString()
        {
            return string.Format("{0} {1} {2} {3} {4} {5} {6} {7} {8} {9} {10}",
                VelocityInput,
                Velocity.ToString(),
                TargetType,
                TargetUid,
                TargetPoint.ToString(),
                SpellCastInput.ToString(),
                SpellCastSpellId,
                SpellCastClientStartTs,
                StopCastInput,
                SpellCastInventoryId,
                SpellCastSlotId);
        }
    }
}
