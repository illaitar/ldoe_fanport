// PORTED_CLASS: Client.Models.Resources.Behaviour.VoidStatBehaviourDescription
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Resources;
using Extensions;

namespace Client.Models.Resources.Behaviour
{
    public sealed class VoidStatBehaviourDescription : Description, IStatBehaviourDescription, IDescription, IIdentified
    {
        public static readonly VoidStatBehaviourDescription Instance = new VoidStatBehaviourDescription();

        // PORTED_RVA: 0x4b2d870
        private VoidStatBehaviourDescription()
            : base(string.Empty, EmptyRaw.Default)
        {
        }

        // PORTED_RVA: 0x4b2d91c
        public IStatBehaviour BuildBehaviour(IResource _, IDictionary<string, object> __, IReadOnlyArguments ___)
        {
            return VoidStatBehaviour.Instance;
        }
    }
}
