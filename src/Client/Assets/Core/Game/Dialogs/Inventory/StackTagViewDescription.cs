// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.StackTagViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class StackTagViewDescription : TypedDescription, IStackTagViewDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x505e7ac
        public string Icon { get; }

        // PORTED_RVA: 0x505e7b4
        public StackTagViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Icon = descrNode.GetString("icon", string.Empty);
        }
    }
}
