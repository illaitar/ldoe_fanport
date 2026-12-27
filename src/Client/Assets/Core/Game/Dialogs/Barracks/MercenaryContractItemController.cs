// PORTED_CLASS: Assets.Core.Game.Dialogs.Barracks.MercenaryContractItemController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Dialogs.Barracks
{
    public class MercenaryContractItemController : global::Assets.Core.Game.ControllerBase
    {
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.GameObject _rootGo;
        [global::UnityEngine.SerializeField]
        private global::UnityEngine.UI.Image _icon;
        [global::UnityEngine.SerializeField]
        protected global::TMPro.CustomText _amount;
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.UI.State.StateGameObject _stateGroup;
        protected global::Assets.Core.Manager.GameManager _manager;
        protected global::Models.Model.Mercenaries.MercenaryContract.MercenaryContractDescription _syncContractDescription;
        protected global::Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenaryContractDescription _contractDescription;
        private global::Models.Model.Mercenaries.Mercenary.IMercenary _currentMercenary;

        // PORTED_RVA: 0x52be508
        public virtual void Init(global::Assets.Core.Manager.GameManager manager, global::Models.Model.Mercenaries.MercenaryContract.MercenaryContractDescription syncContractDescription, global::Models.Model.Mercenaries.Mercenary.IMercenary currentMercenary)
        {
            if (InitedController)
            {
                return;
            }
            CallInited();
            _manager = manager;
            _syncContractDescription = syncContractDescription;
            _currentMercenary = currentMercenary;
            if (!_manager.References.NewMercenariesDescription.Contracts.TryGetValue(syncContractDescription.Id, out _contractDescription))
            {
                throw new global::System.Exception("There is no contract description. Id " + syncContractDescription.Id);
            }
            _icon.sprite = _manager.LoadManager.GetSprite(_contractDescription.Icon);
            UpdateAmount();
            _stateGroup.State = 1;
            _manager.Player.NewMercenaries.ContractsUpdated += OnContractsUpdated;
        }

        // PORTED_RVA: 0x52be724
        public void SetVisible(bool value)
        {
            _rootGo.SetSafeActive(value);
        }

        // PORTED_RVA: 0x52be730
        protected virtual void UpdateAmount()
        {
            var contract = _manager.Player.NewMercenaries.GetMercenaryContractById(_syncContractDescription.Id);
            string have = contract.IsLeft ? "0" : contract.AsRight.Amount.ToString();
            int need = _currentMercenary.Description.Grades[_currentMercenary.Grade.Value].ContractsAmount;
            _amount.text = string.Format("{0}/{1}", have, need);
        }

        // PORTED_RVA: 0x52bea9c
        private void OnContractsUpdated()
        {
            UpdateAmount();
        }

        // PORTED_RVA: 0x52beaa8
        public override void Dispose()
        {
            if (!InitedController)
            {
                return;
            }
            CallDisposed();
            _manager.Player.NewMercenaries.ContractsUpdated -= OnContractsUpdated;
            OnDispose();
        }

        // PORTED_RVA: 0x52beb74
        protected virtual void OnDispose()
        {
        }

        public MercenaryContractItemController() { }
    }
}
