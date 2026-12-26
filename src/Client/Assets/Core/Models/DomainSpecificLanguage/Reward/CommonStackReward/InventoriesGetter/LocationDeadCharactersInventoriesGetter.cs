// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter.LocationDeadCharactersInventoriesGetter
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Description;
using Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesContext;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Identified;
using Assets.Core.Models.Users;
using Core.Models.Typed;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.Reward.CommonStackReward.InventoriesGetter
{
    public class LocationDeadCharactersInventoriesGetter : TypedDescription, IInventoriesGetter, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly string _location;

        // PORTED_RVA: 0x47456f8
        public LocationDeadCharactersInventoriesGetter(IDictionary<string, object> descrNode)
            : base(string.Empty, descrNode)
        {
            _location = descrNode.GetString("location", "");
        }

        // PORTED_RVA: 0x474579c
        // PORTED_RVA: 0x4745888
        public IEnumerable<CommonInventoriesContext> GetInventories(IEntity entity)
        {
            if (!entity.Context.GlobalMap.TryGetLocation(_location, out LocationModel location))
            {
                yield break;
            }
            foreach (CharacterModel character in location.Characters)
            {
                if (character.IsDead)
                {
                    yield return CommonInventoriesContext.BuildEntityInventoriesContext(character.Inventories, character);
                }
            }
        }
    }
}
