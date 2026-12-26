// PORTED_CLASS: Assets.Core.Models.LocationEventAction.RemoveDynamicLoadedObjectsEventActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Models.LocationEventAction
{
    public class RemoveDynamicLoadedObjectsEventActionDescription : AsyncLocationEventActionDescription
    {
        private readonly string _addressablesLink;
        private readonly int _decorationsPerFrame;

        // PORTED_RVA: 0x5cdffc8
        public RemoveDynamicLoadedObjectsEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _addressablesLink = descrNode.GetString("addressables_link", "");
            _decorationsPerFrame = descrNode.GetInt("decorations_per_frame", 10);
        }

        // PORTED_RVA: 0x5ce008c
        protected override IAwaiter<Unit> OnAsyncMake(IEntity player, IEntity location, IArguments arguments)
        {
            return ((LocationModel)location).DynamicLoadingObjectsModel.AsyncRemove(_addressablesLink, _decorationsPerFrame);
        }
    }
}
