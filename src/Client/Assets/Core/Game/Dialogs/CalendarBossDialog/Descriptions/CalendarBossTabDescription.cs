// PORTED_CLASS: Assets.Core.Game.Dialogs.CalendarBossDialog.Descriptions.CalendarBossTabDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.DomainSpecificLanguage.Reward;
using Extensions;

namespace Assets.Core.Game.Dialogs.CalendarBossDialog.Descriptions
{
    public sealed class CalendarBossTabDescription : Description
    {
        private readonly CalendarVulnerabilityDescription[] _vulnerabilities;

        public IEnumerable<CalendarVulnerabilityDescription> Vulnerabilities
        {
            // PORTED_RVA: 0x5297990
            get => _vulnerabilities;
        }

        // PORTED_RVA: 0x5297998
        public IAmount LvlAmount { get; }
        // PORTED_RVA: 0x52979a0
        public IReward StartButtonReward { get; }
        // PORTED_RVA: 0x52979a8
        public IRequirement AliveRequirement { get; }
        // PORTED_RVA: 0x52979b0
        public IRequirement StartButtonRequirement { get; }
        // PORTED_RVA: 0x52979b8
        public string MainIcon { get; }
        // PORTED_RVA: 0x52979c0
        public string NameTerm { get; }
        // PORTED_RVA: 0x52979c8
        public string DeadTerm { get; }
        // PORTED_RVA: 0x52979d0
        public string StartButtonTerm { get; }

        // PORTED_RVA: 0x5297434
        public CalendarBossTabDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            IList<IDictionary<string, object>> nodeList = descrNode.GetNodeList("vulnerabilities");
            _vulnerabilities = new CalendarVulnerabilityDescription[nodeList.Count];
            for (int i = 0; i < nodeList.Count; i++)
            {
                _vulnerabilities[i] = new CalendarVulnerabilityDescription(nodeList[i]);
            }

            LvlAmount = BuildTypedDescription<IAmount>(descrNode.GetValue("lvl_amount", 0));
            MainIcon = descrNode.GetString("main_sprite", "");
            NameTerm = descrNode.GetString("name_term", "");
            DeadTerm = descrNode.GetString("dead_term", "");
            StartButtonTerm = descrNode.GetString("start_button_term", "");
            StartButtonReward = BuildTypedDescription<IReward>(descrNode.TryGetNode("start_button_reward"));
            AliveRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("alive_requirement"));
            StartButtonRequirement = BuildTypedDescription<IRequirement>(descrNode.TryGetNode("start_button_requirement"));
        }
    }
}
