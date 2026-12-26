// PORTED_CLASS: Assets.Core.Game.Battle.InputModule.GamepadMapNavigation
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.InputModule
{
    public static class GamepadMapNavigation
    {
        // PORTED_RVA: 0x4a9ed98
        public static bool TryReadBuilderCamera(global::Assets.Core.Game.Battle.InputModule.InputController input, out global::UnityEngine.Vector2 pan, out float zoom)
        {
            pan = global::UnityEngine.Vector2.zero;
            zoom = 0f;
            if (input == null || !input.Inited || !input.CanProcessExternalInput || !input.Gamepad.Ready)
            {
                return false;
            }

            if (input.InputModel.StateMachine.State != global::Assets.Core.Game.Battle.InputModule.InputState.Building || input.IsPointerPressed)
            {
                return false;
            }

            pan = input.InputModel.CameraPan;
            if (input.InputModel.CameraZoomIsGamepad)
            {
                zoom = input.InputModel.CameraZoom;
            }

            return true;
        }

        // PORTED_RVA: 0x4a9eedc
        public static global::UnityEngine.Vector3 WorldDelta(global::UnityEngine.Camera camera, global::UnityEngine.Vector2 direction, float deltaTime, float speed)
        {
            if (camera == null || speed <= 0f || deltaTime <= 0f || direction == global::UnityEngine.Vector2.zero)
            {
                return global::UnityEngine.Vector3.zero;
            }

            global::UnityEngine.Vector2 center = camera.pixelRect.center;
            global::UnityEngine.Plane plane = new global::UnityEngine.Plane(global::UnityEngine.Vector3.up, global::UnityEngine.Vector3.zero);
            global::UnityEngine.Ray centerRay = camera.ScreenPointToRay(center);
            float offset = camera.pixelHeight * speed * deltaTime;
            global::UnityEngine.Ray offsetRay = camera.ScreenPointToRay(center + direction * offset);
            if (plane.Raycast(centerRay, out float centerEnter) && plane.Raycast(offsetRay, out float offsetEnter))
            {
                return offsetRay.GetPoint(offsetEnter) - centerRay.GetPoint(centerEnter);
            }

            return global::UnityEngine.Vector3.zero;
        }
    }
}
