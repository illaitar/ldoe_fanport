// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BoxQuests.BoxQuestsDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.BoxQuests
{
    public class BoxQuestsDialogViewDescription
    {
        public Descriptions<IList<BoxQuestsDialogItemViewDescription>> FactionQuestsDescriptions;

        public string Header { get; }
        public string InventorySlotFailText { get; }
        public IRequirement InventorySlotRequirement { get; }
        public string InitialDescription { get; }
        public string AllQuestsCompletedDescription { get; }
        public string QuestsUnavailableDescription { get; }

        // PORTED_RVA: 0x5155ef8
        public BoxQuestsDialogViewDescription(GameManager manager, IDictionary<string, object> data)
        {
            Header = data.GetString("header", string.Empty);
            InventorySlotFailText = data.GetString("inventory_slot_fail_text", string.Empty);
            InventorySlotRequirement = manager.References.Requirements[data.GetString("inventory_slot_requirement_id", string.Empty)].Requirement;
            InitialDescription = data.GetString("initial_description", string.Empty);
            AllQuestsCompletedDescription = data.GetString("all_quests_completed_description", string.Empty);
            QuestsUnavailableDescription = data.GetString("quest_unavailable_description", string.Empty);

            IDictionary<string, object> factionsNode = data.GetNode("factions");
            FactionQuestsDescriptions = new Descriptions<IList<BoxQuestsDialogItemViewDescription>>();
            foreach (string key in factionsNode.Keys)
            {
                List<BoxQuestsDialogItemViewDescription> list = new List<BoxQuestsDialogItemViewDescription>();
                foreach (IDictionary<string, object> itemData in factionsNode.GetNodeList(key))
                {
                    list.Add(new BoxQuestsDialogItemViewDescription(manager, itemData));
                }

                FactionQuestsDescriptions[key] = list;
            }
        }
    }
}
