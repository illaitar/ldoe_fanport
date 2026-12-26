// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera.PhotoEmptionButton
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera
{
    public class PhotoEmptionButton : global::UnityEngine.MonoBehaviour, global::UnityEngine.EventSystems.IPointerClickHandler, global::UnityEngine.EventSystems.IEventSystemHandler
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image Icon;

        // PORTED_RVA: 0x4cd08c4
        public event global::System.Action<global::Assets.Core.Game.Battle.Gui.MainUI.PhotoCamera.PhotoEmptionButton> OnClick;

        // PORTED_RVA: 0x4cd0f28
        public int Index { get; private set; }

        // PORTED_RVA: 0x4cd0f38
        public string SpriteName { get; private set; }

        // PORTED_RVA: 0x4cd040c
        public void Init(global::Assets.Core.Manager.GameManager manager, global::System.Tuple<string, int> param)
        {
            SpriteName = param.Item1;
            Icon.sprite = manager.LoadManager.GetSprite(SpriteName);
            Icon.SetNativeSize();
            Index = param.Item2;
        }

        // PORTED_RVA: 0x4cd0f48
        public void OnPointerClick(global::UnityEngine.EventSystems.PointerEventData eventData)
        {
            OnClick?.Invoke(this);
        }

        // PORTED_RVA: 0x4cd0f68
        public PhotoEmptionButton()
        {
        }
    }
}
