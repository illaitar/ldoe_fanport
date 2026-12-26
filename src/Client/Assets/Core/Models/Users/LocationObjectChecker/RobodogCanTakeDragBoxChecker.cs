// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.RobodogCanTakeDragBoxChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;
using Extensions;
using I2.Loc;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class RobodogCanTakeDragBoxChecker : LocationObjectCheckerBase
    {
        private readonly Dictionary<string, string> _exceptions;
        private readonly string _notificationTerm;

        // PORTED_RVA: 0x6064e18
        public RobodogCanTakeDragBoxChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _exceptions = descrNode.GetDictionaryStringString("exceptions");
            _notificationTerm = descrNode.GetString("notification_term", "");
        }

        // PORTED_RVA: 0x6064ee8
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            CharacterModel playerCharacter = context.Player.Character;
            if (playerCharacter != owner || playerCharacter.DragBox.IsEmpty())
            {
                return true;
            }
            CharacterModel robodogCharacter = context.Player.RobodogModel.CharacterModel;
            if (robodogCharacter == null)
            {
                return true;
            }
            IInventoryStack failedStack = null;
            foreach (IInventoryStack stack in playerCharacter.DragBox.Stacks)
            {
                if (!_exceptions.ContainsKey(stack.Id) && robodogCharacter.DragBox.CanPlace(stack))
                {
                    return true;
                }
                if (failedStack == null)
                {
                    failedStack = stack;
                }
            }
            string term = _exceptions.TryGetValue(failedStack.Id, out string exceptionTerm) ? exceptionTerm : _notificationTerm;
            if (!string.IsNullOrEmpty(term))
            {
                AddSimpleNotificationToReasoner(reasoner, LocalizationManager.GetTermTranslation(term, true, 0, true, false, null, null, true), 1000, "bad");
            }
            return false;
        }
    }
}
