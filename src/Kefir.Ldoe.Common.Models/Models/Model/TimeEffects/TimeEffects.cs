// PORTED_CLASS: Models.Model.TimeEffects.TimeEffects
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;
using Models.Model.IndexedDescribedModels;
using Models.Model.TimeEffect;

namespace Models.Model.TimeEffects
{
    public class TimeEffects : Model<IndexedDescribedModels<ITimeEffectDescription, ITimeEffect>>, ITimeEffects, IModel, IProperty, IIdentified, IEnumerable<ITimeEffect>, IEnumerable
    {
        // PORTED_RVA: 0x8b36744
        // PORTED_RVA: 0x8b367e0
        public event TimeEffectsHandler ItemAdded;

        // PORTED_RVA: 0x8b3687c
        // PORTED_RVA: 0x8b36918
        public event TimeEffectsHandler ItemRemoved;

        // PORTED_RVA: 0x8b369b4
        public TimeEffects(string id, IEntity entity)
            : base(entity, new IndexedDescribedModels<ITimeEffectDescription, ITimeEffect>(id, entity, key => new TimeEffect.TimeEffect(key, entity)))
        {
            _data.Added += OnAdded;
            _data.Removed += OnRemoved;
        }

        // PORTED_RVA: 0x8b36bd4
        private void OnAdded(ITimeEffect item)
        {
            CallItemAdded(item);
        }

        // PORTED_RVA: 0x8b36c0c
        private void OnRemoved(ITimeEffect item)
        {
            CallItemRemoved(item);
        }

        // PORTED_RVA: 0x8b36c44
        public bool Contains(ITimeEffectDescription timeEffectDescription)
        {
            return _data.Contains(timeEffectDescription);
        }

        // PORTED_RVA: 0x8b36c9c
        public IEnumerator<ITimeEffect> GetEnumerator()
        {
            return _data.GetEnumerator();
        }

        // PORTED_RVA: 0x8b36cec
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8b36bf0
        private void CallItemAdded(ITimeEffect effect)
        {
            ItemAdded?.Invoke(effect);
        }

        // PORTED_RVA: 0x8b36c28
        private void CallItemRemoved(ITimeEffect effect)
        {
            ItemRemoved?.Invoke(effect);
        }
    }
}
