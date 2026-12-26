// PORTED_CLASS: Assets.Core.Game.Views.BlockReasons.ViewBlockReasonDescriptionsCollection
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Game.Views.BlockReasons
{
    public class ViewBlockReasonDescriptionsCollection
    {
        private readonly List<IViewBlockReasonDescription> _reasons = new List<IViewBlockReasonDescription>();

        // PORTED_RVA: 0x47fabd4
        public int Count => _reasons.Count;

        // PORTED_RVA: 0x47fac1c
        public ViewBlockReasonDescriptionsCollection(IEnumerable<IDictionary<string, object>> reasons)
        {
            foreach (IDictionary<string, object> node in reasons)
            {
                _reasons.Add(FactoryManager.Factory.Build<IViewBlockReasonDescription>(node.GetString("type", string.Empty), new object[] { node }));
            }
        }

        // PORTED_RVA: 0x47fb0c4
        public string GetReasonDescriptionLocalized(Player player)
        {
            Arguments args = new Arguments();
            args.AddEntity("player", player);
            args.AddEntity("character", player.Character);
            IViewBlockReasonDescription best = null;
            foreach (IViewBlockReasonDescription reason in _reasons)
            {
                if (!reason.Check(player, args) && (best == null || reason.Priority > best.Priority))
                {
                    best = reason;
                }
            }

            return best == null ? string.Empty : best.GetReasonDescriptionLocalized(player, args);
        }
    }
}
