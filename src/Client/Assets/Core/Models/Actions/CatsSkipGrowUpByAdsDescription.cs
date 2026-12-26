// PORTED_CLASS: Assets.Core.Models.Actions.CatsSkipGrowUpByAdsDescription
using System.Collections.Generic;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;

namespace Assets.Core.Models.Actions
{
    public class CatsSkipGrowUpByAdsDescription : AdsActionDescription
    {
        // PORTED_RVA: 0x5f67cd0
        public CatsSkipGrowUpByAdsDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x5f67cd4
        // PORTED_RVA: 0x5f67dd4
        // PORTED_RVA: 0x5f68300
        protected override async IAwaiter<ILocalCommand> OnBeforePay(IEntity entity, IArguments arguments)
        {
            int catIndex = (int)(arguments?.GetLong("cat_index") ?? -1L);
            CatsActionSkipGrowUpLocalCommand command = new CatsActionSkipGrowUpLocalCommand(entity, Id, catIndex);
            await entity.Context.LocalCommandController.AddAction(command);
            return command;
        }
    }
}
