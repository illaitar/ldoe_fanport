// PORTED_CLASS: Assets.Core.Game.Battle.Location.Farm.FarmHouseGeneralDoorTriggerController
using Assets.Core.Game.Battle.Location.Triggers;

namespace Assets.Core.Game.Battle.Location.Farm
{
    public class FarmHouseGeneralDoorTriggerController : BunkerDoorTriggerController
    {
        // PORTED_RVA: 0x4b70e18
        public override string ControllerTag => "farm_house_door";

        // PORTED_RVA: 0x4b70e58
        public override void PlaySoundOpen()
        {
            Manager.SoundManager.PlaySound("sounds_builder_door_open");
        }

        // PORTED_RVA: 0x4b70eb4
        public FarmHouseGeneralDoorTriggerController()
        {
        }
    }
}
