// PORTED_CLASS: LdoeClient.Models.Furniture.FurnitureNotificationModel
using System.Collections.Generic;
using LdoeClient.Models.Battle;
using LdoeClient.Models.Battle.Entities;
using Models.Model.FurnitureDescription;

namespace LdoeClient.Models.Furniture
{
    public class FurnitureNotificationModel : IFurnitureNotificationModel
    {
        private readonly BattleModel _battleModel;
        private readonly IBattleSessionModel _battleSessionModel;
        private readonly IEntitiesModel _entitiesModel;
        private readonly IFurnitureCollectionModel _userFurniture;
        private readonly IDictionary<IFurnitureDescription, int> _commonFurnitures = new Dictionary<IFurnitureDescription, int>();
        private IFurnitureCollectionModel _battleFurniture;

        // PORTED_RVA: 0x89a44c0
        // PORTED_RVA: 0x89a455c
        public event FurnitureAddedHandler FurnitureAdded;

        // PORTED_RVA: 0x89a45f8
        public FurnitureNotificationModel(
            BattleModel battleModel,
            IBattleSessionModel battleSessionModel,
            IEntitiesModel entitiesModel,
            IFurnitureCollectionModel userFurniture)
        {
            _battleModel = battleModel;
            _battleSessionModel = battleSessionModel;
            _entitiesModel = entitiesModel;
            _userFurniture = userFurniture;
            foreach (var furniture in _userFurniture.Furnitures)
            {
                if (_userFurniture.TryGetAmount(furniture, out int amount))
                {
                    _commonFurnitures[furniture] = amount;
                }
            }
        }

        // PORTED_RVA: 0x89a4ad4
        private void OnBattleStarted()
        {
            _battleFurniture = _entitiesModel.PlayerContainer.Server<IPlayerEntityModel>().FurnitureCollection;
            _battleFurniture.FurnitureAdded += OnBattleFurnitureAdded;
        }

        // PORTED_RVA: 0x89a4e5c
        private void OnBattleClosed()
        {
            RemoveBattleFurniture();
        }

        // PORTED_RVA: 0x89a4f70
        private void OnUserFurnitureAdded(IFurnitureDescription description, int addedAmount)
        {
            int current = _userFurniture.GetAmount(description);
            if (!_commonFurnitures.TryGetValue(description, out int prev) || prev < current)
            {
                AddFurniture(description, addedAmount, current);
            }
        }

        // PORTED_RVA: 0x89a51e0
        private void OnBattleFurnitureAdded(IFurnitureDescription description, int addedAmount)
        {
            int current = _battleFurniture.GetAmount(description);
            AddFurniture(description, addedAmount, current);
        }

        // PORTED_RVA: 0x89a50e0
        private void AddFurniture(IFurnitureDescription description, int addedAmount, int current)
        {
            if (!CheckLimitReached(description))
            {
                _commonFurnitures[description] = current;
                FurnitureAdded?.Invoke(description, addedAmount);
            }
        }

        // PORTED_RVA: 0x89a52ac
        private bool CheckLimitReached(IFurnitureDescription description)
        {
            return _commonFurnitures.TryGetValue(description, out int amount) && amount >= description.Limit;
        }

        // PORTED_RVA: 0x89a4e60
        private void RemoveBattleFurniture()
        {
            if (_battleFurniture != null)
            {
                _battleFurniture.FurnitureAdded -= OnBattleFurnitureAdded;
                _battleFurniture = null;
            }
        }

        // PORTED_RVA: 0x89a53f8
        public void AddListeners()
        {
            _battleModel.BattleStarted += OnBattleStarted;
            _battleSessionModel.CurrentBattleSessionClosed += OnBattleClosed;
            _userFurniture.FurnitureAdded += OnUserFurnitureAdded;
        }

        // PORTED_RVA: 0x89a55ec
        public void RemoveListeners()
        {
            _battleModel.BattleStarted -= OnBattleStarted;
            _battleSessionModel.CurrentBattleSessionClosed -= OnBattleClosed;
            _userFurniture.FurnitureAdded -= OnUserFurnitureAdded;
            RemoveBattleFurniture();
        }
    }
}
