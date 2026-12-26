// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.WeaponModTooltipView
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class WeaponModTooltipView : global::Assets.Core.Sync.Views.SimpleView
    {
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _modNameLabel;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _modIcon;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _background;

        // PORTED_RVA: 0x4c8d5a0
        public void SetModName(string modName)
        {
            _modNameLabel.text = modName;
        }

        // PORTED_RVA: 0x4c8d5b8
        public void SetModColor(global::UnityEngine.Color modColor)
        {
            _modNameLabel.color = modColor;
        }

        // PORTED_RVA: 0x4c8d5d0
        public void SetImage(global::UnityEngine.Sprite spriteItem)
        {
            _modIcon.sprite = spriteItem;
        }

        // PORTED_RVA: 0x4c8d5e8
        public void Dispose()
        {
            _modNameLabel.Release();
        }

        // PORTED_RVA: 0x4c8d600
        public WeaponModTooltipView()
        {
        }
    }
}
