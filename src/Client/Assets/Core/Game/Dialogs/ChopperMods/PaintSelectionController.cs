// PORTED_CLASS: Assets.Core.Game.Dialogs.ChopperMods.PaintSelectionController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.PaintPatterns;
using Assets.Core.Models.PaintPatterns.View;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Transport.View;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Dialogs.ChopperMods
{
    public class PaintSelectionController : ControllerBase
    {
        public PaintSelectionContainer Container;
        public Selection<string> CurrentSelectedPaint;
        private List<string> _paintPatternIds;
        private TransportModel _transportModel;
        private TransportView _transportView;
        private GameManager _manager;

        // PORTED_RVA: 0x527184c
        public void Init(GameManager manager, TransportModel model, TransportView transportView)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            _manager = manager;
            _transportModel = model;
            _transportView = transportView;
            _paintPatternIds = GetPaintPatternsKeys()
                .OrderBy(paintId => !IsAvailable(paintId, _transportModel, _manager.Player))
                .ThenBy(paintId => GetRareNumber(paintId, _transportView))
                .ToList();
            InitScroll(_manager, _paintPatternIds);
            CurrentSelectedPaint = new Selection<string>();
            if (_transportModel.TransportDescription.PaintPatterns.Count == 1)
            {
                Container.NoPatternsNotifyGo.SetActive(true);
            }
            else
            {
                Container.NoPatternsNotifyGo.SetActive(false);
                for (int i = 0; i < Container.InfinityScroll.ItemsList.Count; i++)
                {
                    Container.InfinityScroll.ItemsList[i].Init(_transportModel, _paintPatternIds[i], CurrentSelectedPaint, _transportView);
                }
            }

            Container.InfinityScroll.AttachCurrentScroll();
            Container.InfinityScroll.UpdateByScrollPosition();
            Container.Root.SetSafeActive(true);
            CurrentSelectedPaint.Item = _transportModel.PaintPattern;
            int index = _paintPatternIds.IndexOf(_transportModel.PaintPattern);
            Container.InfinityScroll.ScrollRect.verticalNormalizedPosition = index == 0 ? 1f : 1f - (index + 1) / (float)_paintPatternIds.Count;
        }

        // PORTED_RVA: 0x5271f78
        private int GetRareNumber(string paintId, TransportView transportView)
        {
            return transportView.PaintPatternViews[paintId].RareNumber;
        }

        // PORTED_RVA: 0x5271fe0
        private bool IsAvailable(string paintId, TransportModel transportModel, Player player)
        {
            PaintPatternDescription description = transportModel.TransportDescription.PaintPatterns[paintId];
            if (!string.IsNullOrEmpty(description.RequirementFlag) && !player.BoolFlags[description.RequirementFlag].IsActive)
            {
                return false;
            }

            return description.UnlockRequirement.Check(player);
        }

        // PORTED_RVA: 0x5271cd8
        private IEnumerable<string> GetPaintPatternsKeys()
        {
            foreach (KeyValuePair<string, PaintPatternView> pair in _transportView.PaintPatternViews)
            {
                if (pair.Value.ShowRequirement.Check(_manager.Player, _manager.EntityContext.Arguments))
                {
                    yield return pair.Key;
                }
            }
        }

        // PORTED_RVA: 0x5272164
        public IEnumerator UpdateByScrollPosition()
        {
            yield return null;
            Container.InfinityScroll.UpdateByScrollPosition();
        }

        // PORTED_RVA: 0x5271d58
        private void InitScroll(GameManager manager, ICollection collection)
        {
            Container.InfinityScroll.SetCollection(manager, collection);
            Container.InfinityScroll.SetScroll(Container.ContentScrollRect);
            Container.InfinityScroll.Content = Container.SectionsContent;
            Container.InfinityScroll.Setup(collection.Count);
        }

        // PORTED_RVA: 0x52721f8
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            Container.InfinityScroll.DetachCurrentScroll();
            Container.Root.SetSafeActive(false);
            foreach (PaintSelectionItemController item in Container.InfinityScroll.ItemsList)
            {
                item.Dispose();
            }
        }

        // PORTED_RVA: 0x52723a0
        public PaintSelectionController()
        {
        }
    }
}
