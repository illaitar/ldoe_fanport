// PORTED_CLASS: Assets.Core.Game.Battle.Location.Farm.FarmBridgeCollectionController
using System.Collections.Generic;

namespace Assets.Core.Game.Battle.Location.Farm
{
    public class FarmBridgeCollectionController : LocationDecorCollectionController
    {
        // PORTED_RVA: 0x4b70d90
        public override void CompleteFx(bool isCompleted, List<string> completedItem)
        {
            base.CompleteFx(isCompleted, completedItem);
            GameManager.SoundManager.PlaySound("sounds_other_hard_craft_complete");
        }

        // PORTED_RVA: 0x4b70e10
        public FarmBridgeCollectionController()
        {
        }
    }
}
