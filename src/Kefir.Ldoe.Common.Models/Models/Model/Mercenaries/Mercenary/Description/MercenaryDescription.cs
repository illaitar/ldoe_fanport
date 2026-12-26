using System.Collections.Generic;
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Ecs.Entity;
using Models.Enum;
using Models.Prices;
using Models.Requirements;
using Models.Rewards;

namespace Models.Model.Mercenaries.Mercenary.Description
{
    public class MercenaryDescription : Identified
    {
        public static readonly MercenaryDescription MacheteMan = new MercenaryDescription(
            "machete_man",
            "standard_mercenary_experience",
            new[] { Fraction.Agility },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("machete_man", 10), new MercenaryExperienceReward("machete_man", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("machete_man", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("machete_man", 10), new MercenaryExperienceReward("machete_man", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("machete_man", 10), new MercenaryExperienceReward("machete_man", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.MacheteManGS);

        public static readonly MercenaryDescription DeagleMan = new MercenaryDescription(
            "deagle_man",
            "standard_mercenary_experience",
            new[] { Fraction.Science },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("deagle_man", 10), new MercenaryExperienceReward("deagle_man", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("deagle_man", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("deagle_man", 10), new MercenaryExperienceReward("deagle_man", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("deagle_man", 10), new MercenaryExperienceReward("deagle_man", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.DeagleManGS);

        public static readonly MercenaryDescription CrossbowWoman = new MercenaryDescription(
            "crossbow_woman",
            "standard_mercenary_experience",
            new[] { Fraction.Agility },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("crossbow_woman", 10), new MercenaryExperienceReward("crossbow_woman", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("crossbow_woman", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("crossbow_woman", 10), new MercenaryExperienceReward("crossbow_woman", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("crossbow_woman", 10), new MercenaryExperienceReward("crossbow_woman", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.CrossbowWomanGS);

        public static readonly MercenaryDescription DeagleAndShieldMan = new MercenaryDescription(
            "deagle_and_shield_man",
            "rare_mercenary_experience",
            new[] { Fraction.Tough },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("deagle_and_shield_man", 10), new MercenaryExperienceReward("deagle_and_shield_man", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("deagle_and_shield_man", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("deagle_and_shield_man", 10), new MercenaryExperienceReward("deagle_and_shield_man", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("deagle_and_shield_man", 10), new MercenaryExperienceReward("deagle_and_shield_man", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.DeagleAndShieldManGS);

        public static readonly MercenaryDescription BoltActionRifleMan = new MercenaryDescription(
            "bolt_action_rifle_man",
            "standard_mercenary_experience",
            new[] { Fraction.Tough },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("bolt_action_rifle_man", 10), new MercenaryExperienceReward("bolt_action_rifle_man", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("bolt_action_rifle_man", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("bolt_action_rifle_man", 10), new MercenaryExperienceReward("bolt_action_rifle_man", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("bolt_action_rifle_man", 10), new MercenaryExperienceReward("bolt_action_rifle_man", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.BoltActionRifleManGS);

        public static readonly MercenaryDescription ScarTurretMan = new MercenaryDescription(
            "scar_turret_man",
            "rare_mercenary_experience",
            new[] { Fraction.Daredevil },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("scar_turret_man", 10), new MercenaryExperienceReward("scar_turret_man", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("scar_turret_man", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("scar_turret_man", 10), new MercenaryExperienceReward("scar_turret_man", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("scar_turret_man", 10), new MercenaryExperienceReward("scar_turret_man", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.ScarTurretManGS);

        public static readonly MercenaryDescription GolfclubWoman = new MercenaryDescription(
            "golfclub_woman",
            "standard_mercenary_experience",
            new[] { Fraction.Daredevil },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("golfclub_woman", 10), new MercenaryExperienceReward("golfclub_woman", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("golfclub_woman", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("golfclub_woman", 10), new MercenaryExperienceReward("golfclub_woman", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("golfclub_woman", 10), new MercenaryExperienceReward("golfclub_woman", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.GolfclubWomanGS);

        public static readonly MercenaryDescription NailgunMan = new MercenaryDescription(
            "nailgun_man",
            "standard_mercenary_experience",
            new[] { Fraction.Tough },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("nailgun_man", 10), new MercenaryExperienceReward("nailgun_man", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("nailgun_man", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("nailgun_man", 10), new MercenaryExperienceReward("nailgun_man", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("nailgun_man", 10), new MercenaryExperienceReward("nailgun_man", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.NailgunManGS);

        public static readonly MercenaryDescription SawbladeMan = new MercenaryDescription(
            "sawblade_man",
            "rare_mercenary_experience",
            new[] { Fraction.Daredevil },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("sawblade_man", 10), new MercenaryExperienceReward("sawblade_man", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("sawblade_man", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("sawblade_man", 10), new MercenaryExperienceReward("sawblade_man", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("sawblade_man", 10), new MercenaryExperienceReward("sawblade_man", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.SawbladeManGS);

        public static readonly MercenaryDescription BattleAxeMan = new MercenaryDescription(
            "battle_axe_man",
            "rare_mercenary_experience",
            new[] { Fraction.Tough },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("battle_axe_man", 10), new MercenaryExperienceReward("battle_axe_man", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("battle_axe_man", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("battle_axe_man", 10), new MercenaryExperienceReward("battle_axe_man", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("battle_axe_man", 10), new MercenaryExperienceReward("battle_axe_man", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.BattleAxeManGS);

        public static readonly MercenaryDescription MpFiveWoman = new MercenaryDescription(
            "mp5_woman",
            "standard_mercenary_experience",
            new[] { Fraction.Science },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("mp5_woman", 10), new MercenaryExperienceReward("mp5_woman", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("mp5_woman", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("mp5_woman", 10), new MercenaryExperienceReward("mp5_woman", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("mp5_woman", 10), new MercenaryExperienceReward("mp5_woman", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.MpFiveWomanGS);

        public static readonly MercenaryDescription MinigunWoman = new MercenaryDescription(
            "minigun_woman",
            "standard_mercenary_experience",
            new[] { Fraction.Daredevil },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("minigun_woman", 10), new MercenaryExperienceReward("minigun_woman", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("minigun_woman", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("minigun_woman", 10), new MercenaryExperienceReward("minigun_woman", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("minigun_woman", 10), new MercenaryExperienceReward("minigun_woman", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.MinigunWomanGS);

        public static readonly MercenaryDescription DroneMasterWoman = new MercenaryDescription(
            "dronemaster_woman",
            "standard_mercenary_experience",
            new[] { Fraction.Science },
            new[]
            {
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_2_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("dronemaster_woman", 10), new MercenaryExperienceReward("dronemaster_woman", 1000) }), 1),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("dronemaster_woman", 10) }), 1),
                new MercenaryGradeDescription(new ExternalRequirement("battler_barracks_level_3_requirement"), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("dronemaster_woman", 10), new MercenaryExperienceReward("dronemaster_woman", 5000) }), 3),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new CompositeReward(new SyncReward[] { new BoostMercenaryExperienceReward("dronemaster_woman", 10), new MercenaryExperienceReward("dronemaster_woman", 10000) }), 5),
                new MercenaryGradeDescription(new TrueRequirement(), new EmptyPrice(), new EmptyReward(), 1),
            },
            MercenaryGearScoreDescription.DroneMasterWomanGS);

        private static Enum<MercenaryDescription> _enum;

        public static IEnum<MercenaryDescription> Enum => GetEnum();

        public string ExperienceResourceId { get; }
        public MercenaryGradeDescription[] Grades { get; }
        public MercenaryGearScoreDescription Gs { get; }
        public IEnumerable<Fraction> Fractions { get; }

        private static Enum<MercenaryDescription> GetEnum()
        {
            return _enum ?? (_enum = new Enum<MercenaryDescription>());
        }

        private MercenaryDescription(
            string id,
            string experienceResourceId,
            IEnumerable<Fraction> fractions,
            MercenaryGradeDescription[] grades,
            MercenaryGearScoreDescription GS)
            : base(id)
        {
            ExperienceResourceId = experienceResourceId;
            Fractions = fractions;
            Grades = grades;
            Gs = GS;
            GetEnum().Add(this);
        }

        public IMercenary CreateMercenary(IEntity entity)
        {
            return new Mercenary(Id, this, entity);
        }
    }
}
