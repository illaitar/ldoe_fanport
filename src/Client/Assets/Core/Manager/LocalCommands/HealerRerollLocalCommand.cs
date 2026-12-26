// PORTED_CLASS: Assets.Core.Manager.LocalCommands.HealerRerollLocalCommand
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Entity;

namespace Assets.Core.Manager.LocalCommands
{
    public class HealerRerollLocalCommand : ClientLocalCommand
    {
        // PORTED_RVA: 0x585c61c
        public override string Type => "healer_reroll_local_command";

        // PORTED_RVA: 0x585c65c
        public HealerRerollLocalCommand(GameManager manager, IDictionary<string, object> initNode) : base(manager, initNode)
        {
        }

        // PORTED_RVA: 0x585c660
        public HealerRerollLocalCommand(IEntity entity, IClientCommand clientCommand) : base(entity, clientCommand)
        {
        }

        // PORTED_RVA: 0x585c68c
        protected override void OnExecute()
        {
            Entity.Context.Player.PlayerHealerModel.Reroll();
        }

        // PORTED_RVA: 0x585c7b4
        protected override void OnSerialize(ISerializeWriter writer)
        {
            base.OnSerialize(writer);
        }
    }
}
