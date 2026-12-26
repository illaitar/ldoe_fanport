// PORTED_CLASS: Assets.Core.Models.Characters.Views.CharacterView
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Assets.Core.Models.Characters.Levels.Views;
using Extensions;

namespace Assets.Core.Models.Characters.Views
{
    public class CharacterView
    {
        // PORTED_RVA: 0x5e4f080
        // PORTED_RVA: 0x5e4f088
        public string Id { get; private set; }

        // PORTED_RVA: 0x5e4f090
        // PORTED_RVA: 0x5e4f098
        public string Prefab { get; private set; }

        // PORTED_RVA: 0x5e4f0a0
        // PORTED_RVA: 0x5e4f0a8
        public string Name { get; private set; }

        // PORTED_RVA: 0x5e4f0b0
        // PORTED_RVA: 0x5e4f0b8
        public string Description { get; private set; }

        // PORTED_RVA: 0x5e4f0c0
        // PORTED_RVA: 0x5e4f0c8
        public string HeroClass { get; private set; }

        // PORTED_RVA: 0x5e4f0d0
        // PORTED_RVA: 0x5e4f0d8
        public string Image { get; private set; }

        // PORTED_RVA: 0x5e4f0e0
        // PORTED_RVA: 0x5e4f0e8
        public string HeroClassIcon { get; private set; }

        // PORTED_RVA: 0x5e4f0f0
        // PORTED_RVA: 0x5e4f0f8
        public string AutoAttackSkillId { get; private set; }

        // PORTED_RVA: 0x5e4f100
        // PORTED_RVA: 0x5e4f108
        public List<string> Skills { get; private set; }

        // PORTED_RVA: 0x5e4f110
        // PORTED_RVA: 0x5e4f118
        public string WinSound { get; private set; }

        // PORTED_RVA: 0x5e4f120
        // PORTED_RVA: 0x5e4f128
        public string ShopSound { get; private set; }

        // PORTED_RVA: 0x5e4f130
        // PORTED_RVA: 0x5e4f138
        public string DeathSound { get; private set; }

        // PORTED_RVA: 0x5e4f140
        // PORTED_RVA: 0x5e4f148
        public string BellSound { get; private set; }

        // PORTED_RVA: 0x5e4f150
        // PORTED_RVA: 0x5e4f158
        public CharacterLevelViews Levels { get; private set; }

        // PORTED_RVA: 0x5e4f160
        public CharacterView(string id, IDictionary<string, object> descrNode)
        {
            Id = id;
            Levels = new CharacterLevelViews(descrNode.GetNode("levels"));
            Prefab = descrNode.GetString("prefab", string.Empty);
            HeroClass = descrNode.GetString("hero_class", string.Empty);
            Image = descrNode.GetString("image", string.Empty);
            HeroClassIcon = descrNode.GetString("class_icon", string.Empty);
            Name = descrNode.GetString("name", string.Empty);
            Description = descrNode.GetString("description", string.Empty);
            AutoAttackSkillId = descrNode.GetString("auto_attack_id", string.Empty);
            Skills = descrNode.GetStringList("skill_id");
            WinSound = descrNode.GetString("win_sound", string.Empty);
            ShopSound = descrNode.GetString("shop_sound", string.Empty);
            DeathSound = descrNode.GetString("death_sound", string.Empty);
            BellSound = descrNode.GetString("bell_sound", string.Empty);
        }
    }
}
