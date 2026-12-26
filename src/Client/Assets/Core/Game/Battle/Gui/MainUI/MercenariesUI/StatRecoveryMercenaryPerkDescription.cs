// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.StatRecoveryMercenaryPerkDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Models.DomainSpecificLanguage.Amount;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class StatRecoveryMercenaryPerkDescription : BaseMercenaryPerkDescription
    {
        // PORTED_RVA: 0x4cf9ba4
        public string StatId { get; }

        // PORTED_RVA: 0x4cf9bac
        public IAmount ReadyPerkStatAmount { get; }

        // PORTED_RVA: 0x4cf9bb4
        public IAmount MaxStatAmount { get; }

        // PORTED_RVA: 0x4cf9bbc
        public StatRecoveryMercenaryPerkDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            StatId = descrNode.GetString("stat_id", string.Empty);
            ReadyPerkStatAmount = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("ready_perk_stat_amount", string.Empty) });
            MaxStatAmount = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("max_stat_amount", string.Empty) });
        }
    }
}
