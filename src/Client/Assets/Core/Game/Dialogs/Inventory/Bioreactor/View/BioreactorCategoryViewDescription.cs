// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Bioreactor.View.BioreactorCategoryViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Bioreactor.View
{
    public class BioreactorCategoryViewDescription : Description
    {
        private readonly ICollection<string> _recyclingItemsTags;

        public string DropStackActionId { get; }

        // PORTED_RVA: 0x515f280
        public BioreactorCategoryViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            DropStackActionId = descrNode.GetString("drop_stack_action_id", string.Empty);
            _recyclingItemsTags = new HashSet<string>(descrNode.GetStringList("item_tags"));
        }

        // PORTED_RVA: 0x515f3a4
        public bool Contains(IEnumerable<string> tags)
        {
            return tags.Any(tag => _recyclingItemsTags.Contains(tag));
        }
    }
}
