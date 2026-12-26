// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.DogWithPlayerInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Pets;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class DogWithPlayerInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x4743380
        public DogWithPlayerInventoriesGetter(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
        }

        // PORTED_RVA: 0x47433dc
        // PORTED_RVA: 0x4743494
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            DogsModel dogsModel = entity.Context.Player.DogsModel;
            if (!dogsModel.TryGetPlayerDogOutdoorStack(out PetInventoryStack dogStack))
            {
                yield break;
            }
            if (!dogsModel.DogCharacterInfos.TryGetValue(dogStack.Uid.ToString(), out DogCharacterInfo dogInfo))
            {
                yield break;
            }
            yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.Character, dogInfo.CharacterModel.Inventories, entity.Context.Player);
        }
    }
}
