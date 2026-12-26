using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Models.InventoryModels.InventoryCell
{
    public class InventoryCellDescription : TypedDescription
    {
        public bool Writable { get; }

        public bool Removable { get; }

        public bool IsSelectAfterDrop { get; }

        public IRequirement ActiveRequirement { get; }

        public IRequirement StackPlaceRequirement { get; }

        public InventoryCellDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Writable = descrNode.GetBool("writable", true);
            Removable = descrNode.GetBool("removable", true);
            bool defaultSelectAfterDrop = Platform.CurrentLdoePlatform == LdoePlatform.Mobile
                || Platform.CurrentLdoePlatform == LdoePlatform.Support
                || Platform.CurrentLdoePlatform == LdoePlatform.UITest;
            IsSelectAfterDrop = descrNode.GetBool("is_select_after_drop", defaultSelectAfterDrop);
            ActiveRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("active_requirement"));
            StackPlaceRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("stack_place_requirement"));
        }
    }
}
