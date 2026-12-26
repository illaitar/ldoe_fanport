// PORTED_CLASS: Assets.Core.Models.Extensions.RequirementsExtensions
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;

namespace Assets.Core.Models.Extensions
{
    public static class RequirementsExtensions
    {
        // PORTED_RVA: 0x6817fbc
        public static IEnumerable<TRequirement> ExtractRequirement<TRequirement>(this IRequirement requirement) where TRequirement : IRequirement
        {
            if (requirement is TRequirement typedRequirement)
            {
                yield return typedRequirement;
                yield break;
            }

            if (requirement is AndRequirement andRequirement)
            {
                foreach (TRequirement item in andRequirement.Requirements.ExtractMultiRequirement<TRequirement>())
                {
                    yield return item;
                }
            }
            else if (requirement is OrRequirement orRequirement)
            {
                foreach (TRequirement item in orRequirement.Requirements.ExtractMultiRequirement<TRequirement>())
                {
                    yield return item;
                }
            }
            else if (requirement is IWrappedRequirement wrappedRequirement)
            {
                foreach (TRequirement item in wrappedRequirement.GetWrappedRequirement().ExtractRequirement<TRequirement>())
                {
                    yield return item;
                }
            }
        }

        // PORTED_RVA: 0x6817ebc
        private static IEnumerable<TRequirement> ExtractMultiRequirement<TRequirement>(this IEnumerable<IRequirement> requirements) where TRequirement : IRequirement
        {
            foreach (IRequirement requirement in requirements)
            {
                foreach (TRequirement item in requirement.ExtractRequirement<TRequirement>())
                {
                    yield return item;
                }
            }
        }
    }
}
