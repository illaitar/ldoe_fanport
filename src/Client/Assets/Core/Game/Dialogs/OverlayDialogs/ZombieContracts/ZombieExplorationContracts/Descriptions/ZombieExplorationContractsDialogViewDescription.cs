// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts.Descriptions.ZombieExplorationContractsDialogViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieCatchingContracts.Descriptions;
using Extensions;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.ZombieContracts.ZombieExplorationContracts.Descriptions
{
    public class ZombieExplorationContractsDialogViewDescription : ZombieCatchingContractsDialogViewDescription
    {
        // PORTED_RVA: 0x4f249b8
        public string OverPoints { get; }

        // PORTED_RVA: 0x4f21818
        public ZombieExplorationContractsDialogViewDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            OverPoints = descrNode.GetString("over_points", string.Empty);
        }
    }
}
