// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.TrophyBoard.TrophyBoardDialogDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.TrophyBoard
{
    public class TrophyBoardDialogDescription : Description
    {
        public string Title { get; }
        public string Description { get; }
        public string SpriteForDescription { get; }
        public string SpriteForCell { get; }

        // PORTED_RVA: 0x508f844
        public TrophyBoardDialogDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Title = descrNode.GetString("title", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            SpriteForDescription = descrNode.GetString("sprite_for_description", string.Empty);
            SpriteForCell = descrNode.GetString("sprite_for_cell", string.Empty);
        }
    }
}
