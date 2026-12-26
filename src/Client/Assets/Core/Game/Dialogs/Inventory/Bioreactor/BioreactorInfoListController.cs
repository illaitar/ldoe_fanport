// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Bioreactor.BioreactorInfoListController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Extensions;
using Assets.Core.Game.Dialogs.Inventory.Bioreactor.View;
using Assets.Core.Manager;
using Extensions;
using I2.Loc;

namespace Assets.Core.Game.Dialogs.Inventory.Bioreactor
{
    public sealed class BioreactorInfoListController
    {
        private readonly BioreactorViewDescription _bioreactorView;
        private BioreactorDialogContainer _dialogContainer;

        // PORTED_RVA: 0x5158d54
        public BioreactorInfoListController(BioreactorViewDescription view)
        {
            _bioreactorView = view;
        }

        // PORTED_RVA: 0x5159314
        public void Init(BioreactorDialogContainer dialogContainer, LoadManager loadManager)
        {
            _dialogContainer = dialogContainer;
            for (int i = 0; i < _dialogContainer.HelpInfoItems.Count; i++)
            {
                BioreactorInfoItemContainer item = _dialogContainer.HelpInfoItems[i];
                if (i < _bioreactorView.InfoItemsView.Count)
                {
                    item.SetItem(_bioreactorView.InfoItemsView[i], loadManager);
                }
                else
                {
                    item.gameObject.SetSafeActive(false);
                }
            }
            _dialogContainer.InfoPanelDescription.text = LocalizationManager.GetTermTranslation(_bioreactorView.InfoPanelDescriptionTerm);
            _dialogContainer.InfoListPanelRoot.SetSafeActive(false);
        }

        // PORTED_RVA: 0x515bfd0
        public void Show()
        {
            _dialogContainer.InfoListPanelRoot.SetSafeActive(true);
        }

        // PORTED_RVA: 0x515bdf4
        public void Hide()
        {
            _dialogContainer.InfoListPanelRoot.SetSafeActive(false);
        }
    }
}
