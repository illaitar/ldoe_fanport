// PORTED_CLASS: Assets.Core.Game.Views.BlockReasons.ViewBlockReasonDescriptionBase`1
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Views.BlockReasons
{
    public abstract class ViewBlockReasonDescriptionBase<TRequirement> : TypedDescription, IViewBlockReasonDescription, ITypedDescription, IDescription, IIdentified, ITyped
        where TRequirement : IRequirement
    {
        protected string _description;
        protected TRequirement _requirement;

        // PORTED_RVA: 0x7f39f5c
        public int Priority { get; }

        // PORTED_RVA: 0x7f39f64
        protected ViewBlockReasonDescriptionBase(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            Priority = descrNode.GetInt("priority", 0);
            _description = descrNode.GetString("description", string.Empty);
            _requirement = (TRequirement)BuildTypedDescription<IRequirement>(descrNode.TryGetNode("requirement"));
        }

        // PORTED_RVA: 0x7f3a11c
        public virtual bool Check(Player player, Arguments args)
        {
            return _requirement.Check(player, args);
        }

        public abstract string GetReasonDescriptionLocalized(Player player, Arguments args);
    }
}
