// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition.TargetVisibilityAccordingHidingObjectCondition
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Users;

namespace Assets.Core.Models.DomainSpecificLanguage.Behaviour.NodeCondition
{
    public class TargetVisibilityAccordingHidingObjectCondition : BehaviourNodeCondition<TargetVisibilityAccordingHidingObjectConditionDescription>
    {
        private IArguments _arguments;

        // PORTED_RVA: 0x46ca954
        public override bool Check(Player player, LocationModel location, CharacterModel behaviourOwner)
        {
            CharacterModel target = player.Character;
            _arguments.Set("source", behaviourOwner);
            _arguments.Set("target", target);

            bool isStealth = target.States["player_stealth"].Activated;
            bool isInsideHiding = target.HidingObjectsDataInstance.IsInsideHidingObject();
            int targetMask = target.HidingObjectsDataInstance.Mask;
            int ownerMask = behaviourOwner.HidingObjectsDataInstance.Mask;

            if (!isStealth && !isInsideHiding)
            {
                return _description.StandardRequirement.Check(target, _arguments);
            }

            if (isStealth && !isInsideHiding)
            {
                return _description.StealthRequirement.Check(target, _arguments);
            }

            bool maskMismatch = (ownerMask & targetMask) < 1;
            if (!isStealth && !maskMismatch)
            {
                return _description.StandardRequirement.Check(target, _arguments);
            }

            if (maskMismatch || !isStealth)
            {
                return false;
            }

            return _description.StealthRequirement.Check(target, _arguments);
        }

        // PORTED_RVA: 0x46cade4
        public override void Update(double dt, Player player, LocationModel location, CharacterModel behaviourOwner)
        {
        }

        // PORTED_RVA: 0x46cade8
        public TargetVisibilityAccordingHidingObjectCondition()
        {
            _arguments = new global::Assets.Core.Models.Arguments.Arguments();
        }
    }
}
