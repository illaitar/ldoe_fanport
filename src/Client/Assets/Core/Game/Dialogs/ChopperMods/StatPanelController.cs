// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.StatPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.DynamicResource;
using Assets.Core.Models.Transport;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class StatPanelController : ControllerBase
    {
        public StatPanelContainer Container;
        private TransportModel _transportModel;
        private TransportStatViewDescription _transportStatViewDescription;

        // PORTED_RVA: 0x5274af8
        public TransportModel TransportModel => _transportModel;

        // PORTED_RVA: 0x5274b00
        public void Init(TransportStatViewDescription viewDescription, TransportModel model)
        {
            _transportStatViewDescription = viewDescription;
            _transportModel = model;
            UpdateBar();
            PlayerPerk perk = _transportModel.Perks[_transportStatViewDescription.PerkId];
            int level = perk.CurrentGradeIndex + 1;
            string levelText = level == perk.Description.Grades.Count
                ? LocalizationManager.GetTermTranslation("ui_short_maximum", true, 0, true, false, null, null, true)
                : string.Format(LocalizationManager.GetTermTranslation("ui_reputation_item_window_level", true, 0, true, false, null, null, true), level);
            Container.Level.text = levelText;
            Container.Label.text = LocalizationManager.GetTermTranslation(_transportStatViewDescription.Title, true, 0, true, false, null, null, true);
        }

        // PORTED_RVA: 0x5274d90
        private void UpdateBar()
        {
            double currentAmount = _transportModel.Resources.Get<IResource>(_transportStatViewDescription.ResourceId).GetAmount();
            if (_transportModel.Resources[_transportStatViewDescription.ResourceId] is LimitedResource limitedResource)
            {
                currentAmount = limitedResource.Maximum;
            }

            var (baseFill, currentFill, moduleFill) = GetFillAmount(currentAmount);
            Container.BaseAmountFill.fillAmount = baseFill;
            Container.CurrentAmountFill.fillAmount = currentFill;
            Container.ModuleAmountFill.fillAmount = moduleFill;
        }

        // PORTED_RVA: 0x527502c
        private (float, float, float) GetFillAmount(double currentAmount)
        {
            float bottomLimit = _transportStatViewDescription.BottomAbsoluteLimit;
            float baseValue = _transportStatViewDescription.BaseValue;
            float delta = _transportStatViewDescription.TopAbsoluteLimit - bottomLimit;
            float moduleFill = (float)((currentAmount - bottomLimit) / delta);
            float currentFill = moduleFill;
            if (_transportModel.Resources.Get<IResource>(_transportStatViewDescription.ResourceId) is DynamicResource dynamicResource)
            {
                float amountExceptModules = (float)dynamicResource.GetAmountExceptExtractor(new TransportModuleModifiersExtractor(_transportModel));
                currentFill = (float)((amountExceptModules - _transportStatViewDescription.BottomAbsoluteLimit) / delta);
            }

            if (_transportStatViewDescription.ReversedDraw)
            {
                moduleFill = 1f - moduleFill;
                currentFill = 1f - currentFill;
            }

            return ((baseValue - bottomLimit) / delta, currentFill, moduleFill);
        }

        // PORTED_RVA: 0x5275238
        public override void Dispose()
        {
        }

        // PORTED_RVA: 0x527523c
        public StatPanelController()
        {
        }
    }
}
