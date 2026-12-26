// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.MaxFurnitureFromArgumentsAmount
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class MaxFurnitureFromArgumentsAmount : Amount
    {
        // PORTED_RVA: 0x47d9a28
        public MaxFurnitureFromArgumentsAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
        }

        // PORTED_RVA: 0x47d9a30
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            string buildingId = arguments?.GetString("building_id", string.Empty);
            if (string.IsNullOrEmpty(buildingId))
            {
                return 1.0;
            }

            return entity.Context.References.BuilderFurnitures[buildingId].MaxAmount.Generate(entity, arguments);
        }
    }
}
