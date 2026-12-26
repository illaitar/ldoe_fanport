// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Amount.TurretCharacterEntityAmount
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Amount
{
    public class TurretCharacterEntityAmount : Amount
    {
        private IAmount _amount;

        // PORTED_RVA: 0x47ec1d4
        public TurretCharacterEntityAmount(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            IDictionary<string, object> amountNode = descrNode.GetNode("amount");
            _amount = FactoryManager.Factory.Build<IAmount>(amountNode.GetString("type", string.Empty), amountNode);
        }

        // PORTED_RVA: 0x47ec368
        protected override double OnGenerate(IEntity entity, IArguments arguments = null)
        {
            TurretBuilding building = (TurretBuilding)arguments.GetEntity("building");
            CharacterModel character = ((LocationModel)entity).Characters.GetItem(building.AvatarIndex);
            return _amount.Generate(character, arguments);
        }
    }
}
