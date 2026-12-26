// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionCellController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Gui.MainUI.Buffs
{
    public class BuffDescriptionCellController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Gui.MainUI.Buffs.BuffDescriptionCellContainer _container;

        // PORTED_RVA: 0x4cfc134
        public double EndTs { get; private set; }

        // PORTED_RVA: 0x4cfc144
        public void Show(global::Assets.Core.Models.Effects.ActiveItemPerkInfo perk, global::Assets.Core.Manager.GameManager manager)
        {
            if (perk.IsPermanent)
            {
                EndTs = double.PositiveInfinity;
                _container.TimerView.gameObject.SetActive(false);
            }
            else
            {
                EndTs = perk.EndTs;
                _container.TimerView.gameObject.SetActive(true);
                Draw(perk.RemainingSeconds);
            }

            if (perk.View != null)
            {
                _container.Title.text = global::I2.Loc.LocalizationManager.GetTermTranslation(perk.View.Caption);
                _container.Description.text = FormatDescription(perk.View.Description, perk.View.DescriptionParameters);
                _container.Icon.sprite = manager.LoadManager.GetSprite(perk.View.Icon);
            }
            else
            {
                var perkView = manager.References.ItemsPerksViews[perk.PerkId];
                global::Assets.Core.Models.PlayerPerks.Views.PerkDescriptionHelper.GetTexts(perkView, perk.Grade, out string caption, out string description, out object[] amounts);
                _container.Title.text = global::I2.Loc.LocalizationManager.GetTermTranslation(caption);
                object[] resolvedAmounts = global::Assets.Core.Models.PlayerPerks.Views.PerkDescriptionHelper.ResolveAmounts(amounts, manager.Player);
                _container.Description.text = FormatDescription(description, resolvedAmounts);
                _container.Icon.sprite = manager.LoadManager.GetSprite(perkView.Icon);
            }

            _container.Arrow.gameObject.SetActive(perk.View != null && perk.View.ShowArrow);
        }

        // PORTED_RVA: 0x4cfc70c
        private static string FormatDescription(string description, object[] descriptionArguments)
        {
            string translated = global::I2.Loc.LocalizationManager.GetTermTranslation(description);
            if (descriptionArguments == null || descriptionArguments.Length < 1)
            {
                return translated;
            }
            return string.Format(translated, descriptionArguments);
        }

        // PORTED_RVA: 0x4cfc7c4
        public void Tick(double now)
        {
            if (EndTs == double.PositiveInfinity)
            {
                return;
            }
            Draw(EndTs - now);
        }

        // PORTED_RVA: 0x4cfc678
        private void Draw(double remainingSeconds)
        {
            if (remainingSeconds <= 0.0)
            {
                remainingSeconds = 0.0;
            }
            _container.TimerView.Draw(global::Utils.TextHelper.ParsTime(remainingSeconds, false));
        }

        // PORTED_RVA: 0x4cfc7e4
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x4cfc7e8
        public BuffDescriptionCellController()
        {
        }
    }
}
