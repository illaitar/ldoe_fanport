// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.EventNpcReputation.EventNpcReputationViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.Inventory.EventNpcReputation
{
    public class EventNpcReputationViewDescription
    {
        public readonly IList<EventNpcReputationExchangeCellViewDescription> Prices = new List<EventNpcReputationExchangeCellViewDescription>();
        public readonly List<string> PricesStacksId = new List<string>();

        // PORTED_RVA: 0x50df528
        public string Image { get; }
        // PORTED_RVA: 0x50df530
        public string Message { get; }
        // PORTED_RVA: 0x50df538
        public string TitleLabelTerm { get; }
        // PORTED_RVA: 0x50df540
        public string LevelLabelTerm { get; }
        // PORTED_RVA: 0x50df548
        public string ReturnLaterTerm { get; }
        // PORTED_RVA: 0x50df550
        public string ResourceId { get; }
        // PORTED_RVA: 0x50df558
        public string ConverterGroupId { get; }
        // PORTED_RVA: 0x50df560
        public string TimeAmountId { get; }
        // PORTED_RVA: 0x50df568
        public bool UpdateTimerOnComplete { get; }
        // PORTED_RVA: 0x50df570
        public List<string> Hints { get; }

        // PORTED_RVA: 0x50de464
        public EventNpcReputationViewDescription(IDictionary<string, object> descrNode)
        {
            Image = descrNode.GetString("image");
            Message = descrNode.GetString("message");
            LevelLabelTerm = descrNode.GetString("level_label_term");
            TitleLabelTerm = descrNode.GetString("title_label_term");
            ReturnLaterTerm = descrNode.GetString("return_later_term");
            ResourceId = descrNode.GetString("resource_id");
            ConverterGroupId = descrNode.GetString("converter_group_id");
            TimeAmountId = descrNode.GetString("time_amount_id");
            UpdateTimerOnComplete = descrNode.GetBool("update_timer_on_complete", true);
            Hints = descrNode.GetStringList("hints");
            foreach (object obj in descrNode.GetObjectList("prices"))
            {
                EventNpcReputationExchangeCellViewDescription item = new EventNpcReputationExchangeCellViewDescription((IDictionary<string, object>)obj);
                Prices.Add(item);
                PricesStacksId.Add(item.StackId);
            }
        }
    }
}
