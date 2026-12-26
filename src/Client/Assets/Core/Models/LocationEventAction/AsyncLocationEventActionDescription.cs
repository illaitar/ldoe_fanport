// PORTED_CLASS: Assets.Core.Models.LocationEventAction.AsyncLocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.LocationEventAction
{
    public abstract class AsyncLocationEventActionDescription : LocationEventActionDescription
    {
        // PORTED_RVA: 0x5cdbf38
        protected AsyncLocationEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x5cdbfc8
        protected override void OnMake(IEntity player, IEntity location, IArguments arguments)
        {
            OnAsyncMake(player, location, FillArguments(player, location, arguments));
        }

        // PORTED_RVA: 0x5cdc00c
        public IAwaiter<Unit> AsyncMake(IEntity player, IEntity location, IArguments arguments)
        {
            return OnAsyncMake(player, location, FillArguments(player, location, arguments));
        }

        protected abstract IAwaiter<Unit> OnAsyncMake(IEntity player, IEntity location, IArguments arguments);
    }
}
