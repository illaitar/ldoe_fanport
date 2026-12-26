// PORTED_CLASS: Client.Models.Users.EventModel.EventModelRuleDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Ecs.System;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Client.Models.Users.EventModel
{
    public sealed class EventModelRuleDescription : Description
    {
        // PORTED_RVA: 0x4a1fbe8
        public int Version { get; }

        // PORTED_RVA: 0x4a1fbf0
        public IAvailabilityProviderDescription AvailabilityProvider { get; }

        // PORTED_RVA: 0x4a1fbf8
        public IEventModelDescription ModelDescription { get; }

        // PORTED_RVA: 0x4a1fc00
        public EventModelRuleDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Version = descrNode.GetInt("version", 0);
            AvailabilityProvider = BuildTypedDescription<IAvailabilityProviderDescription>(descrNode.GetNode("availability_provider"));
            ModelDescription = BuildTypedDescription<IEventModelDescription>(id, descrNode.GetNode("description"));
        }

        // PORTED_RVA: 0x4a1fd30
        public IEventModel CreateModel(Player player, IDictionary<string, object> initNode)
        {
            return ModelDescription.CreateModel(new EventModelContext(player, this, BuildAvailabilityObserver(player)), initNode);
        }

        // PORTED_RVA: 0x4a1fe38
        public IAvailabilityObserver BuildAvailabilityObserver(Player player)
        {
            if (Platform.CurrentEnvironment == Platform.Environment.Editor)
            {
                return new ManualAvailabilityObserver(Id, CreateProviderObserver(player));
            }
            return CreateProviderObserver(player);
        }

        // PORTED_RVA: 0x4a1ff64
        private IAvailabilityObserver CreateProviderObserver(Player player)
        {
            return AvailabilityProvider.CreateObserver(AvailabilityProvider.GetGlobalTimerId(Id), player);
        }

        // PORTED_RVA: 0x4a200c8
        public EventModelRateSystem CreateSystem()
        {
            return new EventModelRateSystem(Id, ModelDescription.UpdateRate);
        }
    }
}
