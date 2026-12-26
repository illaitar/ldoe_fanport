// PORTED_CLASS: Assets.Core.Models.Unlock.GatheringLockModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.Property;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.ToolFinder;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Unlock
{
    public class GatheringLockModel : ILockModel, IModel, ISerializableObject, IGatheredObject, ILocationObject, IUIdentified
    {
        private readonly IntPrivate _health;
        private readonly EntityContext _context;

        // PORTED_RVA: 0x5b7ce8c
        // PORTED_RVA: 0x5b7cf28
        public event LocationObjectHandler OnPreEnter;

        // PORTED_RVA: 0x5b7cfc4
        // PORTED_RVA: 0x5b7d060
        public event LocationObjectHandler OnEnter;

        // PORTED_RVA: 0x5b7d0fc
        // PORTED_RVA: 0x5b7d198
        public event LocationObjectHandler OnStay;

        // PORTED_RVA: 0x5b7d234
        // PORTED_RVA: 0x5b7d2d0
        public event LocationObjectHandler OnExit;

        // PORTED_RVA: 0x5b7d36c
        // PORTED_RVA: 0x5b7d408
        public event LocationObjectHandler OnUse;

        // PORTED_RVA: 0x5b7d4a4
        // PORTED_RVA: 0x5b7d540
        public event LocationObjectHandler OnAttack;

        // PORTED_RVA: 0x5b7d5dc
        // PORTED_RVA: 0x5b7d678
        public event Action DataChanged;

        // PORTED_RVA: 0x5b7d714
        // PORTED_RVA: 0x5b7d7c4
        public event Action<bool> OnChanged;

        // PORTED_RVA: 0x5b7d874
        // PORTED_RVA: 0x5b7d88c
        public int Amount
        {
            get => _health.GetValue();
            set
            {
                if (value <= 0 && _health.GetValue() > 0)
                {
                    Unlock(_context.Location, _context.Arguments);
                    return;
                }
                _health.SetValue(value);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x5b7dad0
        public bool IsUnlocked => _health.GetValue() == 0;

        // PORTED_RVA: 0x5b7daf8
        public LockDescriptionBase Description => GatheringLockDescription;

        // PORTED_RVA: 0x5b7db00
        private GatheringLockDescription GatheringLockDescription { get; }

        // PORTED_RVA: 0x5b7db08
        public float GatheringModifier => GatheringLockDescription.GatheringModifier;

        // PORTED_RVA: 0x5b7db20
        public Vector3 Position => GetProperty<PrimitiveProperty<Vector3>>("position").Value;

        // PORTED_RVA: 0x5b7db9c
        public IReward CharacterGatheringReward => GatheringLockDescription.CharacterGatheringReward;

        // PORTED_RVA: 0x5b7dbb4
        public IReward GatheringReward => GatheringLockDescription.GatheringReward;

        // PORTED_RVA: 0x5b7dbcc
        public IToolFinder ToolFinder => GatheringLockDescription.ToolFinder;

        // PORTED_RVA: 0x5b7dbe4
        public IRequirement InventoryRequirement => GatheringLockDescription.InventoryRequirement;

        // PORTED_RVA: 0x5b7dbfc
        public string UId => string.Empty;

        // PORTED_RVA: 0x5b7dc14
        public string LocationObjectId => string.Empty;

        // PORTED_RVA: 0x5b7dc2c
        public bool CanBePickUp => false;

        // PORTED_RVA: 0x5b7dc34
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5b7dc3c
        public GatheringLockModel(EntityContext context, GatheringLockDescription description, IDictionary<string, object> initNode)
        {
            _context = context;
            GatheringLockDescription = description;
            _health = new IntPrivate(initNode.GetInt("health", GatheringLockDescription.Health));
        }

        // PORTED_RVA: 0x5b7dd20
        public void Lock()
        {
            Amount = GatheringLockDescription.Health;
        }

        // PORTED_RVA: 0x5b7d924
        public void Unlock(IEntity location, IArguments arg)
        {
            if (GatheringLockDescription.UnlockRequirement.Check(location, arg))
            {
                _health.SetValue(0);
                GatheringLockDescription.UnlockLocationReward.Award(location, arg);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x5b7dd38
        public bool CheckSelfRequirement(CharacterModel character, IReasoner reasoner)
        {
            return true;
        }

        // PORTED_RVA: 0x5b7dd40
        public bool CanUse(BattleContext context, ILocationObject owner)
        {
            return _health.GetValue() > 0;
        }

        // PORTED_RVA: 0x5b7dd68
        public bool CallPreEnter(ILocationObject owner)
        {
            return false;
        }

        // PORTED_RVA: 0x5b7dd70
        public bool CallEnter(ILocationObject owner)
        {
            return false;
        }

        // PORTED_RVA: 0x5b7dd78
        public bool CallExit(ILocationObject owner)
        {
            return false;
        }

        // PORTED_RVA: 0x5b7dd80
        public bool CallOnStay(ILocationObject owner)
        {
            return false;
        }

        // PORTED_RVA: 0x5b7dd88
        public bool CallUse(ILocationObject owner)
        {
            return false;
        }

        // PORTED_RVA: 0x5b7dd90
        public bool CallAttack(ILocationObject owner)
        {
            return false;
        }

        // PORTED_RVA: 0x5b7dd98
        public void CallDataChanged()
        {
            DataChanged?.Invoke();
        }

        // PORTED_RVA: 0x66cf838
        public T GetProperty<T>(string key)
        {
            return default;
        }

        // PORTED_RVA: 0x66cf8c8
        public bool TryGetProperty<T>(string key, out T property)
        {
            property = default;
            return false;
        }

        // PORTED_RVA: 0x66cf880
        public T SetProperty<T>(string key, T property) where T : IModel
        {
            return default;
        }

        // PORTED_RVA: 0x5b7ddb4
        public void SetUId(string uid)
        {
        }

        // PORTED_RVA: 0x5b7da9c
        private void CallChanged()
        {
            OnChanged?.Invoke(IsUnlocked);
        }

        // PORTED_RVA: 0x5b7ddb8
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("health", _health);
            writer.WriteDictionaryEnd();
        }
    }
}
