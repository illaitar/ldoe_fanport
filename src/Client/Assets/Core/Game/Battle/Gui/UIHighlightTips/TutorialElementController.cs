// PORTED_CLASS: Assets.Core.Game.Battle.Gui.UIHighlightTips.TutorialElementController
namespace Assets.Core.Game.Battle.Gui.UIHighlightTips
{
    public class TutorialElementController : global::UnityEngine.MonoBehaviour
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGroup _stateGroup;

        // PORTED_RVA: 0x4c882f8
        public void SetParent(global::UnityEngine.Transform parent)
        {
            transform.SetParent(parent, false);
        }

        // PORTED_RVA: 0x4c87f74
        public void SetViewType(int viewState)
        {
            _stateGroup.State = viewState;
        }

        // PORTED_RVA: 0x4c88324
        public void DisableMask()
        {
            global::UnityEngine.UI.MaskableGraphic[] graphics = GetComponentsInChildren<global::UnityEngine.UI.MaskableGraphic>(true);
            for (int i = 0; i < graphics.Length; i++)
            {
                global::UnityEngine.UI.MaskableGraphic graphic = graphics[i];
                graphic.maskable = false;
                graphic.RecalculateMasking();
            }
        }

        // PORTED_RVA: 0x4c883e4
        public TutorialElementController()
        {
        }
    }
}
