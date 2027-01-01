using System;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Weapon;
using Ldoe.Runtime.Rendering;
using UnityEngine;
using CharacterController = Assets.Core.Game.Battle.Character.CharacterController;

namespace Ldoe.Runtime.Animation
{
    /// <summary>
    /// Procedural player animation layer combining:
    ///   1. Second-Order Dynamics (t3ssel8r, KPoeNZZ6H4s): physical acceleration pitch lean,
    ///      turn banking roll, idle micro-sway, and weapon recoil / melee follow-through impulse.
    ///   2. Environment Interaction State Machine + Analytical Two-Bone IK (iHeartGameDev, cg_vXWPaG8A):
    ///      Search -> Approach -> Touch -> Reset hand bracing on nearby walls/cars/trees/crates
    ///      ONLY when the hand is free (never during attacks or while holding 2H weapons).
    ///   3. Multi-Aim Head & Upper-Torso LookAt toward nearby threats, interactables, or turn lead.
    /// </summary>
    [DefaultExecutionOrder(200)]
    public sealed class LdoeProceduralCharacter : MonoBehaviour
    {
        public enum EnvInteractState
        {
            Search = 0,
            Approach = 1,
            Touch = 2,
            Reset = 3,
        }

        private CharacterController _controller;
        private CharacterModel _model;
        private LdoeHumanoidRig _rig;
        private Transform _charTr;

        // Second-Order Dynamics (t3ssel8r)
        private SecondOrderFloat _pitchLean;
        private SecondOrderFloat _rollBank;
        private SecondOrderVec3 _lookDirSpring;
        private SecondOrderVec3 _recoilSpring;

        // Analytical Foot IK + Pelvis Height Adaptation (Second-Order smoothed)
        private SecondOrderFloat _pelvisDropSpring;
        private SecondOrderFloat _leftFootOffsetSpring;
        private SecondOrderFloat _rightFootOffsetSpring;
        private SecondOrderVec3 _leftFootNormalSpring;
        private SecondOrderVec3 _rightFootNormalSpring;
        private float _footSoleOffset = 0.085f;
        private bool _footSoleCalibrated;

        public float CurrentPelvisDrop => _pelvisDropSpring.Value;
        public float CurrentLeftFootOffset => _leftFootOffsetSpring.Value;
        public float CurrentRightFootOffset => _rightFootOffsetSpring.Value;

        // Uncharted Environment Interaction State Machine (iHeartGameDev)
        private EnvInteractState _envState = EnvInteractState.Search;
        private bool _envUseLeftHand;
        private SecondOrderFloat _ikWeightSpring;
        private SecondOrderVec3 _ikTargetSpring;
        private Vector3 _lockedSurfacePoint;
        private Vector3 _lockedSurfaceNormal;
        private float _stateTimer;
        private float _nextEnvProbeTime;

        // Motion tracking
        private Vector3 _prevPos;
        private Vector3 _prevVel;
        private float _prevYaw;
        private bool _motionInit;
        private float _attackCooldownTimer;
        private string _lastAttackAction;
        private int _lastAttackHash;

        // Reusable RaycastHit array (zero GC)
        private readonly RaycastHit[] _hitBuf = new RaycastHit[8];

        public EnvInteractState CurrentEnvState => _envState;
        public float CurrentIkWeight => _ikWeightSpring.Value;
        public float CurrentPitchLean => _pitchLean.Value;
        public float CurrentRollBank => _rollBank.Value;

        public void Initialize(CharacterController controller)
        {
            _controller = controller;
            _model = controller != null ? controller.Model : null;
            _charTr = (controller != null && controller.CharacterContainer != null && controller.CharacterContainer.Transfrom != null)
                ? controller.CharacterContainer.Transfrom
                : transform;

            RefreshRig();

            // Calibrated Second-Order Dynamics parameters (f, zeta, r)
            _pitchLean = new SecondOrderFloat(3.1f, 0.58f, 1.35f, 0f);
            _rollBank = new SecondOrderFloat(2.9f, 0.62f, 1.15f, 0f);
            _lookDirSpring = new SecondOrderVec3(2.6f, 0.72f, 0.85f, _charTr.forward);
            _recoilSpring = new SecondOrderVec3(5.2f, 0.48f, 1.55f, Vector3.zero);
            _ikWeightSpring = new SecondOrderFloat(3.4f, 0.82f, 0.35f, 0f);
            _ikTargetSpring = new SecondOrderVec3(4.5f, 0.80f, 0.50f, _charTr.position + Vector3.up);
            _pelvisDropSpring = new SecondOrderFloat(5.8f, 0.82f, 0.45f, 0f);
            _leftFootOffsetSpring = new SecondOrderFloat(7.5f, 0.85f, 0.40f, 0f);
            _rightFootOffsetSpring = new SecondOrderFloat(7.5f, 0.85f, 0.40f, 0f);
            _leftFootNormalSpring = new SecondOrderVec3(5.5f, 0.85f, 0.35f, Vector3.up);
            _rightFootNormalSpring = new SecondOrderVec3(5.5f, 0.85f, 0.35f, Vector3.up);
            _footSoleCalibrated = false;
            _motionInit = false;
        }

        private void RefreshRig()
        {
            if (_charTr == null) return;
            _rig = LdoeHumanoidRig.Discover(_charTr);
        }

        public void InjectRecoilImpulse(float strength, Vector3 backwardLocalDir)
        {
            _recoilSpring.AddImpulse(backwardLocalDir * strength);
            _attackCooldownTimer = Mathf.Max(_attackCooldownTimer, 0.45f);
        }

        private void LateUpdate()
        {
            if (!LdoeVisualProfile.ProceduralPlayerEnabled) return;
            if (_controller == null || _model == null || _charTr == null) return;
            if (_model.IsDead) return;

            if (_rig == null || !_rig.HasSpine)
            {
                RefreshRig();
                if (_rig == null || !_rig.HasSpine) return;
            }

            float dt = Time.deltaTime;
            if (dt <= 1e-5f || dt > 0.25f) return;

            Vector3 pos = _charTr.position;
            Vector3 fwd = _charTr.forward;
            fwd.y = 0f;
            if (fwd.sqrMagnitude < 1e-4f) fwd = Vector3.forward;
            fwd.Normalize();
            Vector3 right = Vector3.Cross(Vector3.up, fwd).normalized;
            float yaw = Mathf.Atan2(fwd.x, fwd.z) * Mathf.Rad2Deg;

            if (!_motionInit || (pos - _prevPos).sqrMagnitude > 16f)
            {
                _prevPos = pos;
                _prevVel = Vector3.zero;
                _prevYaw = yaw;
                _pitchLean.Reset(0f);
                _rollBank.Reset(0f);
                _lookDirSpring.Reset(fwd);
                _recoilSpring.Reset(Vector3.zero);
                _ikWeightSpring.Reset(0f);
                _pelvisDropSpring.Reset(0f);
                _leftFootOffsetSpring.Reset(0f);
                _rightFootOffsetSpring.Reset(0f);
                _leftFootNormalSpring.Reset(Vector3.up);
                _rightFootNormalSpring.Reset(Vector3.up);
                _envState = EnvInteractState.Search;
                _motionInit = true;
                return;
            }

            // 1. Compute horizontal velocity, acceleration, and angular turn rate
            Vector3 vel = (pos - _prevPos) / dt;
            vel.y = 0f;
            Vector3 accel = (vel - _prevVel) / dt;
            float speed = vel.magnitude;
            float yawRate = Mathf.DeltaAngle(_prevYaw, yaw) / dt;

            _prevPos = pos;
            _prevVel = vel;
            _prevYaw = yaw;

            if (_attackCooldownTimer > 0f) _attackCooldownTimer -= dt;
            DetectPlayerAttackImpulse();

            // 2. Second-Order Locomotion Lean & Banking (t3ssel8r)
            float fwdAccel = Vector3.Dot(accel, fwd);
            float fwdSpeed = Vector3.Dot(vel, fwd);
            float targetPitch = Mathf.Clamp(fwdSpeed * 1.65f + fwdAccel * 0.55f, -11f, 13f);
            float targetRoll = Mathf.Clamp(-yawRate * 0.048f * Mathf.Clamp01(speed * 0.45f), -13f, 13f);

            // Subtle breathing when idle
            float breath = speed < 0.25f ? Mathf.Sin(Time.time * 2.1f) * 1.1f : 0f;

            float pitchDeg = _pitchLean.Update(dt, targetPitch + breath);
            float rollDeg = _rollBank.Update(dt, targetRoll);
            Vector3 recoil = _recoilSpring.Update(dt, Vector3.zero);

            // Apply spine dynamics across M_spine_1/2/3_jnt
            float totalPitch = pitchDeg + recoil.z;
            float totalRoll = rollDeg + recoil.x;
            float recoilYaw = recoil.y;

            if (_rig.Spine1 != null)
            {
                LdoeAnalyticalIK.ApplyAimAngles(_rig.Spine1, right, recoilYaw * 0.15f, totalPitch * 0.22f, totalRoll * 0.25f, fwd);
            }
            if (_rig.Spine2 != null)
            {
                LdoeAnalyticalIK.ApplyAimAngles(_rig.Spine2, right, recoilYaw * 0.35f, totalPitch * 0.42f, totalRoll * 0.40f, fwd);
            }
            if (_rig.Spine3 != null)
            {
                LdoeAnalyticalIK.ApplyAimAngles(_rig.Spine3, right, recoilYaw * 0.50f, totalPitch * 0.36f, totalRoll * 0.35f, fwd);
            }

            // 3. Multi-Aim Head & Upper Torso LookAt (iHeartGameDev + Second-Order)
            Vector3 desiredLookDir = ResolveLookDirection(pos, fwd, yawRate);
            Vector3 smoothLookDir = _lookDirSpring.Update(dt, desiredLookDir);
            if (smoothLookDir.sqrMagnitude > 1e-4f)
            {
                smoothLookDir.Normalize();
                Vector3 flatLook = new Vector3(smoothLookDir.x, 0f, smoothLookDir.z);
                if (flatLook.sqrMagnitude > 1e-4f)
                {
                    float lookYaw = Mathf.Clamp(Vector3.SignedAngle(fwd, flatLook.normalized, Vector3.up), -52f, 52f);
                    float lookPitch = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(smoothLookDir.y, -0.7f, 0.7f)) * Mathf.Rad2Deg, -20f, 22f);

                    // Counter-stabilize head slightly against spine pitch lean so gaze stays locked
                    float headStabilizePitch = -pitchDeg * 0.45f;

                    if (_rig.Spine3 != null)
                    {
                        LdoeAnalyticalIK.ApplyAimAngles(_rig.Spine3, right, lookYaw * 0.20f, 0f);
                    }
                    if (_rig.Neck != null)
                    {
                        LdoeAnalyticalIK.ApplyAimAngles(_rig.Neck, right, lookYaw * 0.35f, (lookPitch + headStabilizePitch) * 0.40f);
                    }
                    if (_rig.Head != null)
                    {
                        LdoeAnalyticalIK.ApplyAimAngles(_rig.Head, right, lookYaw * 0.45f, (lookPitch + headStabilizePitch) * 0.60f);
                    }
                }
            }

            // 4. Uncharted Environment Interaction State Machine + Two-Bone Arm IK (ONLY when hand is free!)
            UpdateEnvironmentHandIK(dt, pos, fwd, right, speed);

            // 5. Analytical Foot IK + Pelvis Height Adaptation on slopes, stairs & uneven ground
            UpdateFootIK(dt, pos, fwd, right, speed);
        }

        private void UpdateFootIK(float dt, Vector3 charPos, Vector3 fwd, Vector3 right, float speed)
        {
            if (!_rig.HasLeftLeg || !_rig.HasRightLeg) return;

            Vector3 lFootAnimPos = _rig.LeftFoot.position;
            Vector3 rFootAnimPos = _rig.RightFoot.position;

            // Auto-calibrate ankle-to-sole height once when standing so flat ground produces 0 vertical shift
            if (!_footSoleCalibrated && speed < 0.15f)
            {
                float avgAnkleH = ((lFootAnimPos.y - charPos.y) + (rFootAnimPos.y - charPos.y)) * 0.5f;
                if (avgAnkleH > 0.02f && avgAnkleH < 0.22f)
                {
                    _footSoleOffset = avgAnkleH;
                    _footSoleCalibrated = true;
                }
            }

            bool hitL = ProbeFootGround(lFootAnimPos, charPos.y, out float groundYL, out Vector3 normL);
            bool hitR = ProbeFootGround(rFootAnimPos, charPos.y, out float groundYR, out Vector3 normR);

            float rawDeltaL = hitL ? Mathf.Clamp(groundYL - charPos.y, -0.36f, 0.34f) : 0f;
            float rawDeltaR = hitR ? Mathf.Clamp(groundYR - charPos.y, -0.36f, 0.34f) : 0f;

            // Suppress micro-jitter on flat floors (< 1.5 cm)
            if (Mathf.Abs(rawDeltaL) < 0.015f) rawDeltaL = 0f;
            if (Mathf.Abs(rawDeltaR) < 0.015f) rawDeltaR = 0f;

            float smoothDeltaL = _leftFootOffsetSpring.Update(dt, rawDeltaL);
            float smoothDeltaR = _rightFootOffsetSpring.Update(dt, rawDeltaR);
            Vector3 smoothNormL = _leftFootNormalSpring.Update(dt, hitL ? normL : Vector3.up);
            Vector3 smoothNormR = _rightFootNormalSpring.Update(dt, hitR ? normR : Vector3.up);
            if (smoothNormL.sqrMagnitude > 1e-4f) smoothNormL.Normalize(); else smoothNormL = Vector3.up;
            if (smoothNormR.sqrMagnitude > 1e-4f) smoothNormR.Normalize(); else smoothNormR = Vector3.up;

            // Pelvis drop: lower hips to match the lower foot so legs never hyper-extend on slopes/steps
            float desiredPelvisDrop = Mathf.Min(0f, Mathf.Min(smoothDeltaL, smoothDeltaR));
            // Also slightly lift hips if BOTH feet stand on a raised step/rock
            if (smoothDeltaL > 0.02f && smoothDeltaR > 0.02f)
            {
                desiredPelvisDrop = Mathf.Min(smoothDeltaL, smoothDeltaR) * 0.75f;
            }
            float pelvisOffset = _pelvisDropSpring.Update(dt, desiredPelvisDrop);

            if (_rig.Spine1 != null && Mathf.Abs(pelvisOffset) > 0.002f)
            {
                Vector3 sp = _rig.Spine1.position;
                sp.y += pelvisOffset;
                _rig.Spine1.position = sp;
            }

            // Skip IK solve entirely when ground is completely flat and both feet are level (0 overhead!)
            bool needsSolveL = Mathf.Abs(smoothDeltaL) > 0.004f || Mathf.Abs(pelvisOffset) > 0.004f || smoothNormL.y < 0.996f;
            bool needsSolveR = Mathf.Abs(smoothDeltaR) > 0.004f || Mathf.Abs(pelvisOffset) > 0.004f || smoothNormR.y < 0.996f;

            if (needsSolveL)
            {
                SolveSingleFoot(_rig.LeftThigh, _rig.LeftShin, _rig.LeftFoot, lFootAnimPos, charPos.y, smoothDeltaL, smoothNormL, fwd, -right);
            }
            if (needsSolveR)
            {
                SolveSingleFoot(_rig.RightThigh, _rig.RightShin, _rig.RightFoot, rFootAnimPos, charPos.y, smoothDeltaR, smoothNormR, fwd, right);
            }
        }

        private void SolveSingleFoot(
            Transform thigh,
            Transform shin,
            Transform foot,
            Vector3 animFootPosWS,
            float charY,
            float groundDeltaY,
            Vector3 groundNormal,
            Vector3 fwd,
            Vector3 sideOut)
        {
            // Animator foot lift above flat ground (0 when planted, >0 during stride swing)
            float animLift = Mathf.Max(0f, animFootPosWS.y - (charY + _footSoleOffset));
            // Keep stride arc cleanly above the actual sloped ground underneath the foot
            Vector3 targetPos = new Vector3(
                animFootPosWS.x,
                charY + _footSoleOffset + groundDeltaY + animLift,
                animFootPosWS.z);

            // Knee pole hint strictly forward + slightly outward so knee never bends backward
            Vector3 kneePole = thigh.position + fwd * 0.90f + sideOut * 0.14f - Vector3.up * 0.15f;
            LdoeAnalyticalIK.SolveTwoBoneIK(thigh, shin, foot, targetPos, kneePole, 1.0f);

            // Conform foot angle to terrain slope when planted (fade slope alignment during high swing)
            float plantWeight = Mathf.Clamp01(1f - animLift * 5.0f);
            if (plantWeight > 0.05f && groundNormal.y < 0.998f)
            {
                Quaternion slopeRot = Quaternion.FromToRotation(Vector3.up, groundNormal);
                slopeRot.ToAngleAxis(out float ang, out Vector3 axis);
                if (ang > 32f)
                {
                    slopeRot = Quaternion.AngleAxis(32f, axis);
                }
                foot.rotation = Quaternion.Slerp(foot.rotation, slopeRot * foot.rotation, plantWeight * 0.85f);
            }
        }

        private bool ProbeFootGround(Vector3 footPosWS, float charY, out float groundY, out Vector3 groundNormal)
        {
            groundY = charY;
            groundNormal = Vector3.up;

            Vector3 rayOrigin = new Vector3(footPosWS.x, charY + 0.65f, footPosWS.z);
            int count = Physics.RaycastNonAlloc(rayOrigin, Vector3.down, _hitBuf, 1.35f, ~0, QueryTriggerInteraction.Ignore);
            float bestDist = float.MaxValue;
            bool found = false;

            for (int i = 0; i < count; i++)
            {
                RaycastHit h = _hitBuf[i];
                Collider col = h.collider;
                if (col == null) continue;
                if (col.transform.IsChildOf(_charTr) || _charTr.IsChildOf(col.transform)) continue;
                if (col is UnityEngine.CharacterController) continue;
                if (h.normal.y < 0.55f) continue;
                if (col.GetComponentInParent<CharacterController>() != null) continue;

                if (h.distance < bestDist)
                {
                    bestDist = h.distance;
                    groundY = h.point.y;
                    groundNormal = h.normal;
                    found = true;
                }
            }
            return found;
        }

        private void DetectPlayerAttackImpulse()
        {
            if (_controller == null || _controller.CharacterContainer == null) return;
            Animator anim = _controller.CharacterContainer.GetComponentInChildren<Animator>();
            if (anim == null || !anim.isActiveAndEnabled) return;

            int upperLayer = anim.layerCount > 1 ? 1 : 0;
            AnimatorStateInfo st = anim.GetCurrentAnimatorStateInfo(upperLayer);
            int hash = st.fullPathHash;
            if (hash != _lastAttackHash)
            {
                _lastAttackHash = hash;
                bool isAttack = st.IsTag("Attack") ||
                                st.IsName("Attack") ||
                                (_model != null && _model.EnemyTarget != null && _model.EnemyTarget.Item != null && st.normalizedTime < 0.25f && upperLayer > 0);
                if (isAttack)
                {
                    WeaponDescription w = _model != null ? _model.Weapon : null;
                    string wid = w != null && w.Id != null ? w.Id.ToLowerInvariant() : string.Empty;
                    bool isFirearm = IsFirearmWeapon(wid, w);
                    if (isFirearm)
                    {
                        float kick = (wid.Contains("shotgun") || wid.Contains("winchester")) ? 115f : 55f;
                        InjectRecoilImpulse(kick, new Vector3(UnityEngine.Random.Range(-0.18f, 0.18f), UnityEngine.Random.Range(-0.2f, 0.2f), -1f));
                    }
                    else
                    {
                        _attackCooldownTimer = Mathf.Max(_attackCooldownTimer, 0.55f);
                    }
                }
            }
        }

        private Vector3 ResolveLookDirection(Vector3 pos, Vector3 fwd, float yawRate)
        {
            Vector3 eyePos = pos + Vector3.up * 1.45f;

            // Priority 1: Locked enemy target
            ILocationObject enemyObj = _model.EnemyTarget != null ? _model.EnemyTarget.Item : null;
            if (enemyObj != null && enemyObj is CharacterModel enemyChar && !enemyChar.IsDead)
            {
                Vector3 toEnemy = (enemyChar.Position + Vector3.up * 1.25f) - eyePos;
                if (toEnemy.sqrMagnitude > 0.25f && toEnemy.sqrMagnitude < 144f)
                {
                    return toEnemy.normalized;
                }
            }

            // Priority 2: Nearest live hostile within 10m
            GameManager gm = GameManager.Instance;
            if (gm != null && gm.LocationsManager != null && gm.LocationsManager.Current != null)
            {
                var chars = gm.LocationsManager.Current.Characters;
                if (chars != null)
                {
                    float bestD2 = 100f;
                    Vector3 bestDir = Vector3.zero;
                    foreach (CharacterModel ch in chars)
                    {
                        if (ch == null || ch == _model || ch.IsDead || ch.IsPlayerCreated) continue;
                        Vector3 diff = ch.Position - pos;
                        diff.y = 0f;
                        float d2 = diff.sqrMagnitude;
                        if (d2 < bestD2 && d2 > 0.25f)
                        {
                            if (Vector3.Dot(fwd, diff.normalized) > -0.25f)
                            {
                                bestD2 = d2;
                                bestDir = ((ch.Position + Vector3.up * 1.25f) - eyePos).normalized;
                            }
                        }
                    }
                    if (bestDir.sqrMagnitude > 0.5f) return bestDir;
                }
            }

            // Priority 3: UseTarget (crate/workbench/door/resource within 4.5m)
            ILocationObject useObj = _model.UseTarget != null ? _model.UseTarget.Item : null;
            if (useObj is LocationObjectModel useLoc)
            {
                Vector3 toUse = (useLoc.Position + Vector3.up * 0.9f) - eyePos;
                if (toUse.sqrMagnitude > 0.25f && toUse.sqrMagnitude < 20.25f)
                {
                    if (Vector3.Dot(fwd, new Vector3(toUse.x, 0f, toUse.z).normalized) > 0.1f)
                    {
                        return toUse.normalized;
                    }
                }
            }

            // Default: slight turn-anticipation lead
            float leadYaw = Mathf.Clamp(yawRate * 0.08f, -24f, 24f);
            return Quaternion.AngleAxis(leadYaw, Vector3.up) * fwd;
        }

        private void CheckFreeHands(out bool leftFree, out bool rightFree)
        {
            leftFree = false;
            rightFree = false;

            if (_attackCooldownTimer > 0f) return;

            // Disable hand-to-wall brace when crouching/stealthing or carrying a heavy crate
            if (_model.States != null)
            {
                var stealth = _model.States["player_stealth"];
                if (stealth != null && stealth.Activated) return;
            }
            if (_model.DragBox != null && _model.DragBox.CellsCount() > 0)
            {
                foreach (var c in _model.DragBox.Cells)
                {
                    if (c != null && !c.IsEmpty()) return;
                }
            }

            // Also disable if actively locked onto a close enemy in combat
            if (_model.EnemyTarget != null && _model.EnemyTarget.Item is LocationObjectModel enemyLoc)
            {
                Vector3 diff = enemyLoc.Position - _model.Position;
                if (diff.sqrMagnitude < 16f) return;
            }

            WeaponDescription weapon = _model.Weapon;
            string wid = weapon != null && weapon.Id != null ? weapon.Id.ToLowerInvariant() : string.Empty;
            string act = weapon != null && weapon.AttackAction != null ? weapon.AttackAction.ToLowerInvariant() : string.Empty;

            // Unarmed (fists) -> BOTH hands are free!
            if (weapon == null || string.IsNullOrEmpty(wid) || wid.Contains("fist") || wid.Contains("hand") || wid == "default")
            {
                leftFree = _rig.HasLeftArm;
                rightFree = _rig.HasRightArm;
                return;
            }

            // 2-Handed weapons -> NEITHER hand is free!
            if (IsTwoHandedWeapon(wid, act))
            {
                return;
            }

            // 1-Handed weapon (in right hand) -> LEFT (off) hand is free!
            leftFree = _rig.HasLeftArm;
            rightFree = false;
        }

        private static bool IsFirearmWeapon(string wid, WeaponDescription w)
        {
            if (string.IsNullOrEmpty(wid)) return false;
            if (wid.Contains("glock") || wid.Contains("pistol") || wid.Contains("revolver") || wid.Contains("beretta") ||
                wid.Contains("colt") || wid.Contains("rifle") || wid.Contains("ak47") || wid.Contains("m16") ||
                wid.Contains("scar") || wid.Contains("vss") || wid.Contains("vintorez") || wid.Contains("uzi") ||
                wid.Contains("shotgun") || wid.Contains("winchester") || wid.Contains("minigun") || wid.Contains("granade") ||
                wid.Contains("grenade") || wid.Contains("flare") || wid.Contains("sniper") || wid.Contains("dragunov"))
            {
                return true;
            }
            string act = w != null && w.AttackAction != null ? w.AttackAction.ToLowerInvariant() : string.Empty;
            return act.Contains("range") || act.Contains("shot") || act.Contains("gun") || act.Contains("rifle") || act.Contains("pistol");
        }

        private static bool IsTwoHandedWeapon(string wid, string act)
        {
            if (wid.Contains("rifle") || wid.Contains("ak47") || wid.Contains("m16") || wid.Contains("scar") ||
                wid.Contains("vss") || wid.Contains("vintorez") || wid.Contains("shotgun") || wid.Contains("winchester") ||
                wid.Contains("minigun") || wid.Contains("granade") || wid.Contains("grenade") || wid.Contains("bow") ||
                wid.Contains("crossbow") || wid.Contains("harpoon") || wid.Contains("sniper") || wid.Contains("dragunov") ||
                wid.Contains("sledge") || wid.Contains("saw_blade") || wid.Contains("skull_crusher") || wid.Contains("shovel") ||
                wid.Contains("spear") || wid.Contains("paddle") || wid.Contains("hockey") || wid.Contains("golf") ||
                wid.Contains("sign") || wid.Contains("katana") || wid.Contains("dual") || wid.Contains("chainsaw") ||
                wid.Contains("heavy") || wid.Contains("hammer"))
            {
                return true;
            }
            return act.Contains("two_hand") || act.Contains("twohand") || act.Contains("heavy") ||
                   act.Contains("rifle") || act.Contains("shotgun") || act.Contains("bow") ||
                   act.Contains("minigun") || act.Contains("winchester") || act.Contains("dual");
        }

        private void UpdateEnvironmentHandIK(float dt, Vector3 pos, Vector3 fwd, Vector3 right, float speed)
        {
            CheckFreeHands(out bool leftFree, out bool rightFree);
            bool anyFree = leftFree || rightFree;

            if (!anyFree)
            {
                if (_envState != EnvInteractState.Search)
                {
                    _envState = EnvInteractState.Reset;
                }
            }

            Vector3 chestOrigin = pos + Vector3.up * 1.08f;
            const float probeRange = 0.78f;
            const float keepRange = 0.94f;
            const float probeRadius = 0.14f;

            _stateTimer += dt;

            switch (_envState)
            {
                case EnvInteractState.Search:
                {
                    _ikWeightSpring.Update(dt, 0f);
                    if (!anyFree) break;

                    float now = Time.time;
                    if (now < _nextEnvProbeTime) break;
                    _nextEnvProbeTime = now + 0.10f;

                    bool foundHit = false;
                    bool pickLeft = false;
                    Vector3 bestPoint = Vector3.zero;
                    Vector3 bestNormal = Vector3.up;
                    float bestDist = float.MaxValue;

                    if (leftFree && ProbeEnvSide(chestOrigin, (-right * 0.85f + fwd * 0.52f).normalized, probeRadius, probeRange, out Vector3 lp, out Vector3 ln, out float ld))
                    {
                        foundHit = true;
                        pickLeft = true;
                        bestPoint = lp;
                        bestNormal = ln;
                        bestDist = ld;
                    }
                    if (rightFree && ProbeEnvSide(chestOrigin, (right * 0.85f + fwd * 0.52f).normalized, probeRadius, probeRange, out Vector3 rp, out Vector3 rn, out float rd))
                    {
                        if (!foundHit || rd < bestDist)
                        {
                            foundHit = true;
                            pickLeft = false;
                            bestPoint = rp;
                            bestNormal = rn;
                            bestDist = rd;
                        }
                    }

                    if (foundHit)
                    {
                        _envUseLeftHand = pickLeft;
                        _lockedSurfacePoint = bestPoint + bestNormal * 0.045f;
                        _lockedSurfaceNormal = bestNormal;
                        Transform hand = pickLeft ? _rig.LeftHand : _rig.RightHand;
                        _ikTargetSpring.Reset(hand != null ? hand.position : _lockedSurfacePoint);
                        _envState = EnvInteractState.Approach;
                        _stateTimer = 0f;
                    }
                    break;
                }

                case EnvInteractState.Approach:
                case EnvInteractState.Touch:
                {
                    Transform shoulder = _envUseLeftHand ? _rig.LeftUpperArm : _rig.RightUpperArm;
                    if (shoulder == null || !(_envUseLeftHand ? leftFree : rightFree))
                    {
                        _envState = EnvInteractState.Reset;
                        break;
                    }

                    // Continuously slide contact point along the wall while walking past
                    Vector3 sideDir = _envUseLeftHand
                        ? (-right * 0.85f + fwd * 0.52f).normalized
                        : (right * 0.85f + fwd * 0.52f).normalized;

                    if (ProbeEnvSide(chestOrigin, sideDir, probeRadius, keepRange, out Vector3 hp, out Vector3 hn, out _))
                    {
                        _lockedSurfacePoint = hp + hn * 0.045f;
                        _lockedSurfaceNormal = hn;
                    }

                    Vector3 toTarget = _lockedSurfacePoint - shoulder.position;
                    float dist = toTarget.magnitude;
                    float sideDot = Vector3.Dot(toTarget.normalized, _envUseLeftHand ? -right : right);
                    float fwdDot = Vector3.Dot(toTarget.normalized, fwd);

                    if (dist > keepRange || dist < 0.16f || sideDot < 0.10f || fwdDot < -0.35f)
                    {
                        _envState = EnvInteractState.Reset;
                        _stateTimer = 0f;
                        break;
                    }

                    float targetWeight = _envState == EnvInteractState.Touch ? 0.88f : 0.82f;
                    float w = Mathf.Clamp01(_ikWeightSpring.Update(dt, targetWeight));
                    Vector3 smoothTarget = _ikTargetSpring.Update(dt, _lockedSurfacePoint);

                    if (_envState == EnvInteractState.Approach && w > 0.72f)
                    {
                        _envState = EnvInteractState.Touch;
                    }

                    ApplyArmIK(_envUseLeftHand, smoothTarget, fwd, right, w);
                    break;
                }

                case EnvInteractState.Reset:
                {
                    float w = Mathf.Clamp01(_ikWeightSpring.Update(dt, 0f));
                    Vector3 smoothTarget = _ikTargetSpring.Update(dt, _lockedSurfacePoint);
                    if (w > 0.02f)
                    {
                        ApplyArmIK(_envUseLeftHand, smoothTarget, fwd, right, w);
                    }
                    else
                    {
                        _ikWeightSpring.Reset(0f);
                        _envState = EnvInteractState.Search;
                        _stateTimer = 0f;
                    }
                    break;
                }
            }
        }

        private void ApplyArmIK(bool leftHand, Vector3 targetPosWS, Vector3 fwd, Vector3 right, float weight)
        {
            Transform upper = leftHand ? _rig.LeftUpperArm : _rig.RightUpperArm;
            Transform mid = leftHand ? _rig.LeftForearm : _rig.RightForearm;
            Transform tip = leftHand ? _rig.LeftHand : _rig.RightHand;
            if (upper == null || mid == null || tip == null) return;

            // Natural elbow pole hint: down, slightly backward, and outward
            Vector3 sideOut = leftHand ? -right : right;
            Vector3 poleHint = upper.position + (Vector3.down * 0.65f - fwd * 0.45f + sideOut * 0.35f);
            LdoeAnalyticalIK.SolveTwoBoneIK(upper, mid, tip, targetPosWS, poleHint, weight);
        }

        private bool ProbeEnvSide(Vector3 origin, Vector3 dir, float radius, float maxDist, out Vector3 hitPoint, out Vector3 hitNormal, out float hitDist)
        {
            hitPoint = Vector3.zero;
            hitNormal = Vector3.up;
            hitDist = float.MaxValue;

            int count = Physics.SphereCastNonAlloc(origin, radius, dir, _hitBuf, maxDist, ~0, QueryTriggerInteraction.Ignore);
            bool found = false;
            for (int i = 0; i < count; i++)
            {
                RaycastHit h = _hitBuf[i];
                Collider col = h.collider;
                if (col == null) continue;
                if (col.transform.IsChildOf(_charTr) || _charTr.IsChildOf(col.transform)) continue;
                if (col is UnityEngine.CharacterController) continue;
                // Only brace against near-vertical walls, cars, crates, trees (ignore flat floor/slopes)
                if (Mathf.Abs(h.normal.y) > 0.45f) continue;
                if (h.distance < 0.08f) continue;
                if (h.collider.GetComponentInParent<CharacterController>() != null) continue;

                if (h.distance < hitDist)
                {
                    hitDist = h.distance;
                    hitPoint = h.point;
                    hitNormal = h.normal;
                    found = true;
                }
            }
            return found;
        }
    }
}
