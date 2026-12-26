// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.SyncSpellButtonDpadProducer
using Assets.Core.Sync.Controllers.Battle.Spells;
using Models.Maths;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class SyncSpellButtonDpadProducer : AbstractDpadProducer
    {
        private readonly SpellDpadInputController _dpadInputController;

        // PORTED_RVA: 0x4ceab24
        public SyncSpellButtonDpadProducer(SpellDpadInputController dpadInputController)
        {
            _dpadInputController = dpadInputController;
        }

        // PORTED_RVA: 0x4ceab5c
        public override void Add(Vector2 dpadDir, float speed)
        {
            Vector3 direction = Quaternion.Euler(0f, 45f, 0f) * new Vector3(dpadDir.x, 0f, dpadDir.y);
            _dpadInputController.SetPoint(new Vector2D(direction.x, direction.z) * Mathf.Clamp01(speed));
        }

        // PORTED_RVA: 0x4ceac58
        public override void Reset()
        {
            _dpadInputController.Use();
        }

        // PORTED_RVA: 0x4ceac78
        public override void Stop()
        {
        }
    }
}
