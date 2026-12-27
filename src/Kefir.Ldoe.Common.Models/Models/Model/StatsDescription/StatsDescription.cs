// PORTED_CLASS: Models.Model.StatsDescription.StatsDescription
using Framework.Legacy.Core.DescriptionReader;
using Models.Model.Spell;
using Models.Model.SpellFilter;

namespace Models.Model.StatsDescription
{
    public class StatsDescription : IStatsDescription
    {
        private readonly int _armor;
        private readonly int _radArmor;
        private readonly bool _hasSpeedModifier;
        private readonly float _speed;
        private readonly short _accuracyPenalty;
        private readonly short _critChance;
        private readonly short _critChanceFirearm;
        private readonly short _critModifier;
        private readonly short _blockChance;
        private readonly long _blockArmor;
        private readonly short _dodgeChance;
        private readonly short _damageBoost;
        private readonly bool _hasSpells;
        private readonly ISpellDescription _baseSpell;
        private readonly ISpellDescription _firstAdditionalSpell;
        private readonly ISpellDescription _secondAdditionalSpell;
        private readonly ISpellDescription _thirdAdditionalSpell;
        private readonly short _speedDecreaseResistance;
        private readonly short _disableDirectionalDamageBlocker;
        private readonly ISpellFilterDescription _spellFilterDescription;
        private readonly short _healModifier;

        // PORTED_RVA: 0x8b3ec28
        public int Armor => _armor;

        // PORTED_RVA: 0x8b3ec30
        public int RadArmor => _radArmor;

        // PORTED_RVA: 0x8b3ec38
        public float Speed => _speed;

        // PORTED_RVA: 0x8b3ec40
        public ISpellDescription BaseSpell => _baseSpell;

        // PORTED_RVA: 0x8b3ec48
        public ISpellDescription FirstAdditionalSpell => _firstAdditionalSpell;

        // PORTED_RVA: 0x8b3ec50
        public ISpellDescription SecondAdditionalSpell => _secondAdditionalSpell;

        // PORTED_RVA: 0x8b3ec58
        public ISpellDescription ThirdAdditionalSpell => _thirdAdditionalSpell;

        // PORTED_RVA: 0x8b3ec60
        public bool IsAnyAdditionalSpellExists => _firstAdditionalSpell != null || _secondAdditionalSpell != null || _thirdAdditionalSpell != null;

        // PORTED_RVA: 0x8b3d75c
        public StatsDescription(IDescriptionReader reader)
        {
            _armor = reader.TryGetNode("armor").AsInt(0);
            _radArmor = reader.TryGetNode("rad_armor").AsInt(0);
            _hasSpeedModifier = reader.Contains("speed");
            _speed = _hasSpeedModifier ? reader.GetNode("speed").AsFloat() : 0f;
            _accuracyPenalty = reader.TryGetNode("accuracy_penalty").AsShort(0);
            _critChance = reader.TryGetNode("crit_chance").AsShort(0);
            _critChanceFirearm = reader.TryGetNode("crit_chance_firearm").AsShort(0);
            _critModifier = reader.TryGetNode("crit_modifier").AsShort(0);
            _blockChance = reader.TryGetNode("block_chance").AsShort(0);
            _blockArmor = reader.TryGetNode("block_armor").AsLong(0L);
            _dodgeChance = reader.TryGetNode("dodge_chance").AsShort(0);
            _damageBoost = reader.TryGetNode("damage_boost").AsShort(0);
            _healModifier = reader.TryGetNode("heal_modifier").AsShort(0);
            _hasSpells = reader.Contains("base_spell") || reader.Contains("first_additional_spell") || reader.Contains("second_additional_spell") || reader.Contains("third_additional_spell");
            _baseSpell = reader.TryGetNode("base_spell").TryAsItem<ISpellDescription>("spells");
            _firstAdditionalSpell = reader.TryGetNode("first_additional_spell").TryAsItem<ISpellDescription>("spells");
            _secondAdditionalSpell = reader.TryGetNode("second_additional_spell").TryAsItem<ISpellDescription>("spells");
            _thirdAdditionalSpell = reader.TryGetNode("third_additional_spell").TryAsItem<ISpellDescription>("spells");
            _spellFilterDescription = reader.TryGetNode("spell_filter").TryAsItem<ISpellFilterDescription>("spell_filters");
            _speedDecreaseResistance = reader.TryGetNode("speed_decrease_resistance").AsShort(0);
            _disableDirectionalDamageBlocker = reader.TryGetNode("disable_directional_damage_blocker").AsShort(0);
        }
    }
}
