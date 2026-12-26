// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.WeaponPerkLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class WeaponPerkLocationActionViewDescription : WeaponAttackLocationActionViewDescription
    {
        // PORTED_RVA: 0x466f470
        public int SpecialIndex { get; }

        // PORTED_RVA: 0x466f478
        public bool RunWeaponAnimation { get; }

        // PORTED_RVA: 0x466f480
        public string WeaponAnimationTrigger { get; }

        // PORTED_RVA: 0x466f488
        public bool UseIK { get; }

        // PORTED_RVA: 0x466f490
        public bool PlayPerkSfx { get; }

        // PORTED_RVA: 0x466f498
        public bool PlaySound { get; }

        // PORTED_RVA: 0x466f4a0
        public string Sound { get; }

        // PORTED_RVA: 0x466d3bc
        public WeaponPerkLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            SpecialIndex = descrNode.GetInt("special_index", 0);
            RunWeaponAnimation = descrNode.GetBool("run_weapon_animation");
            WeaponAnimationTrigger = descrNode.GetString("weapon_animation_trigger", string.Empty);
            UseIK = descrNode.GetBool("use_ik");
            PlayPerkSfx = descrNode.GetBool("play_perk_sfx");
            PlaySound = descrNode.GetBool("play_sound");
            Sound = descrNode.GetString("sound", string.Empty);
        }
    }
}
