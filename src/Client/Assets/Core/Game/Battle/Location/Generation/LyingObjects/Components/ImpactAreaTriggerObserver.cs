// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components.ImpactAreaTriggerObserver
namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components
{
    public class ImpactAreaTriggerObserver : global::UnityEngine.MonoBehaviour
    {
        // PORTED_RVA: 0x4b0d788
        // PORTED_RVA: 0x4b0da48
        public event global::System.Action<global::Assets.Core.Models.Characters.CharacterModel> CharacterEntered;

        // PORTED_RVA: 0x4b0d838
        // PORTED_RVA: 0x4b0daf8
        public event global::System.Action<global::Assets.Core.Models.Characters.CharacterModel> CharacterExited;

        // PORTED_RVA: 0x4b0e254
        private void OnTriggerEnter(global::UnityEngine.Collider other)
        {
            global::Assets.Core.Game.Battle.Target.DoorTriggerController component = other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
            if (component != null && component.CharacterModel != null)
            {
                CharacterEntered?.Invoke(component.CharacterModel);
            }
        }

        // PORTED_RVA: 0x4b0e318
        private void OnTriggerExit(global::UnityEngine.Collider other)
        {
            global::Assets.Core.Game.Battle.Target.DoorTriggerController component = other.GetComponent<global::Assets.Core.Game.Battle.Target.DoorTriggerController>();
            if (component != null && component.CharacterModel != null)
            {
                CharacterExited?.Invoke(component.CharacterModel);
            }
        }

        // PORTED_RVA: 0x4b0e3dc
        public ImpactAreaTriggerObserver()
        {
        }
    }
}
