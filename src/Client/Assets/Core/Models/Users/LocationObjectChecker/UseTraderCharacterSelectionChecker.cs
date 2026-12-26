// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.UseTraderCharacterSelectionChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Trader;
using Assets.Core.Models.Users.LocationObject;
using Extensions;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class UseTraderCharacterSelectionChecker : UseCharacterSelectionChecker
    {
        private readonly string _traderName;

        // PORTED_RVA: 0x606d2d4
        public UseTraderCharacterSelectionChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _traderName = descrNode.GetString("trader_name", "common");
        }

        // PORTED_RVA: 0x606d370
        protected override bool CheckUse(BattleContext context, ILocationObject owner, ILocationObject target)
        {
            IPlayerTraderModel trader = context.Player.PlayerTraderModels.GetTrader(_traderName);
            CharacterModel character = (CharacterModel)target;
            if (!CheckIsDead(character) && character.AggressionLevel < 4)
            {
                return trader.RecipeDescriptionList != null && trader.RecipeDescriptionList.Count > 0;
            }
            return false;
        }
    }
}
