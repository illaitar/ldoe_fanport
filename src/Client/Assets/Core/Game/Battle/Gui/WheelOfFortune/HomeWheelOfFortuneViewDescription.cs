// PORTED_CLASS: Assets.Core.Game.Battle.Gui.WheelOfFortune.HomeWheelOfFortuneViewDescription
namespace Assets.Core.Game.Battle.Gui.WheelOfFortune
{
    public sealed class HomeWheelOfFortuneViewDescription : global::Assets.Core.Game.Battle.Gui.WheelOfFortune.WheelOfFortuneViewDescription
    {
        // PORTED_RVA: 0x4c82e68
        public string SpinAttemptsResourceId { get; }

        // PORTED_RVA: 0x4c82e70
        public string StartSpinSoundId { get; }

        // PORTED_RVA: 0x4c82e78
        public HomeWheelOfFortuneViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            SpinAttemptsResourceId = global::Extensions.RawNodeExtension.GetString(descrNode, "spin_attempts_resource_id", "");
            StartSpinSoundId = global::Extensions.RawNodeExtension.GetString(descrNode, "start_spin_sound_id", "");
        }
    }
}
