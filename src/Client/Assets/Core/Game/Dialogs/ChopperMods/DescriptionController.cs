// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.DescriptionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Manager;
using Assets.Core.Models.PaintPatterns.View;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class DescriptionController : ControllerBase
    {
        public DescriptionContainer Container;
        private GameManager _manager;
        private TransportPaintsDialogDescription _viewDescription;

        // PORTED_RVA: 0x526fa78
        public void Init(PaintPatternView patternView, GameManager manager, TransportPaintsDialogDescription viewDescription)
        {
            _manager = manager;
            _viewDescription = viewDescription;
            Container.Root.SetSafeActive(true);
            Container.Title.text = LocalizationManager.GetTermTranslation(patternView.Name, true, 0, true, false, null, null, true);
            Container.Description.text = LocalizationManager.GetTermTranslation(patternView.PaintDescription, true, 0, true, false, null, null, true);
            Container.Rarity.text = LocalizationManager.GetTermTranslation(_viewDescription.GetRareTerm(patternView.RareNumber), true, 0, true, false, null, null, true);
            Container.RarityColor.State = patternView.RareNumber;
        }

        // PORTED_RVA: 0x526fc30
        public override void Dispose()
        {
            Container.Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x526fc50
        public DescriptionController()
        {
        }
    }
}
