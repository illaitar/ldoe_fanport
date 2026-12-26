// PORTED_CLASS: Assets.Core.Models.Unlock.SimpleLockModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Unlock
{
    public class SimpleLockModel : ILockModel, IModel, ISerializableObject
    {
        private readonly SimpleLockDescription _description;
        private readonly EntityContext _context;

        // PORTED_RVA: 0x5b7e24c
        // PORTED_RVA: 0x5b7e2fc
        public event Action<bool> OnChanged;

        // PORTED_RVA: 0x5b7e3ac
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5b7e3b4
        public LockDescriptionBase Description => _description;

        // PORTED_RVA: 0x5b7e3bc
        // PORTED_RVA: 0x5b7e3c4
        public bool IsUnlocked { get; private set; }

        // PORTED_RVA: 0x5b7e3cc
        public SimpleLockModel(EntityContext context, SimpleLockDescription description, IDictionary<string, object> rawNode)
        {
            _context = context;
            _description = description;
            IsUnlocked = rawNode.GetBool("is_unlocked");
        }

        // PORTED_RVA: 0x5b7e470
        public void Unlock(IEntity location, IArguments arg)
        {
            if (!_description.UnlockRequirement.Check(location, arg))
            {
                return;
            }
            if (!IsUnlocked)
            {
                if (!_description.UnlockPrice.Check(location, arg))
                {
                    return;
                }
                _description.UnlockPrice.Pay(location, arg);
            }
            IsUnlocked = true;
            _description.UnlockLocationReward.Award(location, arg);
            CallChanged();
        }

        // PORTED_RVA: 0x5b7e720
        public void Lock()
        {
            IsUnlocked = false;
            CallChanged();
        }

        // PORTED_RVA: 0x5b7e700
        private void CallChanged()
        {
            OnChanged?.Invoke(IsUnlocked);
        }

        // PORTED_RVA: 0x5b7e744
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("is_unlocked", IsUnlocked);
            writer.WriteDictionaryEnd();
        }
    }
}
