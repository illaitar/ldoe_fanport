// PORTED_CLASS: Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.EmptyTransitionParameter`1
namespace Assets.Core.Game.Battle.Location.SunLight.CameraTransitions
{
    public sealed class EmptyTransitionParameter<T> : global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.TransitionParameter<T> where T : struct
    {
        // PORTED_RVA: 0x867e7cc
        // PORTED_RVA: 0x867e910
        public static global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.EmptyTransitionParameter<T> Instance { get; } =
            new global::Assets.Core.Game.Battle.Location.SunLight.CameraTransitions.EmptyTransitionParameter<T>();

        // PORTED_RVA: 0x867e848
        private EmptyTransitionParameter() : base(default(T), default(T))
        {
        }

        // PORTED_RVA: 0x867e860
        public override global::System.ValueTuple<bool, T> ConstantSpeedUpdate(float deltaTime, float speed)
        {
            return new global::System.ValueTuple<bool, T>(IsDestinationReached(), default(T));
        }

        // PORTED_RVA: 0x867e8b4
        public override global::System.ValueTuple<bool, T> ConstantTimeUpdate(float deltaTime, float duration)
        {
            return new global::System.ValueTuple<bool, T>(IsDestinationReached(), default(T));
        }

        // PORTED_RVA: 0x867e908
        public override bool IsDestinationReached()
        {
            return true;
        }
    }
}
