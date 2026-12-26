// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.PaintingBottomPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users;
using Extensions;
using Utils;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class PaintingBottomPanelController : ControllerBase
    {
        public PaintingBottomPanelContainer Container;

        // PORTED_RVA: 0x5273718
        public void Init(TransportModel model, Player player, string paintId, string inventoriesGetterId)
        {
            var paintPatterns = model.TransportDescription.PaintPatterns;
            PaintPatternDescription description = paintPatterns[paintId];
            bool isRepainted = player.BoolFlags[description.RepaintFlag].IsActive;
            bool canPay = description.Price.Check(player);
            Container.PricesPanelController.Container.Root.SetSafeActive(!isRepainted);
            if (paintPatterns.Count <= 1)
            {
                Container.Root.SetSafeActive(false);
                CallInited();
                return;
            }

            bool isNotCurrent = paintId != model.PaintPattern;
            Container.Root.SetSafeActive(isNotCurrent);
            if (isNotCurrent)
            {
                Container.ChooseButtonGo.SetSafeActive(isRepainted);
                Container.PaintButtonGo.SetSafeActive(!isRepainted);
                Container.PaintButton.interactable = canPay;
                PaintPatternView patternView = player.References.TransportViews[model.TransportDescription.Id].PaintPatternViews[paintId];
                Container.PricesPanelController.Init(patternView, player, inventoriesGetterId);
                int state = 0;
                if (isRepainted)
                {
                    string key = description.PlayerPrefsFreeKey;
                    if (!string.IsNullOrEmpty(key))
                    {
                        state = LdoePlayerPrefs.HasKey(key) ? 1 : 0;
                    }
                }

                Container.ChooseButtonStateGroup.State = state;
            }

            CallInited();
        }

        // PORTED_RVA: 0x5273c18
        public override void Dispose()
        {
            Container.Root.SetSafeActive(false);
            if (!InitedController)
            {
                return;
            }

            Container.PricesPanelController.Dispose();
            CallDisposed();
        }

        // PORTED_RVA: 0x5273c78
        public PaintingBottomPanelController()
        {
        }
    }
}
