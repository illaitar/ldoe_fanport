// PORTED_CLASS: Assets.Core.Models.Users.LocationObjectChecker.TransportToCharacterPushChecker
using System.Collections.Generic;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.Reasoner;

namespace Assets.Core.Models.Users.LocationObjectChecker
{
    public class TransportToCharacterPushChecker : LocationObjectCheckerBase
    {
        // PORTED_RVA: 0x6069708
        public TransportToCharacterPushChecker(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
        }

        // PORTED_RVA: 0x606970c
        protected override bool OnCheck(BattleContext context, ILocationObject owner, ILocationObject target, IReasoner reasoner)
        {
            if (owner is TransportModel && target is CharacterModel characterModel)
            {
                if (!characterModel.GetProperty<States.States>("states")["stun"].Activated)
                {
                    return !characterModel.AvatarDescription.Tags.Contains("stun_resist");
                }
            }
            return false;
        }
    }
}
