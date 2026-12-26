// PORTED_CLASS: Assets.Core.Models.Resources.Description.ResourceProviders.LiveOpsResourceProviderDescription
using System;
using System.Collections.Generic;
using Assets.Core.Game.Shop.ResourceViewDescriptions;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.LiveOpsEvent;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.Resources.Description.ResourceProviders
{
    public sealed class LiveOpsResourceProviderDescription : TypedDescription, IResourceProviderDescription, ITypedDescription, IDescription, IIdentified, ITyped, IResourceChangeObservable
    {
        // PORTED_RVA: 0x5c407ec
        public string Model { get; }

        // PORTED_RVA: 0x5c407f4
        public string Resource { get; }

        // PORTED_RVA: 0x5c407fc
        public LiveOpsResourceProviderDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Model = descrNode.GetString("model", "");
            Resource = descrNode.GetString("resource", "");
        }

        // PORTED_RVA: 0x5c408e0
        public IResource GetResource(Player player, out ResourceViewDescription resourceView)
        {
            IResource resource = player.EventModelStorage.GetModel<LiveOpsEventModel>(Model).Resources[Resource];
            resourceView = player.References.ResourceViewDescriptions.GetValueOrDefault(resource.Id);
            return resource;
        }

        // PORTED_RVA: 0x5c40a84
        public void AttachOnChangeResource(Player player, Action onEventModelChanged)
        {
            player.EventModelStorage.GetModel<LiveOpsEventModel>(Model).ResourcesChanged += onEventModelChanged;
        }

        // PORTED_RVA: 0x5c40afc
        public void DetachOnChangeResource(Player player, Action onEventModelChanged)
        {
            player.EventModelStorage.GetModel<LiveOpsEventModel>(Model).ResourcesChanged -= onEventModelChanged;
        }
    }
}
