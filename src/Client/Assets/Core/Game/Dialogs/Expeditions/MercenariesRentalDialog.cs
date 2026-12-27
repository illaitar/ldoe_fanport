// PORTED_CLASS: Assets.Core.Game.Dialogs.Expeditions.MercenariesRentalDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Dialogs.Expeditions
{
    public class MercenariesRentalDialog : global::Assets.Core.Game.Dialogs.ModalDialogController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Dialogs.Expeditions.MercenariesRentalDialogContainer _container;
        private global::UnityEngine.GameObject _itemPrefab;
        private global::System.Action<string> _setCurrentMercenaryAction;
        private global::Assets.Core.Game.Dialogs.Expeditions.Expedition _currentExpedition;
        // PORTED_RVA: 0x51935d8
        protected override void OnInit()
        {
            base.OnInit();
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenaryRentalItemController item in _container.MercenaryRentalItemControllers)
            {
                item.Init(_manager);
            }

            _itemPrefab = _manager.LoadManager.GetLoader(global::Assets.Core.Manager.LoaderType.Other)
                .Get<global::UnityEngine.GameObject>("prefab_MercenaryExpeditionAddItem");
        }

        // PORTED_RVA: 0x519394c
        public void Setup(
            global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription> mercenariesDescriptions,
            global::Assets.Core.Game.Dialogs.Expeditions.Expedition currentExpedition,
            global::Models.Model.Battler.Transport.BattlerTransportSlot.BattlerTransportSlotType battlerTransportSlotType,
            global::System.Action<string> setMercenaryAction)
        {
            _currentExpedition = currentExpedition;
            _setCurrentMercenaryAction = setMercenaryAction;
            SetMercenaryItemControllers(mercenariesDescriptions, battlerTransportSlotType);
        }

        // PORTED_RVA: 0x51939a0
        private void SetMercenaryItemControllers(
            global::System.Collections.Generic.List<global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription> mercenariesDescriptions,
            global::Models.Model.Battler.Transport.BattlerTransportSlot.BattlerTransportSlotType battlerTransportSlotType)
        {
            int minCount = global::System.Math.Min(_container.MercenaryRentalItemControllers.Count, mercenariesDescriptions.Count);
            int i = 0;
            for (; i < minCount; i++)
            {
                _container.MercenaryRentalItemControllers[i].Show(
                    mercenariesDescriptions[i],
                    _currentExpedition,
                    battlerTransportSlotType,
                    SetCurrentMercenary);
            }

            for (int j = minCount; j < _container.MercenaryRentalItemControllers.Count; j++)
            {
                _container.MercenaryRentalItemControllers[j].Hide();
            }

            for (int j = minCount; j < mercenariesDescriptions.Count; j++)
            {
                global::Assets.Core.Game.Dialogs.Expeditions.MercenaryRentalItemController ctrl =
                    global::UnityEngine.Object.Instantiate(_itemPrefab, _container.ItemsRoot).GetComponent<global::Assets.Core.Game.Dialogs.Expeditions.MercenaryRentalItemController>();
                ctrl.Init(_manager);
                ctrl.Show(
                    mercenariesDescriptions[j],
                    _currentExpedition,
                    battlerTransportSlotType,
                    SetCurrentMercenary);
                _container.MercenaryRentalItemControllers.Add(ctrl);
            }
        }

        // PORTED_RVA: 0x5193fa4
        private void SetCurrentMercenary(global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryDescription currentMercenary)
        {
            _setCurrentMercenaryAction?.Invoke(currentMercenary.Id);
            Hide();
        }

        // PORTED_RVA: 0x5193fe0
        protected override void OnHide()
        {
            base.OnHide();
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenaryRentalItemController item in _container.MercenaryRentalItemControllers)
            {
                item.Hide();
            }
        }

        // PORTED_RVA: 0x5194120
        protected override void OnNativeReturn()
        {
            if (!IsShow)
            {
                return;
            }

            CallBackgroundButtonClick();
        }

        // PORTED_RVA: 0x5194128
        protected override void OnDispose()
        {
            base.OnDispose();
            foreach (global::Assets.Core.Game.Dialogs.Expeditions.MercenaryRentalItemController item in _container.MercenaryRentalItemControllers)
            {
                item.Dispose();
            }
        }

        // PORTED_RVA: 0x5194270
        protected override global::Framework.Legacy.Core.Awaiter.IAwaiter<global::System.ValueTuple<bool, object>> GetResult()
        {
            return global::Framework.Legacy.Core.Awaiter.CompletedAwaiter.Default<global::System.ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x5194304
        public MercenariesRentalDialog() { }
    }
}
