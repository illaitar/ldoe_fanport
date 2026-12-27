// PORTED_CLASS: Assets.Core.Game.Dialogs.TransportHubTerminal.TransportHubDialogDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using System.Linq;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Extensions;

namespace Assets.Core.Game.Dialogs.TransportHubTerminal
{
    public class TransportHubDialogDescription : Description
    {
        // PORTED_RVA: 0x4dd07e8
        public string HeaderName { get; }

        // PORTED_RVA: 0x4dd07f0
        public TransportHubMapDescription Map { get; }

        // PORTED_RVA: 0x4dd07f8
        private IList<TransportHubChestDescription> Chests { get; }

        // PORTED_RVA: 0x4dd0800
        public TransportHubDialogDescription(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            HeaderName = descrNode.GetString("header_name", string.Empty);
            Map = new TransportHubMapDescription(descrNode.GetNode("map"));
            Chests = CreateDescriptionList<TransportHubChestDescription>(descrNode.GetNodeList("chests"));
        }

        // PORTED_RVA: 0x4dd0a7c
        // PORTED_RVA: 0x4dd0b64
        // PORTED_RVA: 0x4dd0b6c
        public IEnumerable<TransportHubChestDescription> GetActiveChests(GameManager manager)
        {
            return Chests.Where(chest => chest.ActiveRequirement.Check(manager.Player, manager.EntityContext.Arguments));
        }
    }
}
