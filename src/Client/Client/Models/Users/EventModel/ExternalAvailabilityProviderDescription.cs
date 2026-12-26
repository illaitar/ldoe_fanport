// PORTED_CLASS: Client.Models.Users.EventModel.ExternalAvailabilityProviderDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.GlobalTimers;
using Assets.Core.Models.Users;
using Extensions;

namespace Client.Models.Users.EventModel
{
    public sealed class ExternalAvailabilityProviderDescription : TypedDescription, IAvailabilityProviderDescription
    {
        // PORTED_RVA: 0x4a201b4
        public IGlobalTimerDescription GlobalTimer => ExternalAvailabilityProvider.GlobalTimer;

        // PORTED_RVA: 0x4a20254
        public bool TutorCompletionRequired => ExternalAvailabilityProvider.TutorCompletionRequired;

        // PORTED_RVA: 0x4a202f8
        public string TutorQuest => ExternalAvailabilityProvider.TutorQuest;

        // PORTED_RVA: 0x4a2039c
        public string TutorBoolFlag => ExternalAvailabilityProvider.TutorBoolFlag;

        // PORTED_RVA: 0x4a20440
        public string CustomCompletionQuest => ExternalAvailabilityProvider.CustomCompletionQuest;

        // PORTED_RVA: 0x4a204e4
        public string CustomCompletionTask => ExternalAvailabilityProvider.CustomCompletionTask;

        // PORTED_RVA: 0x4a20588
        public int? PlayerLevelRequired => ExternalAvailabilityProvider.PlayerLevelRequired;

        // PORTED_RVA: 0x4a2062c
        public string PlayerLevelResource => ExternalAvailabilityProvider.PlayerLevelResource;

        // PORTED_RVA: 0x4a206d0
        public IRequirement CustomRequirement => ExternalAvailabilityProvider.CustomRequirement;

        // PORTED_RVA: 0x4a20774
        public IAvailabilityProviderDescription ExternalAvailabilityProvider { get; }

        // PORTED_RVA: 0x4a2077c
        public string ExternalProviderId { get; }

        // PORTED_RVA: 0x4a20784
        public ExternalAvailabilityProviderDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            ExternalProviderId = descrNode.GetString("id", string.Empty);
            ExternalAvailabilityProvider = Client.Models.References.References.Instance.ExternalAvailabilityProviders[ExternalProviderId];
        }

        // PORTED_RVA: 0x4a2089c
        public IAvailabilityObserver CreateObserver(string globalTimerId, Player player)
        {
            return new ExternalAvailabilityObserver(globalTimerId, player, this);
        }

        // PORTED_RVA: 0x4a209ec
        public string GetGlobalTimerId(string eventModelId)
        {
            return "external_availability_provider." + ExternalProviderId;
        }
    }
}
