// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ChiefBiker.ChiefBikerViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ChiefBiker
{
    public class ChiefBikerViewDescription
    {
        // PORTED_RVA: 0x4fad740
        public string SkipActionId { get; }

        // PORTED_RVA: 0x4fad748
        public List<ChiefBikerWeekViewDescription> Weeks { get; }

        // PORTED_RVA: 0x4fac6d8
        public ChiefBikerViewDescription(IDictionary<string, object> node)
        {
            SkipActionId = node.GetString("skip_action_id", string.Empty);
            IList<IDictionary<string, object>> weeks = node.GetNodeList("weeks");
            Weeks = new List<ChiefBikerWeekViewDescription>(weeks.Count);
            foreach (IDictionary<string, object> week in weeks)
            {
                Weeks.Add(new ChiefBikerWeekViewDescription(week));
            }
        }
    }
}
