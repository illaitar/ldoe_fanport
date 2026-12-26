// PORTED_CLASS: Assets.Core.Game.Battle.Location.Bunker.Traps.TypedTrapControllerBase`1
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Traps;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Battle.Location.Bunker.Traps
{
    public abstract class TypedTrapControllerBase<TDescription> : TrapController where TDescription : TrapDescription
    {
        protected TDescription Description;

        // PORTED_RVA: 0x7cb3f8c
        public override void Init(GameManager manager, BattleController battleController, LocationModel location, TrapDescription trapDescription, string requirementId)
        {
            base.Init(manager, battleController, location, trapDescription, requirementId);
            Description = (TDescription)trapDescription;
        }

        // PORTED_RVA: 0x7cb4060
        protected bool CheckOnTrigger(DoorTriggerController controller)
        {
            return Inited && controller != null && Description.TargetEnterRequirement.Check(controller.CharacterModel);
        }

        // PORTED_RVA: 0x7cb416c
        protected TypedTrapControllerBase()
        {
        }
    }
}
