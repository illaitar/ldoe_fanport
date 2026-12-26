// PORTED_CLASS: Assets.Core.Game.Battle.BehaviourNodeCollectionDialogCondition
using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Description;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Battle
{
    public class BehaviourNodeCollectionDialogCondition : TypedDescription, IBehaviourConditionDescription
    {
        // PORTED_RVA: 0x4a45a34
        public string CollectionId { get; set; }

        // PORTED_RVA: 0x4a45a44
        public bool RequireFilled { get; set; }

        // PORTED_RVA: 0x4a45a54
        public BehaviourNodeCollectionDialogCondition(IDictionary<string, object> descrNode)
            : base(descrNode.GetString("id", ""), descrNode)
        {
            CollectionId = descrNode.GetString("collection_id", "");
            RequireFilled = descrNode.GetBool("require_filled", true);
        }

        // PORTED_RVA: 0x4a45b4c
        public bool Check(Player player)
        {
            if (!BehaviourNodeDialogHelper.TryGetCurrentDialog(player, string.Empty, out DialogController dialog))
            {
                return false;
            }

            if (dialog is BaseCollectionDialog collectionDialog && collectionDialog.Collection != null)
            {
                IBuildingCollection collection = collectionDialog.Collection;
                if (collection.Description.Id == CollectionId)
                {
                    return collection.IsBuilt == RequireFilled;
                }
            }

            return false;
        }
    }
}
