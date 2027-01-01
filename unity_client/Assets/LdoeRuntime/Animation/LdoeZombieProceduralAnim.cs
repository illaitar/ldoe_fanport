using System;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Weapon;
using Ldoe.Runtime.Combat;
using Ldoe.Runtime.Rendering;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Ldoe.Runtime.Animation
{
    /// <summary>
    /// Per-enemy lively procedural animation + physical mass/weight + universal hit stagger/knockback:
    ///   - Unique deterministic gait seed per zombie (asymmetric head tilt, hunch, shambling limp, micro-twitches)
    ///   - Aggressive head-tracking toward the player when within range
    ///   - Physical wall-safe knockback (via CharacterMove.Move) scaled by weaponImpulse / enemyMass
    ///   - Non-persistent hit slow (via CharacterModel.RuntimeHitSlowMultiplier, never saved)
    ///   - Directional Second-Order Dynamics upper-body flinch/whip on every hit
    /// </summary>
    [DefaultExecutionOrder(205)]
    public sealed class LdoeZombieProceduralAnim : MonoBehaviour
    {
        private CharacterController _controller;
        private CharacterModel _model;
        private Transform _charTr;
        private LdoeHumanoidRig _rig;
        private EnemyWeightProfile _weight;
        private bool _subscribed;

        // Deterministic per-zombie personality traits
        private float _baseHeadTilt;
        private float _baseHunch;
        private float _baseShoulderTwist;
        private float _limpPhaseOffset;
        private float _limpStrength;
        private float _gaitFreq;
        private float _nextTwitchTime;
        private float _twitchTargetYaw;
        private float _twitchTargetRoll;

        // Second-Order Dynamics springs
        private SecondOrderVec3 _flinchSpring;     // (pitchBack, yawTwist, rollTilt) in degrees
        private SecondOrderFloat _gaitRollSpring;
        private SecondOrderFloat _headYawSpring;
        private SecondOrderFloat _twitchSpring;

        // Physical knockback & slow state (runtime-only, never serialized)
        private Vector3 _knockbackVelocity;
        private float _slowHoldTimer;
        private float _currentSlowMult = 1f;
        private float _targetSlowMult = 1f;
        private Vector3 _prevPos;
        private bool _hasPrevPos;

        public EnemyWeightProfile WeightProfile => _weight;
        public float CurrentSlowMultiplier => _currentSlowMult;
        public Vector3 CurrentKnockbackVelocity => _knockbackVelocity;
        public Vector3 CurrentFlinchAngles => _flinchSpring.Value;

        public void Initialize(CharacterController controller)
        {
            _controller = controller;
            _model = controller != null ? controller.Model : null;
            _charTr = (controller != null && controller.CharacterContainer != null && controller.CharacterContainer.Transfrom != null)
                ? controller.CharacterContainer.Transfrom
                : transform;

            if (_model == null || _model.IsPlayerCreated)
            {
                enabled = false;
                return;
            }

            _weight = LdoeCombatPhysics.ClassifyEnemyWeight(_model);
            _rig = LdoeHumanoidRig.Discover(_charTr);

            // Deterministic per-enemy seed from Model.Id so every zombie in a horde moves uniquely
            uint h = HashString(_model.Id ?? name);
            _baseHeadTilt = (RandSigned(ref h) * 14f) * (_weight.IsZombie ? 1f : 0.15f);
            _baseHunch = _weight.IsZombie ? (4f + Rand01(ref h) * 11f) : 0f;
            _baseShoulderTwist = (RandSigned(ref h) * 9f) * (_weight.IsZombie ? 1f : 0.15f);
            _limpPhaseOffset = Rand01(ref h) * 6.2831853f;
            _limpStrength = _weight.IsZombie ? (4.5f + Rand01(ref h) * 6.5f) : 1.2f;
            _gaitFreq = _weight.WeightClass == EnemyWeightClass.Heavy ? (4.2f + Rand01(ref h) * 1.2f) : (6.0f + Rand01(ref h) * 2.4f);
            _nextTwitchTime = Time.time + 1.5f + Rand01(ref h) * 5.0f;

            // Heavier enemies recover with lower frequency & heavier inertia
            float flinchFreq = _weight.WeightClass == EnemyWeightClass.Heavy ? 3.2f : 4.6f;
            float flinchZeta = _weight.WeightClass == EnemyWeightClass.Heavy ? 0.58f : 0.44f;
            _flinchSpring = new SecondOrderVec3(flinchFreq, flinchZeta, 1.75f, Vector3.zero);
            _gaitRollSpring = new SecondOrderFloat(3.4f, 0.65f, 1.1f, 0f);
            _headYawSpring = new SecondOrderFloat(2.8f, 0.72f, 0.8f, 0f);
            _twitchSpring = new SecondOrderFloat(5.5f, 0.45f, 1.4f, 0f);

            SubscribeHit();
        }

        private void OnEnable()
        {
            SubscribeHit();
        }

        private void OnDisable()
        {
            UnsubscribeHit();
            ResetRuntimeSlow();
        }

        private void OnDestroy()
        {
            UnsubscribeHit();
            ResetRuntimeSlow();
        }

        private void SubscribeHit()
        {
            if (_subscribed || _model == null || _model.IsPlayerCreated) return;
            _model.OnHit += OnModelHit;
            _subscribed = true;
        }

        private void UnsubscribeHit()
        {
            if (!_subscribed || _model == null) return;
            _model.OnHit -= OnModelHit;
            _subscribed = false;
        }

        private void ResetRuntimeSlow()
        {
            _currentSlowMult = 1f;
            _targetSlowMult = 1f;
            _slowHoldTimer = 0f;
            _knockbackVelocity = Vector3.zero;
            if (_model != null)
            {
                _model.RuntimeHitSlowMultiplier = 1f;
            }
        }

        private void OnModelHit(
            CharacterModel target,
            int dealtDamage,
            Vector3 sourcePosition,
            WeaponDescription weaponDescription,
            int hitState,
            string avatarId)
        {
            if (!LdoeVisualProfile.CombatPhysicsEnabled) return;
            if (dealtDamage <= 0 || _model == null || _model.IsPlayerCreated) return;

            bool isCrit = _model.IsLastHitCritical;
            WeaponImpactProfile impact = LdoeCombatPhysics.ClassifyWeaponImpact(weaponDescription, dealtDamage, isCrit);

            // Compute horizontal push vector (from attacker/hit source -> enemy)
            Vector3 enemyPos = _charTr != null ? _charTr.position : _model.Position;
            Vector3 pushDir = enemyPos - sourcePosition;
            pushDir.y = 0f;
            if (pushDir.sqrMagnitude < 1e-4f)
            {
                pushDir = _charTr != null ? -_charTr.forward : Vector3.back;
                pushDir.y = 0f;
            }
            pushDir.Normalize();

            // 1. Directional Second-Order Flinch Impulse (works on all weights, scaled by FlinchScale)
            Vector3 fwd = _charTr != null ? _charTr.forward : Vector3.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
            fwd.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, fwd).normalized;

            float hitFromFront = Vector3.Dot(pushDir, -fwd); // +1 when hit from front -> pitch backward!
            float hitFromSide = Vector3.Dot(pushDir, right); // +1 when pushed right -> roll right + twist!

            float flinchMag = impact.FlinchDegrees * _weight.FlinchScale;
            // Convert desired angular snap into second-order velocity impulse
            Vector3 flinchImpulse = new Vector3(
                -hitFromFront * flinchMag * 12.0f,                    // pitch back (negative = lean back)
                hitFromSide * flinchMag * 9.5f + UnityEngine.Random.Range(-45f, 45f), // twist
                -hitFromSide * flinchMag * 10.5f                      // lateral roll
            );
            _flinchSpring.AddImpulse(flinchImpulse);

            // Trigger player recoil kick if player landed this hit
            if (_model.LastHitCharacter != null && _model.LastHitCharacter.IsPlayerCreated)
            {
                LdoeProceduralAnimationManager.NotifyPlayerLandedHit(impact.PlayerRecoilKick);
            }

            if (_model.IsDead || _weight.WeightClass == EnemyWeightClass.Immovable)
            {
                return;
            }

            // 2. Physical Knockback Velocity scaled by weaponImpulse / enemyMass (wall-safe via CharacterMove)
            float pushDist = Mathf.Min(_weight.MaxKnockbackDist, impact.KnockbackImpulse / Mathf.Max(0.5f, _weight.Mass));
            if (pushDist > 0.03f)
            {
                // Initial velocity for snappy exponential decay v(t) = v0 * exp(-k*t), integral = v0 / k => v0 = dist * k
                const float decayK = 13.5f;
                Vector3 addedVel = pushDir * (pushDist * decayK);
                // Cap stacked knockback speed so rapid fire holds enemies back smoothly without sliding
                float maxSpeed = _weight.MaxKnockbackDist * decayK * 1.05f;
                _knockbackVelocity = Vector3.ClampMagnitude(_knockbackVelocity + addedVel, maxSpeed);
            }

            // 3. Gameplay Hit Slow (stronger on light zombies/humans, resisted by heavy enemies)
            float effectiveSlow = Mathf.Lerp(impact.SlowTargetMultiplier, 1.0f, _weight.SlowResistance);
            effectiveSlow = Mathf.Clamp(effectiveSlow, 0.22f, 1.0f);
            if (effectiveSlow < 0.98f)
            {
                _targetSlowMult = Mathf.Min(_targetSlowMult, effectiveSlow);
                _currentSlowMult = Mathf.Min(_currentSlowMult, effectiveSlow);
                float dur = impact.SlowDuration * (1f - _weight.SlowResistance * 0.55f);
                _slowHoldTimer = Mathf.Max(_slowHoldTimer, dur);
                _model.RuntimeHitSlowMultiplier = _currentSlowMult;
            }
        }

        private void Update()
        {
            if (_model == null || _model.IsPlayerCreated) return;

            if (!LdoeVisualProfile.CombatPhysicsEnabled || _model.IsDead)
            {
                if (_currentSlowMult < 0.999f || _knockbackVelocity.sqrMagnitude > 1e-4f)
                {
                    ResetRuntimeSlow();
                }
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 1e-5f || dt > 0.25f) return;

            // Update hit-slow recovery smoothly
            if (_slowHoldTimer > 0f)
            {
                _slowHoldTimer -= dt;
                _model.RuntimeHitSlowMultiplier = _currentSlowMult;
            }
            else if (_currentSlowMult < 0.999f)
            {
                _currentSlowMult = Mathf.MoveTowards(_currentSlowMult, 1.0f, dt * 2.4f);
                _targetSlowMult = _currentSlowMult;
                _model.RuntimeHitSlowMultiplier = _currentSlowMult;
            }

            // Integrate wall-safe physical knockback via CharacterContainer.CharacterMove.Move
            if (_knockbackVelocity.sqrMagnitude > 0.002f && _controller != null && _controller.CharacterContainer != null)
            {
                Vector3 step = _knockbackVelocity * dt;
                step.y = 0f;

                UnityEngine.CharacterController cc = _controller.CharacterContainer.CharacterMove;
                if (cc != null && cc.enabled && _charTr != null)
                {
                    Vector3 before = _charTr.position;
                    cc.Move(step);
                    Vector3 after = _charTr.position;
                    after.y = before.y;
                    _charTr.position = after;
                    _model.SetCustomPosition(after);
                }
                else if (_charTr != null)
                {
                    Vector3 next = _charTr.position + step;
                    _charTr.position = next;
                    _model.SetCustomPosition(next);
                }

                // Snappy exponential friction decay (grounded lurch, not ice-slide)
                float decay = Mathf.Exp(-13.5f * dt);
                _knockbackVelocity *= decay;
                if (_knockbackVelocity.sqrMagnitude < 0.004f)
                {
                    _knockbackVelocity = Vector3.zero;
                }
            }
        }

        private void LateUpdate()
        {
            if (!LdoeVisualProfile.CombatPhysicsEnabled) return;
            if (_controller == null || _model == null || _charTr == null) return;
            if (_model.IsDead) return;

            if (_rig == null || !_rig.HasSpine)
            {
                _rig = LdoeHumanoidRig.Discover(_charTr);
                if (_rig == null || !_rig.HasSpine) return;
            }

            float dt = Time.deltaTime;
            if (dt <= 1e-5f || dt > 0.25f) return;

            Vector3 pos = _charTr.position;
            float speed = 0f;
            if (_hasPrevPos)
            {
                Vector3 d = pos - _prevPos;
                d.y = 0f;
                speed = d.magnitude / dt;
            }
            _prevPos = pos;
            _hasPrevPos = true;

            Vector3 fwd = _charTr.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
            fwd.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, fwd).normalized;

            // 1. Evaluate Second-Order Hit Flinch (decays back to 0 with natural spring overshoot)
            Vector3 flinch = _flinchSpring.Update(dt, Vector3.zero);
            flinch.x = Mathf.Clamp(flinch.x, -44f, 44f);
            flinch.y = Mathf.Clamp(flinch.y, -38f, 38f);
            flinch.z = Mathf.Clamp(flinch.z, -35f, 35f);

            // 2. Lively shambling gait & unique zombie asymmetry
            float moveNorm = Mathf.Clamp01(speed * 0.45f);
            float phase = Time.time * _gaitFreq + _limpPhaseOffset;
            float rawGaitRoll = _weight.IsZombie
                ? (Mathf.Sin(phase) * _limpStrength * moveNorm + Mathf.Sin(phase * 0.5f) * 2.2f * moveNorm)
                : (Mathf.Sin(phase) * 1.4f * moveNorm);
            float gaitRoll = _gaitRollSpring.Update(dt, rawGaitRoll);
            float gaitPitch = _weight.IsZombie ? (_baseHunch + Mathf.Abs(Mathf.Sin(phase)) * 4.5f * moveNorm) : 0f;

            // Occasional subtle erratic zombie head twitch when idle/wandering
            if (_weight.IsZombie && Time.time >= _nextTwitchTime)
            {
                _nextTwitchTime = Time.time + UnityEngine.Random.Range(2.8f, 6.8f);
                _twitchTargetYaw = UnityEngine.Random.Range(-16f, 16f);
                _twitchTargetRoll = UnityEngine.Random.Range(-12f, 12f);
                _twitchSpring.AddImpulse(UnityEngine.Random.Range(-110f, 110f));
            }
            float twitchVal = _weight.IsZombie ? Mathf.Clamp(_twitchSpring.Update(dt, 0f), -22f, 22f) : 0f;

            // 3. Aggressive head tracking toward player when within 12m
            float desiredHeadYaw = 0f;
            GameManager gm = GameManager.Instance;
            if (gm != null && gm.Player != null && gm.Player.Character != null && !gm.Player.Character.IsDead)
            {
                Vector3 toPlayer = gm.Player.Character.Position - pos;
                toPlayer.y = 0f;
                float d2 = toPlayer.sqrMagnitude;
                if (d2 > 0.35f && d2 < 144f)
                {
                    float ang = Vector3.SignedAngle(fwd, toPlayer.normalized, Vector3.up);
                    if (Mathf.Abs(ang) < 80f)
                    {
                        desiredHeadYaw = Mathf.Clamp(ang, -48f, 48f);
                    }
                }
            }
            float smoothHeadYaw = _headYawSpring.Update(dt, desiredHeadYaw);

            // 4. Apply combined procedural rotations across spine, neck, head, and arms
            float spinePitch = gaitPitch + flinch.x;
            float spineYaw = _baseShoulderTwist + flinch.y;
            float spineRoll = gaitRoll + flinch.z;

            if (_rig.Spine2 != null)
            {
                LdoeAnalyticalIK.ApplyAimAngles(_rig.Spine2, right, spineYaw * 0.38f, spinePitch * 0.42f, spineRoll * 0.45f, fwd);
            }
            if (_rig.Spine3 != null)
            {
                LdoeAnalyticalIK.ApplyAimAngles(_rig.Spine3, right, spineYaw * 0.62f + smoothHeadYaw * 0.18f, spinePitch * 0.58f, spineRoll * 0.55f, fwd);
            }
            if (_rig.Neck != null)
            {
                LdoeAnalyticalIK.ApplyAimAngles(_rig.Neck, right, smoothHeadYaw * 0.35f + twitchVal * 0.3f, flinch.x * 0.25f, (_baseHeadTilt + twitchVal * 0.4f) * 0.4f, fwd);
            }
            if (_rig.Head != null)
            {
                LdoeAnalyticalIK.ApplyAimAngles(_rig.Head, right, smoothHeadYaw * 0.48f + twitchVal * 0.7f, flinch.x * 0.35f, (_baseHeadTilt + twitchVal * 0.6f) * 0.6f, fwd);
            }

            // Extra arm whip on strong hits so heavy weapons visibly throw arms open
            if (Mathf.Abs(flinch.x) > 5f)
            {
                float armKick = Mathf.Clamp(-flinch.x * 0.65f, -28f, 28f);
                if (_rig.LeftUpperArm != null)
                {
                    LdoeAnalyticalIK.ApplyWorldAdditiveRotation(_rig.LeftUpperArm, fwd, armKick);
                }
                if (_rig.RightUpperArm != null)
                {
                    LdoeAnalyticalIK.ApplyWorldAdditiveRotation(_rig.RightUpperArm, fwd, -armKick);
                }
            }
        }

        private static uint HashString(string s)
        {
            uint h = 2166136261u;
            for (int i = 0; i < s.Length; i++)
            {
                h ^= s[i];
                h *= 16777619u;
            }
            return h == 0u ? 1u : h;
        }

        private static float Rand01(ref uint s)
        {
            s ^= s << 13;
            s ^= s >> 17;
            s ^= s << 5;
            return (s & 0x00FFFFFFu) / 16777215f;
        }

        private static float RandSigned(ref uint s)
        {
            return Rand01(ref s) * 2f - 1f;
        }
    }
}
