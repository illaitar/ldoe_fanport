// PORTED_CLASS: Assets.Core.Manager.LocalCommands.PerksActionRefreshLocalCommand
using System.Collections.Generic;
using Assets.Core.Models.Entity;

namespace Assets.Core.Manager.LocalCommands
{
    public class PerksActionRefreshLocalCommand : ActionLocalCommand
    {
        // PORTED_RVA: 0x585d654
        public override string Type => "perks_refresh_local_command";

        // PORTED_RVA: 0x585d694
        public PerksActionRefreshLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
        }

        // PORTED_RVA: 0x585d698
        public PerksActionRefreshLocalCommand(IEntity entity, string actionDescriptionId) : base(entity, actionDescriptionId)
        {
        }

        // PORTED_RVA: 0x585d6c4
        protected override void OnExecute()
        {
            Entity.Context.Player.Perks.RestoreLastRandomPerks();
            Entity.Context.Player.Perks.SetNextRandomPerks();
        }
    }
}
