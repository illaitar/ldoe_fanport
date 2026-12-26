// PORTED_CLASS: Assets.Core.Models.Builder.Grade.CommunicationGradeDescription
using System.Collections.Generic;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Extensions;

namespace Assets.Core.Models.Builder.Grade
{
    public sealed class CommunicationGradeDescription : GradeDescription
    {
        // PORTED_RVA: 0x5ed9290
        public IAmount Throughput { get; }

        // PORTED_RVA: 0x5ed9298
        public CommunicationGradeDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            Throughput = Description.Description.BuildTypedDescription<IAmount>(descrNode.GetValue("throughput", 0));
        }
    }
}
