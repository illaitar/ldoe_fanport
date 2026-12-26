// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.CameraTransitionsController
namespace Assets.Core.Game.Battle.Location.SunLight.CameraTransitions
{
    public sealed class CameraTransitionsController
    {
        private global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.CameraTransition _activeTransition;

        // PORTED_RVA: 0x4b91c9c
        // PORTED_RVA: 0x4b91d38
        public event global::System.Action TransitionRun = delegate { };

        // PORTED_RVA: 0x4b91dd4
        // PORTED_RVA: 0x4b91e70
        public event global::System.Action TransitionBreak = delegate { };

        public bool HasActiveTransition
        {
            // PORTED_RVA: 0x4b91f0c
            get => !ReferenceEquals(_activeTransition, null);
        }

        // PORTED_RVA: 0x4b91f1c
        public void RunTransition(global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.CameraTransition transition)
        {
            if (_activeTransition != transition)
            {
                BreakActiveTransition();
            }
            _activeTransition = transition;
            _activeTransition.Run();
            TransitionRun();
        }

        // PORTED_RVA: 0x4b92034
        public global::System.ValueTuple<global::UnityEngine.Vector3, float> UpdateActiveTransition()
        {
            if (ReferenceEquals(_activeTransition, null))
            {
                return new global::System.ValueTuple<global::UnityEngine.Vector3, float>(global::UnityEngine.Vector3.zero, 0f);
            }
            global::System.ValueTuple<global::UnityEngine.Vector3, float> result = _activeTransition.Update();
            if (!_activeTransition.Running)
            {
                _activeTransition = null;
                TransitionBreak();
            }
            return result;
        }

        // PORTED_RVA: 0x4b91fd4
        public void BreakActiveTransition()
        {
            if (ReferenceEquals(_activeTransition, null))
            {
                return;
            }
            _activeTransition.Break();
            _activeTransition = null;
            TransitionBreak();
        }

        // PORTED_RVA: 0x4b92158
        public CameraTransitionsController()
        {
        }
    }
}
