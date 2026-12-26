// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI.TimeRecoveryMercenaryPerkDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Extensions;
using Extensions;
using Assets.Core.Models.DomainSpecificLanguage.Amount;

namespace Assets.Core.Game.Battle.Gui.MainUI.MercenariesUI
{
    public class TimeRecoveryMercenaryPerkDescription : BaseMercenaryPerkDescription
    {
        // PORTED_RVA: 0x4cfaae0
        public IAmount CoolDownTime { get; }

        // PORTED_RVA: 0x4cfaae8
        public IAmount LastActivationTime { get; }

        // PORTED_RVA: 0x4cfaaf0
        public TimeRecoveryMercenaryPerkDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            CoolDownTime = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("cool_down_time", string.Empty) });
            LastActivationTime = BuildTypedDescription<IAmount>(new object[] { descrNode.GetValue("last_activation_time", string.Empty) });
        }
    }
}
