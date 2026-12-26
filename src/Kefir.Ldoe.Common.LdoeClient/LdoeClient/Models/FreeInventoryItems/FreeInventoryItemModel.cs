// PORTED_CLASS: LdoeClient.Models.FreeInventoryItems.FreeInventoryItemModel
using Framework.Legacy.Ecs.Resource;
using Framework.Legacy.Resource.Expiring;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using LdoeClient.Models.Fields.Base;
using Models.Model.FreeInventoryItemDescription;

namespace LdoeClient.Models.FreeInventoryItems
{
    public class FreeInventoryItemModel : IFreeInventoryItemModel, IListener
    {
        private readonly IFreeInventoryItemDescription _description;
        private readonly IEntitiesModel _entitiesModel;
        private readonly IBattleModel _battleModel;
        private readonly IBattleSessionModel _battleSessionModel;
        private readonly ITickModel _tickModel;
        private readonly ExpiringResource _userResource;
        private ExpiringResource _resource;
        private long _lastAmount;

        // PORTED_RVA: 0x89a7bf8
        // PORTED_RVA: 0x89a7c94
        public event FreeInventoryItemAmountHandler AmountChanged;

        // PORTED_RVA: 0x89a8e54
        public long Amount => _description.ExpiringResourceDescription.Maximum - _lastAmount;

        // PORTED_RVA: 0x89a8f78
        public double Ts => _resource.Ts * 0.001;

        // PORTED_RVA: 0x89a8fa8
        public IFreeInventoryItemDescription Description => _description;

        // PORTED_RVA: 0x89a7d30
        public FreeInventoryItemModel(
            IFreeInventoryItemDescription description,
            IUserModel userModel,
            IEntitiesModel entitiesModel,
            IBattleModel battleModel,
            IBattleSessionModel battleSessionModel,
            ITickModel tickModel)
        {
            _description = description;
            _entitiesModel = entitiesModel;
            _battleModel = battleModel;
            _battleSessionModel = battleSessionModel;
            _tickModel = tickModel;
            _userResource = userModel.Resources.Get<ExpiringResource>(_description.ExpiringResourceDescription.Id);
            _resource = GetResource();
            _lastAmount = _resource.Amount;
        }

        // PORTED_RVA: 0x89a802c
        private ExpiringResource GetResource()
        {
            if (!_battleModel.InBattle)
            {
                return _userResource;
            }
            return _entitiesModel.PlayerContainer.Server<IPlayerEntityModel>().Resources.Get<ExpiringResource>(_description.ExpiringResourceDescription.Id);
        }

        // PORTED_RVA: 0x89a83e0
        private void OnResourceAmountChanged(IResource resource, long oldAmount, long newAmount)
        {
            SetAmount(newAmount);
        }

        // PORTED_RVA: 0x89a83e8
        private void SetAmount(long amount)
        {
            if (_lastAmount != amount)
            {
                long oldVal = _description.ExpiringResourceDescription.Maximum - _lastAmount;
                long newVal = _description.ExpiringResourceDescription.Maximum - amount;
                _lastAmount = amount;
                AmountChanged?.Invoke(_description, oldVal, newVal);
            }
        }

        // PORTED_RVA: 0x89a862c
        private void OnBattleStared()
        {
            _resource.AmountChanged -= OnResourceAmountChanged;
            _resource = GetResource();
            _resource.AmountChanged += OnResourceAmountChanged;
        }

        // PORTED_RVA: 0x89a873c
        private void OnBattleSessionClose()
        {
            _resource.AmountChanged -= OnResourceAmountChanged;
            _resource = _userResource;
            _resource.AmountChanged += OnResourceAmountChanged;
        }

        // PORTED_RVA: 0x89a8844
        private void OnTick()
        {
            if (_resource.Amount != _lastAmount)
            {
                SetAmount(_resource.Amount);
            }
        }

        // PORTED_RVA: 0x89a88a4
        public void AddListener()
        {
            _resource = GetResource();
            _lastAmount = _resource.Amount;
            _resource.AmountChanged += OnResourceAmountChanged;
            _battleModel.BattleStarted += OnBattleStared;
            _battleSessionModel.CurrentBattleSessionClosed += OnBattleSessionClose;
            _tickModel.Tick += OnTick;
        }

        // PORTED_RVA: 0x89a8b98
        public void RemoveListener()
        {
            _resource.AmountChanged -= OnResourceAmountChanged;
            _battleModel.BattleStarted -= OnBattleStared;
            _battleSessionModel.CurrentBattleSessionClosed -= OnBattleSessionClose;
            _tickModel.Tick -= OnTick;
        }
    }
}
