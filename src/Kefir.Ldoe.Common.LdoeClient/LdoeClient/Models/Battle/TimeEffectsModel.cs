// PORTED_CLASS: LdoeClient.Models.Battle.TimeEffectsModel
using System;
using System.Collections.Generic;
using Models.Model.TimeEffect;
using Models.Model.TimeEffects;

namespace LdoeClient.Models.Battle
{
    public class TimeEffectsModel : FieldsModel, ITimeEffectsModel
    {
        private readonly ITimeEffects _timeEffects;

        // PORTED_RVA: 0x8a179ac
        public event Action<ITimeEffect> Added;

        // PORTED_RVA: 0x8a17b0c
        public event Action<ITimeEffect> Removed;

        // PORTED_RVA: 0x8a17c6c
        public TimeEffectsModel(ITimeEffects timeEffects)
        {
            _timeEffects = timeEffects;
            AddListeners();
        }

        // PORTED_RVA: 0x8a17ca4
        private void AddListeners()
        {
            _timeEffects.ItemAdded += OnAdded;
            _timeEffects.ItemRemoved += OnRemoved;
        }

        // PORTED_RVA: 0x8a17e34
        private void RemoveListeners()
        {
            _timeEffects.ItemAdded -= OnAdded;
            _timeEffects.ItemRemoved -= OnRemoved;
        }

        // PORTED_RVA: 0x8a17fc8
        private void OnAdded(ITimeEffect timeEffect)
        {
            Added?.Invoke(timeEffect);
        }

        // PORTED_RVA: 0x8a17fe4
        private void OnRemoved(ITimeEffect timeEffect)
        {
            Removed?.Invoke(timeEffect);
        }

        // PORTED_RVA: 0x8a18000
        public IEnumerator<ITimeEffect> GetEnumerator()
        {
            return _timeEffects.GetEnumerator();
        }

        // PORTED_RVA: 0x8a180a0
        public bool Contains(ITimeEffectDescription timeEffectDescription)
        {
            return _timeEffects.Contains(timeEffectDescription);
        }

        // PORTED_RVA: 0x8a1814c
        public void Dispose()
        {
            RemoveListeners();
        }
    }
}
