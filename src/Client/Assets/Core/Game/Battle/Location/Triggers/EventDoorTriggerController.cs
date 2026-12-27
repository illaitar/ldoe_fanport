// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.EventDoorTriggerController
namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class EventDoorTriggerController : BunkerDoorTriggerController
    {
        // PORTED_RVA: 0x4ac1ad4
        public override void Open()
        {
            Container.Animator.SetTrigger("open");
            base.Open();
        }

        // PORTED_RVA: 0x4ac1b38
        public override void PlaySoundOpen()
        {
            Manager.SoundManager.PlaySound("sounds_other_metall_door_break");
        }

        // PORTED_RVA: 0x4ac1b94
        public EventDoorTriggerController()
        {
        }
    }
}
