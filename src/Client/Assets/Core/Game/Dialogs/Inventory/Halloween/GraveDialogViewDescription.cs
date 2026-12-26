// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Halloween.GraveDialogViewDescription
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.Halloween
{
    public class GraveDialogViewDescription
    {
        // PORTED_RVA: 0x50cab8c
        // PORTED_RVA: 0x50cab94
        public string GraveResourceId { get; private set; }

        // PORTED_RVA: 0x50cab9c
        // PORTED_RVA: 0x50caba4
        public List<string> PriceStackIds { get; private set; }

        // PORTED_RVA: 0x50cabac
        // PORTED_RVA: 0x50cabb4
        public Dictionary<string, GraveSkinViewDescription> Skins { get; private set; }

        // PORTED_RVA: 0x50cabbc
        public GraveDialogViewDescription(IDictionary<string, object> descrNode)
        {
            GraveResourceId = descrNode.GetString("grave_resource_id", string.Empty);
            PriceStackIds = descrNode.GetStringList("price_stack_ids");
            Skins = new Dictionary<string, GraveSkinViewDescription>();
            IDictionary<string, object> skinsNode = descrNode.GetNode("skins");
            foreach (KeyValuePair<string, object> kvp in skinsNode)
            {
                Skins[kvp.Key] = new GraveSkinViewDescription(kvp.Key, skinsNode.GetNode(kvp.Key));
            }
        }

        // PORTED_RVA: 0x50ca7f4
        public GraveSkinViewDescription GetSkin(string stackId)
        {
            for (int i = 0; i < Skins.Count; i++)
            {
                GraveSkinViewDescription skin = Skins[i.ToString()];
                if (stackId == skin.StackId)
                {
                    return skin;
                }
            }

            return null;
        }
    }
}
