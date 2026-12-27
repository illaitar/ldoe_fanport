// PORTED_CLASS: Assets.Core.Models.LiveOpsEvent.LiveOpsEventModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Game.GlobalMap.Models.GlobalMapEvent;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Model;
using Assets.Core.Models.QuestsNew;
using Assets.Core.Models.Resources;
using Assets.Core.Models.SerializableModels;
using Client.Models.Users.EventModel;
using Extensions;

namespace Assets.Core.Models.LiveOpsEvent
{
    public sealed class LiveOpsEventModel : Entity.Entity, IEventModel, IModel, ISerializableObject, IIdentified
    {
        private readonly LiveOpsEventModelDescription _description;
        private readonly IDebugLogger _logger;

        public event Action Changed;
        public event Action ResourcesChanged;

        // DISABLED_SCOPE: LiveOpsEvent kept safely inactive in offline standalone build
        public bool Available => false;
        public bool HasLeftoverState => false;
        public EventModelContext Context { get; }
        public IReadOnlyCollection<IQuestInfo> Quests { get; }
        public IReadOnlyCollection<IGlobalMapEvent> GlobalMapEvents { get; }
        public IResourceCollection Resources { get; private set; }

        public LiveOpsEventModel(EventModelContext context, IDictionary<string, object> initNode, LiveOpsEventModelDescription eventModelDescription)
            : base(eventModelDescription != null ? eventModelDescription.Id : string.Empty, context != null && context.Player != null ? context.Player.Context : null)
        {
            _description = eventModelDescription;
            Context = context;
            Quests = Array.Empty<IQuestInfo>();
            GlobalMapEvents = Array.Empty<IGlobalMapEvent>();
            Resources = CreateResourceCollection(eventModelDescription, initNode);
        }

        private IResourceCollection CreateResourceCollection(LiveOpsEventModelDescription eventModelDescription, IDictionary<string, object> initNode)
        {
            IDictionary<string, object> resNode = initNode != null ? initNode.TryGetNode("resources") : Consts.EmptyNode;
            if (eventModelDescription == null || eventModelDescription.Resources == null)
            {
                return new ResourceCollection(Enumerable.Empty<IResource>());
            }

            return new ResourceCollection(eventModelDescription.Resources.Values.Select(r => r.BuildResource(this, resNode)));
        }

        void IEventModel.Reset() => ResetState();
        void IEventModel.Init() { }
        void IEventModel.Update(double deltaTime) { }
        void IEventModel.Dispose() { }
        private void ResetState() { }
        public void CallChanged() => Changed?.Invoke();

        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteDictionaryEnd();
        }
    }
}
