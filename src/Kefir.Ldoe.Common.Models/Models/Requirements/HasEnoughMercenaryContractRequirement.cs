// PORTED_CLASS: Models.Requirements.HasEnoughMercenaryContractRequirement
using System;
using System.Linq;
using Framework.Legacy.Core.DescriptionReader;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Model.HybridStorageModel;
using Models.Model.Mercenaries;
using Models.Model.Mercenaries.Mercenary;
using Models.Model.Mercenaries.MercenaryContract;
using Models.Rewards;

namespace Models.Requirements
{
    public class HasEnoughMercenaryContractRequirement : SyncRequirement
    {
        // PORTED_RVA: 0x8af78cc
        public string MercenaryId { get; }

        // PORTED_RVA: 0x8ad40b4
        public HasEnoughMercenaryContractRequirement(IDescriptionReader reader)
            : base(reader)
        {
            MercenaryId = reader.GetNode("mercenary").AsString();
        }

        // PORTED_RVA: 0x8af78d4
        public override bool Check(IEntityContext context)
        {
            (_, Mercenaries mercenaries) = context.Entity.Get<HybridStorageModel>("hybrid_storage").GetProperty<Mercenaries>("mercenaries");
            IEither<IValue, IMercenary> mercenary = mercenaries.GetMercenary(MercenaryId);
            IEither<IValue, IMercenaryContract> contract = mercenaries.GetContract(MercenaryId);
            if (mercenary.IsLeft || contract.IsLeft)
            {
                return false;
            }
            return contract.AsRight.Amount >= GetTotalContractAmountForRemainingGrades(mercenary.AsRight);
        }

        // PORTED_RVA: 0x8af7cd0
        // PORTED_RVA: 0x8af7fac
        // PORTED_RVA: 0x8af8014
        // PORTED_RVA: 0x8af801c
        private static int GetTotalContractAmountForRemainingGrades(IMercenary mercenary)
        {
            int gradeValue = mercenary.Grade.Value;
            int count = Math.Max(mercenary.Description.Grades.Length - gradeValue - 1, 0);
            return mercenary.Description.Grades.Skip(gradeValue).Take(count).Sum(grade => grade.ContractsAmount);
        }
    }
}
