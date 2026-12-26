// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.PlayerCollectionRequirement
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Entity;
using Assets.Core.Models.PlayerCollections;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class PlayerCollectionRequirement : Requirement
    {
        // PORTED_RVA: 0x476d644
        public string Collection { get; }

        // PORTED_RVA: 0x476d64c
        public PlayerCollectionRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            Collection = descrNode.GetString("collection", "");
        }

        // PORTED_RVA: 0x476d6fc
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            return entity.Get<PlayerCollectionModels>("collections").Get<IBuildingCollection>(Collection).IsCompleted;
        }
    }
}
