// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar.ExperienceBarViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Extensions;

namespace Assets.Core.Game.Battle.Gui.MainUI.ExperienceBar
{
    public class ExperienceBarViewDescription
    {
        // PORTED_RVA: 0x4cd919c
        public global::UnityEngine.Color ActiveBoostColor { get; private set; }

        // PORTED_RVA: 0x4cd91b4
        public global::UnityEngine.Color InactiveBoostColor { get; private set; }

        // PORTED_RVA: 0x4cd91cc
        public string BoostString { get; private set; }

        // PORTED_RVA: 0x4cd91dc
        public float AnimationPeriod { get; private set; }

        // PORTED_RVA: 0x4cd91ec
        public float IgnoreBoostLevel { get; private set; }

        // PORTED_RVA: 0x4cd91fc
        public string BaseBoostResource { get; private set; }

        // PORTED_RVA: 0x4cd920c
        public float ExperienceBoostActivationValue { get; private set; }

        // PORTED_RVA: 0x4cd921c
        public ExperienceBarViewDescription(global::System.Collections.Generic.IDictionary<string, object> descrNode)
        {
            ActiveBoostColor = descrNode.GetColor32("active_boost_color", default);
            InactiveBoostColor = descrNode.GetColor32("inactive_boost_color", default);
            BoostString = descrNode.GetString("boost_string", "");
            AnimationPeriod = descrNode.GetFloat("animation_period", 0f);
            IgnoreBoostLevel = descrNode.GetFloat("ignore_boost_level", 0f);
            BaseBoostResource = descrNode.GetString("base_boost_resource", "");
            ExperienceBoostActivationValue = descrNode.GetFloat("experience_boost_activation_value", 0f);
        }
    }
}
