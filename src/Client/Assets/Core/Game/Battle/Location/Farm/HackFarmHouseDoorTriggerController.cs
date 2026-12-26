// PORTED_CLASS: Assets.Core.Game.Battle.Location.Farm.HackFarmHouseDoorTriggerController
using Assets.Core.Game.Battle.Location.Triggers;

namespace Assets.Core.Game.Battle.Location.Farm
{
    public class HackFarmHouseDoorTriggerController : HackDoorTriggerController
    {
        // PORTED_RVA: 0x4b70ebc
        public override string ControllerTag => "hack_farm_house_door";

        // PORTED_RVA: 0x4b70efc
        public override void PlaySoundOpen()
        {
            Manager.SoundManager.PlaySound("sounds_destroy_wood_stone_metal");
        }

        // PORTED_RVA: 0x4b70f58
        public HackFarmHouseDoorTriggerController()
        {
        }
    }
}
