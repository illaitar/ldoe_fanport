// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.TransitionParameter`1
namespace Assets.Core.Game.Battle.Location.SunLight.CameraTransitions
{
    public abstract class TransitionParameter<T> where T : struct
    {
        protected readonly T _source;
        protected readonly T _destination;
        protected T _current;
        protected float _elapsedTime;

        // PORTED_RVA: 0x7c6c000
        protected TransitionParameter(T source, T destination)
        {
            _source = source;
            _destination = destination;
            _current = source;
            _elapsedTime = 0f;
        }

        public abstract global::System.ValueTuple<bool, T> ConstantSpeedUpdate(float deltaTime, float speed);
        public abstract global::System.ValueTuple<bool, T> ConstantTimeUpdate(float deltaTime, float duration);
        public abstract bool IsDestinationReached();
    }
}
