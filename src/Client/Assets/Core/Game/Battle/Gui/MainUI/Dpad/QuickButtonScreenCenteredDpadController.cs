// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Dpad.QuickButtonScreenCenteredDpadController
using Assets.Core.Game.Battle.Touch;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Dpad
{
    public class QuickButtonScreenCenteredDpadController : QuickButtonDpadController
    {
        // PORTED_RVA: 0x4ce9134
        protected override Vector2 CalculateStartPosition(TouchControllerGesture gesture)
        {
            return new Vector2(Screen.width / 2f, Screen.height / 2f);
        }

        // PORTED_RVA: 0x4ce915c
        protected override (Vector2, float, Vector2) CalculateSwipeData(TouchControllerGesture gesture, Vector2 startPosition, DpadContainer container)
        {
            Vector2 delta = gesture.Position - startPosition;
            float radius = Screen.height * 0.4f;
            Vector2 joystickPos = delta.normalized * Mathf.Min(delta.magnitude, radius);
            Vector2 direction = (gesture.Position - startPosition).normalized;
            float speed = joystickPos.magnitude / radius;
            return (-direction, speed, joystickPos);
        }

        // PORTED_RVA: 0x4ce92fc
        public QuickButtonScreenCenteredDpadController()
        {
        }
    }
}
