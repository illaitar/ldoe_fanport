// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.DogsInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Pets;
using Core.Models.Typed;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class DogsInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        // PORTED_RVA: 0x47438f4
        public DogsInventoriesGetter(IDictionary<string, object> descrNode)
            : base("", descrNode)
        {
        }

        // PORTED_RVA: 0x4743950
        // PORTED_RVA: 0x4743a20
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            if (entity.Context.Player.DogsModel.DogCharacterInfos.Count < 1)
            {
                yield break;
            }
            foreach (DogCharacterInfo dogInfo in entity.Context.Player.DogsModel.DogCharacterInfos.Values)
            {
                yield return CommonInventoriesContext.BuildSimpleInventoriesContext(InventoriesContextTypes.Character, dogInfo.CharacterModel.Inventories, entity.Context.Player);
            }
        }
    }
}
