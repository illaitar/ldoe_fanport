// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Labels.EmptyLabel
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Labels
{
    public class EmptyLabel : ILabel
    {
        public static EmptyLabel Instance;

        // PORTED_RVA: 0x467068c
        static EmptyLabel()
        {
            Instance = new EmptyLabel();
        }

        // PORTED_RVA: 0x4670684
        public EmptyLabel()
        {
        }

        // PORTED_RVA: 0x467066c
        public string GetLabel(IEntity entity, IArguments arguments = default)
        {
            return string.Empty;
        }
    }
}
