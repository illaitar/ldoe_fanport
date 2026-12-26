// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.PrimitiveBuildingGradeAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class PrimitiveBuildingGradeAmount : Amount
    {
        private readonly string _building;

        // PORTED_RVA: 0x47e1ef4
        public PrimitiveBuildingGradeAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _building = descrNode.GetString("building", string.Empty);
        }

        // PORTED_RVA: 0x47e1f84
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            return entity.Context.SyncModels.UserEntities.UserEntity.PrimitiveBuilderModel.GetPrebuiltBuilding(_building).Grade;
        }
    }
}
