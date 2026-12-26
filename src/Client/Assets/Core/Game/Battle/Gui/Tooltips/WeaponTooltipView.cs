// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltips.WeaponTooltipView
namespace Assets.Core.Game.Battle.Gui.Tooltips
{
    public class WeaponTooltipView : global::Assets.Core.Game.Battle.Gui.Tooltips.BaseTooltipView<global::Assets.Core.Game.Battle.Gui.Tooltips.WeaponTooltipParams>
    {
        [global::UnityEngine.SpaceAttribute]
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _caption;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _description;
        [global::UnityEngine.SerializeField]
        private global::System.Collections.Generic.List<global::Assets.Core.Game.Battle.Gui.Tooltips.WeaponModTooltipView> _mods;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _perkSeparator;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.Tooltips.WeaponModTooltipView _perkView;
        [global::UnityEngine.SerializeField]
        private global::TMPro.CustomText _stats;

        // PORTED_RVA: 0x4c8d74c
        protected override void InnerShow(global::Assets.Core.Game.Battle.Gui.Tooltips.WeaponTooltipParams tooltipParams)
        {
            _caption.SetText(tooltipParams.Caption);
            _description.SetText(tooltipParams.Description);
            ShowMods(tooltipParams.Mods);
            ShowPerk(tooltipParams.ShowPerkSeparator, tooltipParams.Perk);
            _stats.text = tooltipParams.Stats;
        }

        // PORTED_RVA: 0x4c8d7c4
        private void ShowMods(global::System.Collections.Generic.IReadOnlyList<global::System.ValueTuple<global::UnityEngine.Sprite, string, global::UnityEngine.Color>> modParams)
        {
            int count = modParams != null ? global::System.Math.Min(_mods.Count, modParams.Count) : 0;
            for (int i = 0; i < count; i++)
            {
                global::Assets.Core.Game.Battle.Gui.Tooltips.WeaponModTooltipView modView = _mods[i];
                global::System.ValueTuple<global::UnityEngine.Sprite, string, global::UnityEngine.Color> modParam = modParams[i];
                modView.SetImage(modParam.Item1);
                modView.SetModName(modParam.Item2);
                modView.SetModColor(modParam.Item3);
                modView.SetActive(true);
            }

            for (int i = count; i < _mods.Count; i++)
            {
                _mods[i].SetActive(false);
            }
        }

        // PORTED_RVA: 0x4c8da64
        private void ShowPerk(bool showPerk, global::System.ValueTuple<global::UnityEngine.Sprite, string> perk)
        {
            _perkSeparator.enabled = showPerk;
            if (showPerk)
            {
                _perkView.SetImage(perk.Item1);
                _perkView.SetModName(perk.Item2);
            }

            _perkView.SetActive(showPerk);
        }

        // PORTED_RVA: 0x4c8daf8
        // PORTED_RVA: 0x4c8dd1c
        public override void Dispose()
        {
            base.Dispose();
            _caption.Release();
            _description.Release();
            _mods.ForEach(mod => mod.Dispose());
            _perkView.Dispose();
            _stats.Release();
        }

        // PORTED_RVA: 0x4c8dc64
        public WeaponTooltipView()
        {
        }
    }
}
