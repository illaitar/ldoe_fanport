// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.RequirementSimpleBunkerTriggerController
using Assets.Core.Models.Characters;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class RequirementSimpleBunkerTriggerController : SimpleBunkerTriggerController
    {
        // PORTED_RVA: 0x4ac246c
        public override bool CheckUse(CharacterModel model = default)
        {
            return Requirement.Check(Location) && !Location.CheckTrigger(Trigger);
        }

        // PORTED_RVA: 0x4ac2544
        public RequirementSimpleBunkerTriggerController()
        {
        }
    }
}
