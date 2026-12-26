// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.FloatTransitionParameter
namespace Assets.Core.Game.Battle.Location.SunLight.CameraTransitions
{
    public sealed class FloatTransitionParameter : global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.TransitionParameter<float>
    {
        // PORTED_RVA: 0x4b9163c
        public FloatTransitionParameter(float source, float destination) : base(source, destination)
        {
        }

        // PORTED_RVA: 0x4b9235c
        public override global::System.ValueTuple<bool, float> ConstantSpeedUpdate(float deltaTime, float speed)
        {
            float prev = _current;
            _current = global::UnityEngine.Mathf.MoveTowards(_current, _destination, deltaTime * speed);
            return new global::System.ValueTuple<bool, float>(IsDestinationReached(), _current - prev);
        }

        // PORTED_RVA: 0x4b92414
        public override global::System.ValueTuple<bool, float> ConstantTimeUpdate(float deltaTime, float duration)
        {
            float prev = _current;
            _elapsedTime += deltaTime;
            _current = global::UnityEngine.Mathf.Lerp(_source, _destination, _elapsedTime / duration);
            return new global::System.ValueTuple<bool, float>(IsDestinationReached(), _current - prev);
        }

        // PORTED_RVA: 0x4b924dc
        public override bool IsDestinationReached()
        {
            return global::UnityEngine.Mathf.Abs(_destination - _current) < 0.01f;
        }
    }
}
