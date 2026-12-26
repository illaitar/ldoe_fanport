// PORTED_CLASS: LdoeClient.Models.CharacterBuffsModel
using System;
using System.Collections.Generic;
using Framework.Legacy.Core.Collection;
using LdoeClient.Models.Fields.Base;
using Models.Model.ActiveBuff;
using Models.Model.ActiveBuffs;
using Models.Model.BuffDescription;

namespace LdoeClient.Models
{
    public class CharacterBuffsModel : IListener
    {
        private readonly IActiveBuffs _activeBuffs;
        private readonly Framework.Legacy.Core.Collection.IReadOnlyCollection<IBuffDescription> _buffsReferences;
        private readonly Dictionary<string, BuffModel> _models;

        // PORTED_RVA: 0x8943cc0
        public event Action Updated;

        // PORTED_RVA: 0x8943df8
        public CharacterBuffsModel(IActiveBuffs activeBuffs, Framework.Legacy.Core.Collection.IReadOnlyCollection<IBuffDescription> buffsReferences)
        {
            _models = new Dictionary<string, BuffModel>();
            _activeBuffs = activeBuffs;
            _buffsReferences = buffsReferences;
        }

        // PORTED_RVA: 0x8943eb0
        public IEnumerator<BuffModel> GetEnumerator()
        {
            return _models.Values.GetEnumerator();
        }

        // PORTED_RVA: 0x8943f60
        public bool TryGetModel(string id, out BuffModel buffModel)
        {
            buffModel = null;
            if (_models.ContainsKey(id))
            {
                buffModel = _models[id];
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x894401c
        public void AddListener()
        {
            foreach (string key in _activeBuffs.Keys)
            {
                BuffModel buffModel = new BuffModel(_activeBuffs[key]);
                AttachItem(buffModel);
                _models.Add(key, buffModel);
            }
            _activeBuffs.ItemAdded += OnItemAdded;
            _activeBuffs.ItemRemoved += OnItemRemoved;
        }

        // PORTED_RVA: 0x8944608
        public void RemoveListener()
        {
            _activeBuffs.ItemAdded -= OnItemAdded;
            _activeBuffs.ItemRemoved -= OnItemRemoved;
            foreach (KeyValuePair<string, BuffModel> pair in _models)
            {
                DetachItem(pair.Value);
            }
            _models.Clear();
        }

        // PORTED_RVA: 0x8944954
        private void OnItemAdded(IActiveBuffs buffs, IActiveBuff item)
        {
            BuffModel buffModel = new BuffModel(item);
            AttachItem(buffModel);
            _models.Add(item.Id, buffModel);
            CallUpdated();
        }

        // PORTED_RVA: 0x8944ab4
        private void OnItemRemoved(IActiveBuffs buffs, IActiveBuff item)
        {
            DetachItem(_models[item.Id]);
            _models.Remove(item.Id);
            CallUpdated();
        }

        // PORTED_RVA: 0x894457c
        private void AttachItem(BuffModel item)
        {
            item.Changed += OnItemChanged;
        }

        // PORTED_RVA: 0x89448c8
        private void DetachItem(BuffModel item)
        {
            item.Changed -= OnItemChanged;
        }

        // PORTED_RVA: 0x8944c40
        private void OnItemChanged()
        {
            CallUpdated();
        }

        // PORTED_RVA: 0x8944a98
        private void CallUpdated()
        {
            Updated?.Invoke();
        }
    }
}
