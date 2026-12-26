// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.RobodogInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Pets;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class RobodogInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly bool _onlyActive;

        // PORTED_RVA: 0x474857c
        public RobodogInventoriesGetter(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
            _onlyActive = descrNode.GetBool("only_active", false);
        }

        // PORTED_RVA: 0x474860c
        // PORTED_RVA: 0x47486e0
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            RobodogModel robodogModel = entity.Context.Player.RobodogModel;
            if (_onlyActive && !robodogModel.IsActive)
            {
                yield break;
            }
            CharacterModel characterModel = robodogModel.CharacterModel ?? robodogModel.EnsureDockedCharacterModel();
            if (characterModel != null)
            {
                yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.Character, characterModel.Inventories, entity.Context.Player);
            }
        }
    }
}
