// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.SoundComponentController
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class SoundComponentController : global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.LocationObjectModelComponentController<global::Assets.Core.Models.Users.ObjectComponents.SoundObjectComponentDescription>
    {
        private global::Assets.Core.Manager.Audio.ISoundUnit _sound;

        // PORTED_RVA: 0x4b1d998
        public SoundComponentController(global::Assets.Core.Models.Users.LocationObject.BattleContext context, global::Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.ILocationObjectContainer container, global::Assets.Core.Models.Users.LocationObject.LocationObjectModel locationObject, global::Assets.Core.Models.Users.ObjectComponents.SoundObjectComponentDescription componentDescription)
            : base(context, container, locationObject, componentDescription)
        {
        }

        // PORTED_RVA: 0x4b1da10
        protected override void OnInit()
        {
            global::UnityEngine.MonoBehaviour monoBehaviour = (global::UnityEngine.MonoBehaviour)_locationObjectContainer;
            _sound = global::Assets.Core.Manager.GameManager.Instance.SoundManager.PlaySound(ComponentDescription.Sound, monoBehaviour.transform, true, 0.1f);
        }

        // PORTED_RVA: 0x4b1db20
        protected override void OnDispose()
        {
            _sound?.Stop();
        }
    }
}
