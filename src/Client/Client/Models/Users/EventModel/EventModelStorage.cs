// PORTED_CLASS: Client.Models.Users.EventModel.EventModelStorage
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;

namespace Client.Models.Users.EventModel
{
    public sealed class EventModelStorage : PlayerStorageContainer<EventModelDecorator>
    {
        private readonly Player _player;
        private readonly Descriptions<EventModelRuleDescription> _eventModelRules;

        // PORTED_RVA: 0x4a244ac
        public EventModelStorage(PlayerStorageModels storage, Player player, Descriptions<EventModelRuleDescription> eventModelRules)
            : base(storage.GetModel("event_models"))
        {
            _player = player;
            _eventModelRules = eventModelRules;
        }

        // PORTED_RVA: 0x66b988c
        public T GetModel<T>(string id) where T : IEventModel
        {
            return (T)GetOrCreateDecorator(id).Model;
        }

        // PORTED_RVA: 0x4a24558
        public EventModelDecorator GetOrCreateDecorator(string id, IDictionary<string, object> initNode = null)
        {
            return GetOrCreateItem(id, initNode);
        }

        // PORTED_RVA: 0x4a245b8
        protected override EventModelDecorator CreateItem(string id, IDictionary<string, object> initNode)
        {
            return new EventModelDecorator(id, _player, initNode, _eventModelRules[id]);
        }
    }
}
