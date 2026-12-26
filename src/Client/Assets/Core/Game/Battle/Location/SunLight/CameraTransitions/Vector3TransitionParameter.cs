// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.Vector3TransitionParameter
namespace Assets.Core.Game.Battle.Location.SunLight.CameraTransitions
{
    public sealed class Vector3TransitionParameter : global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.TransitionParameter<global::UnityEngine.Vector3>
    {
        // PORTED_RVA: 0x4b914f0
        public Vector3TransitionParameter(global::UnityEngine.Vector3 source, global::UnityEngine.Vector3 destination) : base(source, destination)
        {
        }

        // PORTED_RVA: 0x4b924f8
        public override global::System.ValueTuple<bool, global::UnityEngine.Vector3> ConstantSpeedUpdate(float deltaTime, float speed)
        {
            global::UnityEngine.Vector3 prev = _current;
            _current = global::UnityEngine.Vector3.MoveTowards(_current, _destination, deltaTime * speed);
            return new global::System.ValueTuple<bool, global::UnityEngine.Vector3>(IsDestinationReached(), _current - prev);
        }

        // PORTED_RVA: 0x4b9265c
        public override global::System.ValueTuple<bool, global::UnityEngine.Vector3> ConstantTimeUpdate(float deltaTime, float duration)
        {
            global::UnityEngine.Vector3 prev = _current;
            _elapsedTime += deltaTime;
            _current = global::UnityEngine.Vector3.Lerp(_source, _destination, _elapsedTime / duration);
            return new global::System.ValueTuple<bool, global::UnityEngine.Vector3>(IsDestinationReached(), _current - prev);
        }

        // PORTED_RVA: 0x4b92754
        public override bool IsDestinationReached()
        {
            return (_destination - _current).sqrMagnitude < float.Epsilon;
        }
    }
}
