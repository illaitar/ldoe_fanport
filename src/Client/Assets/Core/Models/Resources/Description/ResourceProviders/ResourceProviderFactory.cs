// PORTED_CLASS: Assets.Core.Models.Resources.Description.ResourceProviders.ResourceProviderFactory
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.Resources.Description.ResourceProviders
{
    public sealed class ResourceProviderFactory : Factory.Factory
    {
        // PORTED_RVA: 0x5c40da0
        public override object Build(params object[] arguments)
        {
            object arg = arguments[0];
            if (arg is string || arg is StringValueCustom)
            {
                Dictionary<string, object> descrNode = new Dictionary<string, object>();
                descrNode.Add("resource", arg.ToString());
                return new PlayerResourceProviderDescription(descrNode);
            }

            string type = arg.AsNode().GetString("type", "");
            return Build(type, arguments);
        }

        // PORTED_RVA: 0x5c40f64
        public ResourceProviderFactory()
        {
        }
    }
}
