// PORTED_CLASS: Assets.Core.Models.Unlock.UnlockModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Model;
using Assets.Core.Models.SerializableModels;
using Extensions;

namespace Assets.Core.Models.Unlock
{
    public class UnlockModel : IModel, ISerializableObject
    {
        private readonly List<ILockModel> _lockModels;
        private readonly EntityContext _context;

        // PORTED_RVA: 0x5b7e8d0
        // PORTED_RVA: 0x5b7e980
        public event Action<bool> OnChanged;

        // PORTED_RVA: 0x5b7ea30
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5b7ea38
        public int UnlockedCount
        {
            get
            {
                int count = 0;
                for (int i = 0; i < _lockModels.Count; i++)
                {
                    if (_lockModels[i].IsUnlocked)
                    {
                        count++;
                    }
                }
                return count;
            }
        }

        // PORTED_RVA: 0x5b7eb54
        public int LockedCount => _lockModels.Count - UnlockedCount;

        // PORTED_RVA: 0x5b7eba8
        public bool IsUnlocked => LockedCount == 0;

        // PORTED_RVA: 0x5b7ebc0
        public UnlockModel(EntityContext context, IList<LockDescriptionBase> descriptions, IDictionary<string, object> rawNode)
        {
            _context = context;
            _lockModels = new List<ILockModel>();
            IList<IDictionary<string, object>> nodeList = rawNode.GetNodeList("unlock_states");
            for (int i = 0; i < descriptions.Count; i++)
            {
                LockDescriptionBase lockDescription = descriptions[i];
                IDictionary<string, object> node = i < nodeList.Count
                    ? nodeList[i]
                    : new Dictionary<string, object> { { "unlock_states", false } };
                _lockModels.Add(FactoryManager.Factory.Build<ILockModel>(lockDescription.Type, _context, lockDescription, node));
            }
            foreach (ILockModel lockModel in _lockModels)
            {
                lockModel.OnChanged += OnUnlockModelChanged;
            }
        }

        // PORTED_RVA: 0x5b7f294
        private void OnUnlockModelChanged(bool state)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5b7f2d0
        public ILockModel GetCurrentLockModel()
        {
            for (int i = 0; i < _lockModels.Count; i++)
            {
                if (!_lockModels[i].IsUnlocked)
                {
                    return _lockModels[i];
                }
            }
            return _lockModels[_lockModels.Count - 1];
        }

        // PORTED_RVA: 0x5b7f3f0
        public void ChangeDescription(IList<LockDescriptionBase> descriptions)
        {
            foreach (ILockModel lockModel in _lockModels)
            {
                lockModel.OnChanged -= OnUnlockModelChanged;
            }
            _lockModels.Clear();
            Dictionary<string, object> defaultNode = new Dictionary<string, object> { { "unlock_states", false } };
            foreach (LockDescriptionBase lockDescription in descriptions)
            {
                _lockModels.Add(FactoryManager.Factory.Build<ILockModel>(lockDescription.Type, _context, lockDescription, defaultNode));
            }
            foreach (ILockModel lockModel in _lockModels)
            {
                lockModel.OnChanged += OnUnlockModelChanged;
            }
            CallChanged();
        }

        // PORTED_RVA: 0x5b7fca0
        public void Unlock(IEntity entity, IArguments arguments = null)
        {
            foreach (ILockModel lockModel in _lockModels)
            {
                lockModel.Unlock(entity, arguments);
            }
        }

        // PORTED_RVA: 0x5b7fe58
        public void Lock()
        {
            foreach (ILockModel lockModel in _lockModels)
            {
                lockModel.Lock();
            }
        }

        // PORTED_RVA: 0x5b7f298
        private void CallChanged()
        {
            OnChanged?.Invoke(IsUnlocked);
        }

        // PORTED_RVA: 0x5b7fff8
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKey("unlock_states");
            writer.WriteArrayStart();
            bool hasPrevious = false;
            foreach (ILockModel lockModel in _lockModels)
            {
                if (hasPrevious)
                {
                    writer.NextValue();
                }
                writer.WriteValue(lockModel);
                hasPrevious = true;
            }
            writer.WriteArrayEnd();
            writer.WriteDictionaryEnd();
        }
    }
}
