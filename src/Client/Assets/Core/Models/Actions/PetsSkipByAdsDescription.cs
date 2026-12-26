// PORTED_CLASS: Assets.Core.Models.Actions.PetsSkipByAdsDescription
using System.Collections.Generic;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class PetsSkipByAdsDescription : AdsActionDescription
    {
        // PORTED_RVA: 0x5f69470
        public PetsSkipByAdsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f69474
        // PORTED_RVA: 0x5f69574
        // PORTED_RVA: 0x5f69bec
        protected override async IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            string workbenchId = arguments?.GetString("sublabel");
            int inventoryIndex = (int)(arguments?.GetLong("inventory_index") ?? 0L);
            int inventoryCell = (int)(arguments?.GetLong("inventory_cell") ?? 0L);
            PetsActionSkipLocalCommand command = new PetsActionSkipLocalCommand(entity, Id, workbenchId, inventoryIndex, inventoryCell);
            await entity.Context.LocalCommandController.AddAction(command);
            return command;
        }
    }
}
