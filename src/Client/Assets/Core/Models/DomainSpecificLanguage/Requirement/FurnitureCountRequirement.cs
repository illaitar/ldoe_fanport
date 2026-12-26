// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Requirement.FurnitureCountRequirement
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Requirement
{
    public class FurnitureCountRequirement : Requirement
    {
        private readonly string _furnitureId;
        private readonly IAmount _amount;

        // PORTED_RVA: 0x475fe18
        public string LocationId { get; }

        // PORTED_RVA: 0x475fe20
        public FurnitureCountRequirement(IDictionary<string, object> descrNode) : base(descrNode)
        {
            _furnitureId = descrNode.GetString("furniture_id", "");
            _amount = FactoryManager.Factory.Build<IAmount>(descrNode.GetValue("amount", 0));
            LocationId = descrNode.GetString("location_id", "home");
        }

        // PORTED_RVA: 0x4760048
        protected override bool OnCheck(IEntity entity, IArguments arguments = null)
        {
            if (!entity.Context.GlobalMap.TryGetLocation(LocationId, out LocationModel location))
            {
                return false;
            }
            int count = location.BuilderModel.Furnitures.CountFurniture(entity.Context.References.BuilderFurnitures[_furnitureId]);
            return count < _amount.Generate(entity, arguments);
        }
    }
}
