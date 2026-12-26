// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buttons.CompanionAimCircle
using Assets.Core.Game.Battle.AreaField;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.MainUI.Buttons
{
    public sealed class CompanionAimCircle
    {
        private readonly TelegraphController _circle;

        // PORTED_RVA: 0x4d01e20
        private CompanionAimCircle(TelegraphController circle)
        {
            _circle = circle;
        }

        // PORTED_RVA: 0x4d01ac8
        public static CompanionAimCircle TryCreate(GameManager manager, BattleController battleController, string prefabId, float radius, Vector3 position)
        {
            if (radius <= 0f || string.IsNullOrEmpty(prefabId))
            {
                return null;
            }

            TelegraphController prefab = manager.LoadManager.GetLoader(LoaderType.Sfx).GetComponent<TelegraphController>(prefabId);
            return new CompanionAimCircle(Create(prefab, battleController, radius, position, null));
        }

        // PORTED_RVA: 0x4d01be0
        public void Show(Vector3 position)
        {
            _circle.Container.Transform.position = position;
        }

        // PORTED_RVA: 0x4d01c0c
        public void SetColor(Color color)
        {
            _circle.SetColor(color);
        }

        // PORTED_RVA: 0x4d01dc4
        public void Destroy()
        {
            Dispose(_circle);
        }

        // PORTED_RVA: 0x4d01fe0
        private static void Dispose(TelegraphController circle)
        {
            if (circle != null)
            {
                circle.Dispose();
            }
        }

        // PORTED_RVA: 0x4d01e50
        private static TelegraphController Create(TelegraphController prefab, BattleController battleController, float radius, Vector3 position, string configId)
        {
            TelegraphController circle = Object.Instantiate(prefab, battleController.LocationController.transform);
            circle.DestroyAfterDispose();
            circle.Init(battleController.BattleContext, position, Vector3.zero, float.MaxValue, radius, 360f, null, configId);
            circle.Container.ScaleAnimation.Stop();
            circle.Container.ScaleAnimation.Play(true);
            return circle;
        }
    }
}
