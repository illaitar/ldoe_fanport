// PORTED_CLASS: Assets.Core.Models.Users.LocationObject.LocationObjects
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Entity;
using Assets.Core.Models.SerializableModels;
using Framework.Legacy.Core.Either;
using Models.Unit;

namespace Assets.Core.Models.Users.LocationObject
{
    public sealed class LocationObjects : IndexedCollection<LocationObjectModel, EntityContext>
    {
        private readonly Dictionary<string, HashSet<LocationObjectModel>> _objectsById = new Dictionary<string, HashSet<LocationObjectModel>>();

        // PORTED_RVA: 0x607bd84
        public LocationObjects(LocationModel locationModel, EntityContext entityContext, IDictionary<string, object> initNode)
            : base(locationModel, entityContext.TsNow, entityContext, initNode)
        {
            foreach (LocationObjectModel item in this)
            {
                AddItemToCategory(item);
            }
        }

        // PORTED_RVA: 0x607c174
        protected override void OnItemAdded(LocationObjectModel item)
        {
            AddItemToCategory(item);
        }

        // PORTED_RVA: 0x607c178
        protected override void OnItemRemoved(LocationObjectModel item)
        {
            _context?.ProducerScopes?.NotifyOwnerGone(item);
            RemoveItemFromCategory(item);
        }

        // PORTED_RVA: 0x607c254
        public IEnumerable<LocationObjectModel> ForEach(string locationObjectId)
        {
            if (_objectsById.TryGetValue(locationObjectId, out HashSet<LocationObjectModel> set))
            {
                return set;
            }

            return Array.Empty<LocationObjectModel>();
        }

        // PORTED_RVA: 0x607c06c
        private void AddItemToCategory(LocationObjectModel item)
        {
            if (!_objectsById.TryGetValue(item.Id, out HashSet<LocationObjectModel> set))
            {
                set = new HashSet<LocationObjectModel>();
                _objectsById.Add(item.Id, set);
            }

            set.Add(item);
        }

        // PORTED_RVA: 0x607c1b8
        private void RemoveItemFromCategory(LocationObjectModel item)
        {
            if (_objectsById.TryGetValue(item.Id, out HashSet<LocationObjectModel> set))
            {
                set.Remove(item);
            }
        }

        // PORTED_RVA: 0x607c334
        protected override IEither<Unit, LocationObjectModel> BuildItem(string uid, string descriptionId, IDictionary<string, object> initNode)
        {
            if (!_context.References.LocationObjectDescriptions.ContainsKey(descriptionId))
            {
                return new Left<Unit, LocationObjectModel>(Unit.unit);
            }

            return new Right<Unit, LocationObjectModel>(CreateItem(uid, descriptionId, initNode));
        }

        // PORTED_RVA: 0x607c468
        public LocationObjectModel CreateItem(string uid, string descriptionId, IDictionary<string, object> initNode)
        {
            LocationObjectDescription description = _context.References.LocationObjectDescriptions[descriptionId];
            return FactoryManager.Factory.Build<LocationObjectModel>(description.Type, uid, _context, description, initNode);
        }

        // PORTED_RVA: 0x607c658
        protected override string GetDescriptionId(LocationObjectModel item)
        {
            return item.Id;
        }

        // PORTED_RVA: 0x607c66c
        protected override string GetItemId(LocationObjectModel item)
        {
            return item.Id;
        }
    }
}
