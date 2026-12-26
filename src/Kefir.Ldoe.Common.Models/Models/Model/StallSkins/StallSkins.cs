// PORTED_CLASS: Models.Model.StallSkins.StallSkins
using System;
using System.Collections;
using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.Model.StallSkins
{
    public class StallSkins : Model<ReferenceSetProperty<IStallSkinDescription>>, IStallSkins, IModel, IProperty, IIdentified, IEnumerable<IStallSkinDescription>, IEnumerable
    {
        private Action<IStallSkinDescription> Added;

        // PORTED_RVA: 0x8b40fe8
        // PORTED_RVA: 0x8b41084
        public event Action ModelChanged;

        // PORTED_RVA: 0x8b41120
        public StallSkins(string id, IEntity entity)
            : base(entity, new ReferenceSetProperty<IStallSkinDescription>(id, entity.Context.References.Get<IStallSkinDescription>("stall_skins")))
        {
            _data.Updated += OnDataUpdated;
        }

        // PORTED_RVA: 0x8b413ec
        private void OnDataUpdated(ICollection<IStallSkinDescription> collection)
        {
            CallModelChanged();
        }

        // PORTED_RVA: 0x8b41424
        public IEnumerator<IStallSkinDescription> GetEnumerator()
        {
            return _data.GetEnumerator();
        }

        // PORTED_RVA: 0x8b41474
        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        // PORTED_RVA: 0x8b41478
        public bool Contains(IStallSkinDescription description)
        {
            return _data.Contains(description);
        }

        // PORTED_RVA: 0x8b414d0
        public void Add(IStallSkinDescription description)
        {
            _data.Add(description);
            Added?.Invoke(description);
            CallModelChanged();
        }

        // PORTED_RVA: 0x8b41408
        private void CallModelChanged()
        {
            ModelChanged?.Invoke();
        }
    }
}
