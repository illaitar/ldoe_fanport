// PORTED_CLASS: Assets.Core.Game.Dialogs.Mercenaries.Descriptions.NewMercenariesDescription
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.Mercenaries.Descriptions
{
    public class NewMercenariesDescription : Description
    {
        public Descriptions<NewMercenaryDescription> Mercenaries { get; }
        public Descriptions<NewMercenaryContractDescription> Contracts { get; }
        public Descriptions<NewMercenaryBuffDescription> Buffs { get; }
        public Descriptions<NewMercenaryTokenDescription> Tokens { get; }
        public Descriptions<NewMercenaryFractionDescription> Fractions { get; }
        public Descriptions<StatViewDescription> StatViewDescriptions { get; }
        public Descriptions<NewMercenaryRoleDescription> Roles { get; }
        public Descriptions<NewMercenaryTransportDescription> Transports { get; }
        public Descriptions<IItemTooltipDescription> ThreatDescriptions { get; }
        public Descriptions<IItemTooltipDescription> ExpeditionObjectsDescriptions { get; }
        public int HoldAddTokensCount { get; }

        // PORTED_RVA: 0x4fc7dec
        public NewMercenariesDescription(IDictionary<string, object> descrNode)
            : base("new_mercenaries", descrNode)
        {
            Mercenaries = CreateDescriptions<NewMercenaryDescription>(descrNode.GetNode("mercenaries"));
            Contracts = CreateDescriptions<NewMercenaryContractDescription>(descrNode.GetNode("contracts"));
            Buffs = CreateDescriptions<NewMercenaryBuffDescription>(descrNode.GetNode("buffs"));
            Tokens = CreateDescriptions<NewMercenaryTokenDescription>(descrNode.GetNode("tokens"));
            Fractions = CreateDescriptions<NewMercenaryFractionDescription>(descrNode.GetNode("fractions"));
            StatViewDescriptions = CreateDescriptions<StatViewDescription>(descrNode.GetNode("stats_view_description"));
            Roles = CreateDescriptions<NewMercenaryRoleDescription>(descrNode.GetNode("roles"));
            Transports = CreateDescriptions<NewMercenaryTransportDescription>(descrNode.GetNode("transports"));
            HoldAddTokensCount = descrNode.GetInt("hold_add_tokens_count", 0);
            ThreatDescriptions = CreateDescriptions<IItemTooltipDescription>(descrNode.GetNode("threats"));
            ExpeditionObjectsDescriptions = CreateDescriptions<IItemTooltipDescription>(descrNode.GetNode("expedition_objects"));
        }
    }
}
