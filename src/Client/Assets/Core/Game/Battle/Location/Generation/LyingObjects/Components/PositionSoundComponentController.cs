// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.PositionSoundComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class PositionSoundComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.PositionSoundObjectComponentDescription>
    {
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4b18bd0
        public PositionSoundComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.PositionSoundObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b18c48
        protected override void OnInit()
        {
            _sound = global::Assets.Core.Manager.GameManager.Instance.SoundManager.PlaySound(ComponentDescription.Sound, ComponentDescription.Position, true, 0.1f);
        }

        // PORTED_RVA: 0x4b18cec
        protected override void OnDispose()
        {
            _sound?.Stop();
        }
    }
}
