// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.QuickButtonDpadProducer
using Assets.Core.Manager;
using Assets.Core.Manager.ModelViews;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class QuickButtonDpadProducer : AbstractDpadProducer
    {
        private readonly DpadModelView _dpadModelView;

        // PORTED_RVA: 0x4ce8fa0
        public QuickButtonDpadProducer(GameManager manager, string quickButtonId)
        {
            _dpadModelView = manager.ModelView.GetQuickButtonDpadModelView(quickButtonId);
        }

        // PORTED_RVA: 0x4ce8ff8
        public override void Add(Vector2 dir, float speed)
        {
            Vector3 direction = Quaternion.Euler(0f, 45f, 0f) * new Vector3(dir.x, 0f, dir.y);
            float angle = new Vector2(direction.x, direction.z).Angle();
            _dpadModelView.SetDpadDirection(direction);
            _dpadModelView.SetDpadAngle(angle);
            _dpadModelView.SetDpadSpeed(speed);
        }

        // PORTED_RVA: 0x4ce90cc
        public override void Reset()
        {
            _dpadModelView.Reset();
            _dpadModelView.SetDpadSpeed(0f);
        }

        // PORTED_RVA: 0x4ce9100
        public override void Stop()
        {
            _dpadModelView.Stop();
            _dpadModelView.SetDpadSpeed(0f);
        }
    }
}
