// PORTED_CLASS: Assets.Core.Game.Dialogs.BattlerGarage.TransportList.InfinityScroll.BattlerTransportScrollItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Mercenaries.Descriptions;
using Assets.Core.Game.UI.InfinityScrollView.Script;
using Assets.Core.Manager;
using Extensions;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.Battler.Transport.Data;
using OneP.InfinityScrollView;
using UnityEngine.EventSystems;

namespace Assets.Core.Game.Dialogs.BattlerGarage.TransportList.InfinityScroll
{
    public class BattlerTransportScrollItemController : InfinityBaseItem, ISelectHandler, IEventSystemHandler, IDeselectHandler
    {
        public BattlerTransportItemPanelContainer Container;
        private List<NewMercenaryTransportDescription> _collection;
        private BattlerTransportViewModel _viewModel;
        private NewMercenaryTransportDescription _currentDescription;
        private const int SelectState = 0;
        private const int DefaultState = 1;
        private const int LockState = 2;

        // PORTED_RVA: 0x52aec1c
        public override void Init(IInfinityScrollView infinity, GameManager manager, ICollection collection)
        {
            if (InitedController)
            {
                return;
            }

            CallInited();
            Manager = manager;
            InfinityScrollView = infinity;
            _collection = (List<NewMercenaryTransportDescription>)collection;
            _viewModel = (BattlerTransportViewModel)((InfinityBattlerTransportsScrollView)infinity).ViewModel;
            Container.Button.onClick.AddListener(OnSelect);
            Manager.Player.NewMercenaries.TransportUpdated += OnTransportUpdated;
        }

        // PORTED_RVA: 0x52aeeec
        private void OnTransportUpdated()
        {
            UpdateUpgradeIcon();
        }

        // PORTED_RVA: 0x52aeef0
        private void UpdateUpgradeIcon()
        {
            if (_currentDescription == null)
            {
                return;
            }

            IEither<IValue, IBattlerTransport> transport = Manager.Player.NewMercenaries.Transports.Get(_currentDescription.Id);
            bool active = transport.IsRight && transport.AsRight.CheckForGrade(Manager.Player.Context.SyncModels.UserEntities.UserEntity).Item1;
            Container.CanUpgradeIcon.SetSafeActive(active);
        }

        // PORTED_RVA: 0x52af1f0
        public override void Reload(int index)
        {
            base.Reload(index);
            _currentDescription = _collection[index];
            UpdateMercenaryView();
        }

        // PORTED_RVA: 0x52af270
        private void DisposePrevItems()
        {
        }

        // PORTED_RVA: 0x52af274
        private void RedrawView(NewMercenaryTransportDescription mercenaryDescription)
        {
            _currentDescription = mercenaryDescription;
            UpdateMercenaryView();
        }

        // PORTED_RVA: 0x52af348
        private void OnSelect()
        {
            Manager.SoundManager.PlaySound("sounds_interface_main_click");
            _viewModel.TransportSelection.Item = _currentDescription;
        }

        // PORTED_RVA: 0x52af3d4
        public void OnSelect(BaseEventData eventData)
        {
            Container.StateGroup.State = IsAvailable() ? SelectState : LockState;
        }

        // PORTED_RVA: 0x52af4f0
        public void OnDeselect(BaseEventData eventData)
        {
            UpdateState();
        }

        // PORTED_RVA: 0x52af290
        private void UpdateMercenaryView()
        {
            Container.NameLabel.Term = _currentDescription.Name;
            Container.Icon.sprite = Manager.LoadManager.GetSprite(_currentDescription.Icon);
            Container.RarityState.State = _currentDescription.Rarity;
            UpdateUpgradeIcon();
            UpdateState();
        }

        // PORTED_RVA: 0x52af410
        private bool IsAvailable()
        {
            return Manager.Player.NewMercenaries.Transports.Get(_currentDescription.Id).IsRight;
        }

        // PORTED_RVA: 0x52af4f4
        private void UpdateState()
        {
            Container.StateGroup.State = IsAvailable() ? DefaultState : LockState;
        }

        // PORTED_RVA: 0x52af530
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            CallDisposed();
            base.Dispose();
            Container.Button.onClick.RemoveListener(OnSelect);
            Manager.Player.NewMercenaries.TransportUpdated -= OnTransportUpdated;
        }
    }
}
