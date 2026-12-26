// PORTED_CLASS: Assets.Core.Models.Builder.Building.PlantFurnitureBuilding
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Property;
using Assets.Core.Models.ToolFinder;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Models.Builder.Building
{
    public class PlantFurnitureBuilding : FurnitureBuilding<PlantBuildingDescription>, IGatheredObject, ILocationObject, IUIdentified
    {
        private readonly IntProperty _amountProperty;
        private readonly IntPrivate _amount;
        private readonly DoublePrivate _plantingTime;
        private readonly ITsNow _tsNow;
        private readonly PlantBuildingDescription _plantDescription;
        private PlantLevelDescription _currentPlantLevel;

        // PORTED_RVA: 0x5ef2ba4
        public event Action<int, int> OnAmountChanged;

        // PORTED_RVA: 0x5ef2d04
        public float GatheringModifier { get; }

        // PORTED_RVA: 0x5ef2d0c
        public Vector3 Position => Get<ActualProperty<Vector3>>("position").Value;

        // PORTED_RVA: 0x5ef2d88
        public IReward GatheringReward => _plantDescription.GatheringReward;

        // PORTED_RVA: 0x5ef2da0
        public IReward CharacterGatheringReward => _plantDescription.CharacterGatheringReward;

        // PORTED_RVA: 0x5ef2db8
        public IToolFinder ToolFinder => _plantDescription.ToolFinder;

        // PORTED_RVA: 0x5ef2dd0
        public IRequirement InventoryRequirement => _plantDescription.InventoryRequirement;

        // PORTED_RVA: 0x5ef2de8
        public bool CanBePickUp => CurrentPlantLevel.PickUpRequirement.Check(Context.Player, Context.Arguments);

        // PORTED_RVA: 0x5ef2ed4
        public PlantLevelDescription CurrentPlantLevel
        {
            get
            {
                if (_currentPlantLevel == null)
                {
                    UpdateCurrentPlantLevel();
                }

                return _currentPlantLevel;
            }
        }

        // PORTED_RVA: 0x5ef2f28
        public int Amount
        {
            get => _amount.GetValue();
            set
            {
                int oldAmount = _amount.GetValue();
                _amount.SetValue(value);
                _amountProperty.Value = value;
                if (value <= 0)
                {
                    Arguments.Arguments args = new Arguments.Arguments();
                    args.AddEntity("location", Context.Location);
                    args.AddEntity("player", Context.Player);
                    _plantDescription.BuildingGatheredReward.Award(this, args);
                }

                CallAmountChanged(oldAmount, value);
            }
        }

        // PORTED_RVA: 0x5ef3130
        public double ElapsedTime => _tsNow.Now - _plantingTime.GetValue();

        // PORTED_RVA: 0x5ef31f4
        public PlantFurnitureBuilding(string id, EntityContext context, PlantBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
            _plantDescription = description;
            _tsNow = tsNow;
            _plantingTime = new DoublePrivate(initNode.GetDouble("planting_time", _tsNow.Now));
            _amount = new IntPrivate(initNode.GetInt("amount", (int)description.Health.Generate(this)));
            _amountProperty = new IntProperty(_amount.GetValue());
            _properties["amount"] = _amountProperty;
            GatheringModifier = description.GatheringModifier;
        }

        // PORTED_RVA: 0x5ef356c
        public override void CreationInit()
        {
            UpdateCurrentPlantLevel();
        }

        // PORTED_RVA: 0x5ef2ef8
        private void UpdateCurrentPlantLevel()
        {
            _currentPlantLevel = _plantDescription.GetCurrentPlantLevel(this);
        }

        // PORTED_RVA: 0x5ef3570
        public bool CheckSelfRequirement(CharacterModel character, IReasoner reasoner)
        {
            bool result = CurrentPlantLevel.GatheringRequirement.Check(this);
            if (!result && reasoner != null)
            {
                Arguments.Arguments args = new Arguments.Arguments();
                args.AddString("message", LocalizationManager.GetTermTranslation("tree_not_ready_notification"));
                args.AddString("type", "bad");
                reasoner.AddReason(10000, "simple_notify", args);
            }

            return result;
        }

        // PORTED_RVA: 0x5ef37dc
        public bool CanUse(BattleContext context, ILocationObject owner)
        {
            return _amount.GetValue() > 0;
        }

        // PORTED_RVA: 0x5ef310c
        private void CallAmountChanged(int oldAmount, int newAmount)
        {
            OnAmountChanged?.Invoke(oldAmount, newAmount);
            MarkChanged();
        }

        // PORTED_RVA: 0x5ef3804
        private void MarkChanged()
        {
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5ef38cc
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeRotation(writer);
            writer.NextValue();
            SerializeCoords(writer);
            writer.NextValue();
            writer.WriteKeyValue("planting_time", _plantingTime);
            writer.NextValue();
            writer.WriteKeyValue("amount", _amount.GetValue());
            writer.WriteDictionaryEnd();
        }
    }
}
