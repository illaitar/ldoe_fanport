using System;
using Assets.Core.Models.Avatar;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Weapon;
using UnityEngine;

namespace Ldoe.Runtime.Combat
{
    public enum EnemyWeightClass
    {
        Light = 0,
        Medium = 1,
        Heavy = 2,
        Immovable = 3,
    }

    public readonly struct EnemyWeightProfile
    {
        public readonly EnemyWeightClass WeightClass;
        public readonly float Mass;
        public readonly float MaxKnockbackDist;
        public readonly float SlowResistance;
        public readonly float FlinchScale;
        public readonly bool IsZombie;

        public EnemyWeightProfile(
            EnemyWeightClass weightClass,
            float mass,
            float maxKnockbackDist,
            float slowResistance,
            float flinchScale,
            bool isZombie)
        {
            WeightClass = weightClass;
            Mass = mass;
            MaxKnockbackDist = maxKnockbackDist;
            SlowResistance = slowResistance;
            FlinchScale = flinchScale;
            IsZombie = isZombie;
        }
    }

    public readonly struct WeaponImpactProfile
    {
        public readonly float KnockbackImpulse;
        public readonly float SlowTargetMultiplier;
        public readonly float SlowDuration;
        public readonly float FlinchDegrees;
        public readonly float PlayerRecoilKick;

        public WeaponImpactProfile(
            float knockbackImpulse,
            float slowTargetMultiplier,
            float slowDuration,
            float flinchDegrees,
            float playerRecoilKick)
        {
            KnockbackImpulse = knockbackImpulse;
            SlowTargetMultiplier = slowTargetMultiplier;
            SlowDuration = slowDuration;
            FlinchDegrees = flinchDegrees;
            PlayerRecoilKick = playerRecoilKick;
        }
    }

    /// <summary>
    /// Universal enemy mass & weapon impact classifier covering ALL enemies and ALL weapons in LDOE.
    /// Automatically derives physical weight and stopping power from real AvatarDescription & WeaponDescription data.
    /// </summary>
    public static class LdoeCombatPhysics
    {
        public static EnemyWeightProfile ClassifyEnemyWeight(CharacterModel model)
        {
            if (model == null || model.AvatarDescription == null)
            {
                return new EnemyWeightProfile(EnemyWeightClass.Light, 1.0f, 1.35f, 0.0f, 1.0f, true);
            }

            AvatarDescription desc = model.AvatarDescription;
            string id = (desc.Id ?? string.Empty).ToLowerInvariant();

            float maxHp = 80f;
            if (model.Stats != null && model.Stats.TryGetValue("health", out var hpRes) && hpRes != null)
            {
                var limDesc = hpRes.GetDescription<Assets.Core.Models.Resources.Description.LimitedResourceDescription>();
                double rawMax = limDesc != null ? limDesc.MaxAmount.GetValue() : hpRes.GetAmount();
                maxHp = Mathf.Max(1f, (float)rawMax);
            }

            bool isHuman = id.Contains("survivor") || id.Contains("raider") || id.Contains("human") ||
                           id.Contains("bandit") || id.Contains("soldier") || id.Contains("npc") ||
                           id.Contains("bot") || id.Contains("mercenary") || id.Contains("healer") ||
                           id.Contains("dealer") || id.Contains("guard");
            bool isAnimal = id.Contains("wolf") || id.Contains("deer") || id.Contains("fox") ||
                            id.Contains("bear") || id.Contains("boar") || id.Contains("alligator") ||
                            id.Contains("dog") || id.Contains("cat");
            bool isTurretOrProp = id.Contains("turret") || id.Contains("barrel") || id.Contains("cocoon") ||
                                  id.Contains("egg") || id.Contains("mine") || id.Contains("nest");
            bool isZombie = !isHuman && !isAnimal && !isTurretOrProp;

            bool isBossTag = desc.Tags != null && (
                desc.Tags.Contains("boss") ||
                desc.Tags.Contains("mini_boss") ||
                desc.Tags.Contains("immovable"));

            if (isTurretOrProp || isBossTag || maxHp >= 900f ||
                id.Contains("boss") || id.Contains("blind_one") || id.Contains("witch") ||
                id.Contains("ravager") || id.Contains("big_one") || id.Contains("miner") ||
                id.Contains("borealis") || id.Contains("carrion") || id.Contains("dr_dread"))
            {
                return new EnemyWeightProfile(EnemyWeightClass.Immovable, 999f, 0f, 1.0f, 0.25f, isZombie);
            }

            if (maxHp >= 340f ||
                id.Contains("giant") || id.Contains("abomination") || id.Contains("frenzied") ||
                id.Contains("juggernaut") || id.Contains("tank") || id.Contains("brute") ||
                id.Contains("crusher") || id.Contains("bear") || id.Contains("golem"))
            {
                return new EnemyWeightProfile(EnemyWeightClass.Heavy, 4.2f, 0.22f, 0.72f, 0.45f, isZombie);
            }

            if (maxHp >= 145f ||
                id.Contains("fat") || id.Contains("bloater") || id.Contains("riot") ||
                id.Contains("armored") || id.Contains("swat") || id.Contains("hazmat") ||
                id.Contains("screamer") || id.Contains("bomber") || id.Contains("boar"))
            {
                return new EnemyWeightProfile(EnemyWeightClass.Medium, 2.15f, 0.48f, 0.38f, 0.75f, isZombie);
            }

            // Light zombies (roaming, fast biter, spitter, crawler), human raiders/survivors, wolves, deer
            float lightMass = isHuman ? 0.95f : (maxHp <= 50f ? 0.88f : 1.05f);
            return new EnemyWeightProfile(EnemyWeightClass.Light, lightMass, 1.05f, 0.0f, 1.10f, isZombie);
        }

        public static WeaponImpactProfile ClassifyWeaponImpact(WeaponDescription weapon, int dealtDamage, bool isCritical)
        {
            string wid = weapon != null && weapon.Id != null ? weapon.Id.ToLowerInvariant() : string.Empty;
            string act = weapon != null && weapon.AttackAction != null ? weapon.AttackAction.ToLowerInvariant() : string.Empty;
            float endTime = weapon != null ? weapon.AttackEndingTime : 0.75f;

            float kb;
            float slowMult;
            float slowDur;
            float flinchDeg;
            float recoil;

            // 1. Explosives / Grenade launchers / Heavy ordnance
            if (wid.Contains("grenade") || wid.Contains("granade") || wid.Contains("mgl") ||
                wid.Contains("milkors") || wid.Contains("c4") || wid.Contains("mortar") ||
                wid.Contains("rocket") || wid.Contains("bazooka") || wid.Contains("explos"))
            {
                kb = 1.25f; slowMult = 0.36f; slowDur = 0.80f; flinchDeg = 40f; recoil = 125f;
            }
            // 2. Shotguns / Winchester / Sawed-off / Spas (strong close-range stopping blast)
            else if (wid.Contains("shotgun") || wid.Contains("winchester") || wid.Contains("spas") ||
                     wid.Contains("sawed") || wid.Contains("double_barrel") || act.Contains("shotgun") ||
                     act.Contains("winchester"))
            {
                kb = 0.92f; slowMult = 0.38f; slowDur = 0.70f; flinchDeg = 36f; recoil = 110f;
            }
            // 3. Heavy 2-Handed Melee (Saw Blade Mace, Skull Crusher, Sledgehammer, Stop Sign)
            // Grounded heavy stagger (~0.35-0.45m on light, ~0.18m on medium, ~0.08m on heavy) — keeps target in melee reach!
            else if (wid.Contains("sledge") || wid.Contains("saw_blade") || wid.Contains("skull_crusher") ||
                     wid.Contains("hammer") || wid.Contains("stop_sign") || wid.Contains("sign") ||
                     wid.Contains("heavy") || wid.Contains("maul") || act.Contains("heavy") ||
                     (endTime >= 1.15f && dealtDamage >= 35 && !IsRanged(wid, act)))
            {
                kb = 0.36f; slowMult = 0.50f; slowDur = 0.55f; flinchDeg = 32f; recoil = 70f;
            }
            // 4. Snipers / VSS / Dragunov / Crossbow / Harpoon / Bow / Heavy Rifles (SCAR, FN)
            else if (wid.Contains("vss") || wid.Contains("vintorez") || wid.Contains("dragunov") ||
                     wid.Contains("sniper") || wid.Contains("crossbow") || wid.Contains("harpoon") ||
                     wid.Contains("scar") || wid.Contains("bow") || wid.Contains("revolver") ||
                     wid.Contains("magnum") || wid.Contains("colt") || wid.Contains("desert"))
            {
                kb = 0.55f; slowMult = 0.48f; slowDur = 0.55f; flinchDeg = 28f; recoil = 80f;
            }
            // 5. Automatic Rifles / SMG / Minigun (crisp micro-stagger stacking smoothly in bursts)
            else if (wid.Contains("ak47") || wid.Contains("m16") || wid.Contains("uzi") ||
                     wid.Contains("mp5") || wid.Contains("minigun") || wid.Contains("rifle") ||
                     wid.Contains("smg") || wid.Contains("machinegun") || wid.Contains("equalizer") ||
                     wid.Contains("resonator") || wid.Contains("ultimatum") ||
                     act.Contains("rifle") || act.Contains("minigun"))
            {
                kb = 0.24f; slowMult = 0.58f; slowDur = 0.36f; flinchDeg = 16f; recoil = 45f;
            }
            // 6. Pistols / Dual Pistols / Zip Gun / Flare Gun
            else if (wid.Contains("glock") || wid.Contains("pistol") || wid.Contains("beretta") ||
                     wid.Contains("zip") || wid.Contains("flare") || act.Contains("pistol") ||
                     act.Contains("range") || act.Contains("gun"))
            {
                kb = 0.28f; slowMult = 0.64f; slowDur = 0.38f; flinchDeg = 20f; recoil = 50f;
            }
            // 7. Medium Melee (Machete, Katana, Metal Pipe, Crowbar, Bat, Cleaver, Shovel, Spear, Axe)
            // Subtle tactile stagger (~0.14-0.18m on light) so zombies never get knocked out of melee range!
            else if (wid.Contains("machete") || wid.Contains("katana") || wid.Contains("pipe") ||
                     wid.Contains("bat") || wid.Contains("cleaver") || wid.Contains("shovel") ||
                     wid.Contains("crowbar") || wid.Contains("spear") || wid.Contains("axe") ||
                     wid.Contains("hatchet") || wid.Contains("pickaxe") || wid.Contains("paddle") ||
                     wid.Contains("golf") || wid.Contains("hockey") || wid.Contains("chainsaw") ||
                     wid.Contains("blade") || wid.Contains("sword") || wid.Contains("scythe") ||
                     dealtDamage >= 18)
            {
                kb = 0.15f; slowMult = 0.72f; slowDur = 0.32f; flinchDeg = 22f; recoil = 34f;
            }
            // 8. Light Melee / Fists / Unarmed (tiny grounded nudge + crisp torso flinch)
            else
            {
                kb = 0.08f; slowMult = 0.82f; slowDur = 0.24f; flinchDeg = 15f; recoil = 20f;
            }

            // Gentle dynamic scaling by actual dealt damage (capped so high-damage melee stays grounded)
            float dmgBoost = Mathf.Clamp(0.88f + dealtDamage * 0.003f, 0.85f, 1.25f);
            kb *= dmgBoost;
            flinchDeg *= Mathf.Clamp(0.88f + dealtDamage * 0.0035f, 0.85f, 1.30f);

            // Critical / sneak hits pack noticeably heavier punch
            if (isCritical)
            {
                kb *= 1.35f;
                slowMult = Mathf.Max(0.28f, slowMult * 0.85f);
                slowDur *= 1.25f;
                flinchDeg *= 1.30f;
            }

            return new WeaponImpactProfile(kb, slowMult, slowDur, flinchDeg, recoil);
        }

        private static bool IsRanged(string wid, string act)
        {
            return wid.Contains("gun") || wid.Contains("rifle") || wid.Contains("pistol") ||
                   wid.Contains("shotgun") || wid.Contains("bow") || wid.Contains("sniper") ||
                   act.Contains("range") || act.Contains("shot") || act.Contains("rifle") || act.Contains("pistol");
        }
    }
}
