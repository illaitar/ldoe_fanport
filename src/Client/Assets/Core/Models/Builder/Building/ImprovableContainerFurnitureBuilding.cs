// PORTED_CLASS: Assets.Core.Models.Builder.Building.ImprovableContainerFurnitureBuilding
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Price;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class ImprovableContainerFurnitureBuilding : ContainerFurnitureBuildingBase<IContainerFurnitureBuildingDescription>
    {
        private readonly ImprovableContainerFurnitureBuildingDescription _improvableDescription;
        private readonly IntPrivate _level;

        // PORTED_RVA: 0x5eedc34
        public event Action OnLevelUp;

        // PORTED_RVA: 0x5eedd6c
        public IPrice LevelUpPrice => _improvableDescription.Levels[NextLevel].UpgradePrice;

        // PORTED_RVA: 0x5eede04
        public string LevelUpShopPack => IsMaxLevel ? string.Empty : _improvableDescription.Levels[NextLevel].UpgradeShopPackId;

        // PORTED_RVA: 0x5eeded0
        public string LevelUpParamsId => IsMaxLevel ? string.Empty : _improvableDescription.Levels[NextLevel].UpgradeParamsId;

        // PORTED_RVA: 0x5eedde0
        private int NextLevel => _level.GetValue() + 1;

        // PORTED_RVA: 0x5eede9c
        public bool IsMaxLevel => _level.GetValue() >= _improvableDescription.MaxLevel;

        // PORTED_RVA: 0x5eee2c0
        public int Level
        {
            get => _level.GetValue();
            set
            {
                _level.SetValue(value);
                SetCurrentAdditionalCells();
            }
        }

        // PORTED_RVA: 0x5eee584
        public int CellsOnNextlevel => _improvableDescription.Levels[NextLevel].AdditionalItems;

        // PORTED_RVA: 0x5eedf68
        public ImprovableContainerFurnitureBuilding(string id, EntityContext context, ImprovableContainerFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, tsNow, initNode)
        {
            _improvableDescription = description;
            _level = new IntPrivate(initNode.GetInt("level", 0));
            SetCurrentAdditionalCells();
        }

        // PORTED_RVA: 0x5eee114
        public bool CheckLevelUp(IEntity entity, IBuilderModel builderModel, IArguments args, bool checkPrice = true)
        {
            Users.Player player = entity.Context.Player;
            if (IsMaxLevel)
            {
                return false;
            }

            return !checkPrice || _improvableDescription.Levels[NextLevel].UpgradePrice.Check(player, args);
        }

        // PORTED_RVA: 0x5eee300
        public void LevelUp(IEntity entity, IArguments args, bool isFree = false)
        {
            Users.Player player = entity.Context.Player;
            if (!isFree)
            {
                _improvableDescription.Levels[NextLevel].UpgradePrice.Pay(player, args);
            }

            _level.SetValue(_level.GetValue() + 1);
            SetCurrentAdditionalCells();
            Context.AnalyticsManager.CustomTrack(true, true, "furniture_upgrade", "upgrade_chest", _improvableDescription.Id, _level.GetValue() + 1, "improve");
            OnLevelUp?.Invoke();
            CallChanged();
        }

        // PORTED_RVA: 0x5eee07c
        private void SetCurrentAdditionalCells()
        {
            SetAdditionalCells(_improvableDescription.Levels[_level.GetValue()].AdditionalItems);
        }

        // PORTED_RVA: 0x5eee5f8
        protected override void SerializeProperty(ISerializeWriter writer)
        {
            base.SerializeProperty(writer);
            writer.NextValue();
            writer.WriteKeyValue("level", _level.GetValue());
        }
    }
}
