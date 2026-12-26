// PORTED_CLASS: Assets.Core.Models.Healer.PlayerHealerModel
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Model;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.SerializableModels;
using Assets.Core.Models.TsNow;
using Extensions;
using Framework.Legacy.Core.Either;
using Models.Unit;
using UnityEngine.Pool;

namespace Assets.Core.Models.Healer
{
    public class PlayerHealerModel : IPlayerHealerModel, IModel, ISerializableObject
    {
        private readonly ITsNow _tsNow;
        private readonly List<int> _indices = new List<int> { -1, -1, -1 };
        private readonly IRandomModel _random;

        // PORTED_RVA: 0x5dc29b8
        // PORTED_RVA: 0x5dc2a54
        public event Action OnComplete;

        // PORTED_RVA: 0x5dc2af0
        // PORTED_RVA: 0x5dc2ba0
        public event Action<int> OnSelected;

        // PORTED_RVA: 0x5dc2c50
        // PORTED_RVA: 0x5dc2cec
        public event Action OnRerolled;

        // PORTED_RVA: 0x5dc2970
        public bool IsSerializable => true;

        // PORTED_RVA: 0x5dc2978
        public IHealerDescription Description { get; }

        // PORTED_RVA: 0x5dc2980
        public IList<int> Indices => _indices;

        // PORTED_RVA: 0x5dc2988
        // PORTED_RVA: 0x5dc2990
        public double LastTs { get; private set; }

        // PORTED_RVA: 0x5dc2998
        // PORTED_RVA: 0x5dc29a0
        public bool Completed { get; private set; }

        // PORTED_RVA: 0x5dc29a8
        // PORTED_RVA: 0x5dc29b0
        public int SelectedItem { get; private set; }

        // PORTED_RVA: 0x5dc2d88
        public PlayerHealerModel(IHealerDescription description, IRandomModel random, ITsNow tsNow, IDictionary<string, object> initNode)
        {
            _tsNow = tsNow;
            Description = description;
            SelectedItem = -1;
            LastTs = initNode.GetDouble("last_ts");
            Completed = initNode.GetBool("completed");
            List<int> indices = initNode.GetIntList("indices");
            for (int i = 0; i < indices.Count; i++)
            {
                _indices[i] = indices[i];
            }
            _random = random;
        }

        // PORTED_RVA: 0x5dc30bc
        public IEither<Unit, string> GetActionId()
        {
            string actionId = GetSelectedItemDescription()?.ActionId;
            if (!string.IsNullOrEmpty(actionId))
            {
                return new Right<Unit, string>(actionId);
            }
            return new Left<Unit, string>(Unit.unit);
        }

        // PORTED_RVA: 0x5dc31ec
        public IEither<Unit, string> GetBuffName()
        {
            string buffName = GetSelectedItemDescription()?.BuffName;
            if (!string.IsNullOrEmpty(buffName))
            {
                return new Right<Unit, string>(buffName);
            }
            return new Left<Unit, string>(Unit.unit);
        }

        // PORTED_RVA: 0x5dc30d8
        private HealerItemDescription GetSelectedItemDescription()
        {
            if (SelectedItem == -1)
            {
                return null;
            }
            return Description.Items[_indices[SelectedItem]];
        }

        // PORTED_RVA: 0x5dc3208
        public void SelectItem(int index)
        {
            if (SelectedItem == -1)
            {
                SelectedItem = index;
                OnSelected?.Invoke(index);
            }
        }

        // PORTED_RVA: 0x5dc3234
        public void Complete()
        {
            Completed = true;
            OnComplete?.Invoke();
            CryptoManager.LastChangeTs++;
            CryptoManager.SetDirty();
        }

        // PORTED_RVA: 0x5dc3320
        public void Fail()
        {
            SelectedItem = -1;
        }

        // PORTED_RVA: 0x5dc332c
        public void Generate()
        {
            LastTs = _tsNow.Now;
            Completed = false;
            RollItems(_indices.Count);
        }

        // PORTED_RVA: 0x5dc3a50
        public void Reroll()
        {
            RollItems(Description.MaxOldItemsInReroll);
            OnRerolled?.Invoke();
        }

        // PORTED_RVA: 0x5dc3b24
        public bool IsSyncAction(string actionId)
        {
            if (string.IsNullOrEmpty(Description.SyncItemActionId))
            {
                return false;
            }
            return Description.SyncItemActionId == actionId;
        }

        // PORTED_RVA: 0x5dc33f4
        // PORTED_RVA: 0x5dc3c64
        // PORTED_RVA: 0x5dc3fc0
        private void RollItems(int maxOldItems)
        {
            SelectedItem = -1;
            List<HealerItemDescription> items = Description.Items;
            using (CollectionPool<List<int>, int>.Get(out List<int> allCandidates))
            using (CollectionPool<List<int>, int>.Get(out List<int> newCandidates))
            {
                for (int i = 0; i < items.Count; i++)
                {
                    if (items[i].Weight > 0f)
                    {
                        allCandidates.Add(i);
                        if (!_indices.Contains(i))
                        {
                            newCandidates.Add(i);
                        }
                    }
                }
                int oldCount = 0;
                for (int i = 0; i < _indices.Count; i++)
                {
                    List<int> pool = oldCount < maxOldItems || newCandidates.Count <= 0 ? allCandidates : newCandidates;
                    int chosen = ViewHelpers.CalculateRandomItemByWeight(pool, (int candidate) => items[candidate].Weight, _random);
                    _indices[i] = chosen;
                    allCandidates.Remove(chosen);
                    if (!newCandidates.Remove(chosen))
                    {
                        oldCount++;
                    }
                }
                CryptoManager.LastChangeTs++;
                CryptoManager.SetDirty();
            }
        }

        // PORTED_RVA: 0x5dc3c6c
        public void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("last_ts", LastTs);
            writer.NextValue();
            writer.WriteKeyValue("completed", Completed);
            writer.NextValue();
            writer.WriteKeyValue("indices", _indices);
            writer.WriteDictionaryEnd();
        }
    }
}
