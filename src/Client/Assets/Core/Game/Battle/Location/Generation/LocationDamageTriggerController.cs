// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LocationDamageTriggerController
using Assets.Core.Models.Characters;
using Assets.Core.Models.ElementalDamageRules;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class LocationDamageTriggerController : global::Assets.Core.Game.Battle.Location.Generation.LocationTriggerController
    {
        // PORTED_RVA: 0x4ad044c
        protected override void TriggerEnter(global::Assets.Core.Game.Battle.Target.DoorTriggerController controller)
        {
            Damage(controller);
        }

        // PORTED_RVA: 0x4ad0450
        protected void Damage(global::Assets.Core.Game.Battle.Target.DoorTriggerController controller)
        {
            CharacterModel model = controller.CharacterController.Model;
            if (!model.IsDead)
            {
                if (!string.IsNullOrEmpty(View.ActivationSound))
                {
                    GameManager.SoundManager.PlaySound(View.ActivationSound, Container.Transform);
                }
                model.Hit(View.Damage, CachedTransform.position, BaseElementalAttackDescription.Instance, null, 0, null, HitSource.Trap, false, null, View.Id, null);
            }
        }

        // PORTED_RVA: 0x4ad05f0
        protected override void TriggerExit(global::Assets.Core.Game.Battle.Target.DoorTriggerController controller)
        {
        }

        // PORTED_RVA: 0x4ad05f4
        public LocationDamageTriggerController()
        {
        }
    }
}
