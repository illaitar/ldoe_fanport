// PORTED_CLASS: Assets.Core.Models.LocationEventAction.LocationEventActionDescription
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.LocationEventAction
{
    public abstract class LocationEventActionDescription : ILocationEventActionDescription, ITyped
    {
        private readonly string _type;

        // PORTED_RVA: 0x5cde770
        public string Type => _type;

        // PORTED_RVA: 0x5cdbf3c
        protected LocationEventActionDescription(IDictionary<string, object> descrNode)
        {
            _type = descrNode.GetString("type", "");
        }

        // PORTED_RVA: 0x5cde778
        public void Make(IEntity player, IEntity location, IArguments arguments = null)
        {
            OnMake(player, location, FillArguments(player, location, arguments));
        }

        // PORTED_RVA: 0x5cde7bc
        protected virtual IArguments FillArguments(IEntity player, IEntity location, IArguments arguments)
        {
            if (arguments == null)
            {
                arguments = new global::Assets.Core.Models.Arguments.Arguments();
            }
            arguments.Set("player", player);
            arguments.Set("location", location);
            return arguments;
        }

        protected abstract void OnMake(IEntity player, IEntity location, IArguments arguments);
    }
}
