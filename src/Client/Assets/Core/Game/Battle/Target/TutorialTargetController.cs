// PORTED_CLASS: Assets.Core.Game.Battle.Target.TutorialTargetController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Extensions;

namespace Assets.Core.Game.Battle.Target
{
    public class TutorialTargetController : global::Assets.Core.Game.Battle.Target.TargetController
    {
        // PORTED_RVA: 0x4a75cbc
        public void SetText(string text)
        {
            ((global::Assets.Core.Game.Battle.Target.TutorialTargetContainer)Container).Text.text =
                global::I2.Loc.LocalizationManager.GetTermTranslation(text);
        }

        // PORTED_RVA: 0x4a75db0
        public void SetEnableArrow(bool enable)
        {
            global::Assets.Core.Game.Battle.Target.TutorialTargetContainer container =
                (global::Assets.Core.Game.Battle.Target.TutorialTargetContainer)Container;
            container.ArrowGo.SetActive(enable);
            if (enable)
            {
                container.ArrowAnimation.Play();
            }
        }

        // PORTED_RVA: 0x4a75e64
        public void SetOffset(global::UnityEngine.Vector2 viewOffset)
        {
            global::Assets.Core.Game.Battle.Target.TutorialTargetContainer container =
                (global::Assets.Core.Game.Battle.Target.TutorialTargetContainer)Container;
            global::UnityEngine.Vector3 localPosition = container.RootView.localPosition;
            container.RootView.localPosition = new global::UnityEngine.Vector3(viewOffset.x, viewOffset.y, localPosition.z);
        }

        // PORTED_RVA: 0x4a75f18
        public void SetColor(global::UnityEngine.Color viewColor)
        {
            global::Assets.Core.Game.Battle.Target.TutorialTargetContainer container =
                (global::Assets.Core.Game.Battle.Target.TutorialTargetContainer)Container;
            container.Text.TrySetPreparedColor(viewColor);
            container.ArrowRenderer.color = viewColor;
        }

        // PORTED_RVA: 0x4a75ff0
        public TutorialTargetController()
        {
        }
    }
}
