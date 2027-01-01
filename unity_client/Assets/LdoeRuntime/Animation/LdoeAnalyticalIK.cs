using System;
using UnityEngine;

namespace Ldoe.Runtime.Animation
{
    /// <summary>
    /// Cached unified bone references for LDOE survivor, human NPC, and zombie rigs
    /// (M_spine_1..3_jnt, M_neck_jnt, M_head_1_jnt, L/R_arm_0..3_jnt, L/R_leg_1..3_jnt).
    /// </summary>
    public sealed class LdoeHumanoidRig
    {
        public Transform Root;
        public Transform Spine1;
        public Transform Spine2;
        public Transform Spine3;
        public Transform Neck;
        public Transform Head;

        public Transform LeftClavicle;
        public Transform LeftUpperArm;
        public Transform LeftForearm;
        public Transform LeftHand;

        public Transform RightClavicle;
        public Transform RightUpperArm;
        public Transform RightForearm;
        public Transform RightHand;

        public Transform LeftThigh;
        public Transform LeftShin;
        public Transform LeftFoot;
        public Transform LeftToe;

        public Transform RightThigh;
        public Transform RightShin;
        public Transform RightFoot;
        public Transform RightToe;

        public bool HasSpine => Spine2 != null || Spine3 != null || Spine1 != null;
        public bool HasHead => Head != null || Neck != null;
        public bool HasLeftArm => LeftUpperArm != null && LeftForearm != null && LeftHand != null;
        public bool HasRightArm => RightUpperArm != null && RightForearm != null && RightHand != null;
        public bool HasLeftLeg => LeftThigh != null && LeftShin != null && LeftFoot != null;
        public bool HasRightLeg => RightThigh != null && RightShin != null && RightFoot != null;

        public static LdoeHumanoidRig Discover(Transform root)
        {
            if (root == null) return null;
            LdoeHumanoidRig rig = new LdoeHumanoidRig { Root = root };

            Transform[] all = root.GetComponentsInChildren<Transform>(true);
            for (int i = 0; i < all.Length; i++)
            {
                Transform t = all[i];
                if (t == null) continue;
                string n = t.name;
                if (string.IsNullOrEmpty(n)) continue;

                if (rig.Spine1 == null && Match(n, "M_spine_1_jnt", "spine_1", "pelvis", "hips")) rig.Spine1 = t;
                else if (rig.Spine2 == null && Match(n, "M_spine_2_jnt", "spine_2", "spine1", "spine")) rig.Spine2 = t;
                else if (rig.Spine3 == null && Match(n, "M_spine_3_jnt", "spine_3", "spine2", "chest")) rig.Spine3 = t;
                else if (rig.Neck == null && Match(n, "M_neck_jnt", "neck")) rig.Neck = t;
                else if (rig.Head == null && Match(n, "M_head_1_jnt", "head_1", "head")) rig.Head = t;
                else if (rig.LeftClavicle == null && Match(n, "L_arm_0_jnt", "leftshoulder", "l_clavicle")) rig.LeftClavicle = t;
                else if (rig.LeftUpperArm == null && Match(n, "L_arm_1_jnt", "leftarm", "l_upperarm")) rig.LeftUpperArm = t;
                else if (rig.LeftForearm == null && Match(n, "L_arm_2_jnt", "leftforearm", "l_forearm")) rig.LeftForearm = t;
                else if (rig.LeftHand == null && Match(n, "L_arm_3_jnt", "lefthand", "l_hand")) rig.LeftHand = t;
                else if (rig.RightClavicle == null && Match(n, "R_arm_0_jnt", "rightshoulder", "r_clavicle")) rig.RightClavicle = t;
                else if (rig.RightUpperArm == null && Match(n, "R_arm_1_jnt", "rightarm", "r_upperarm")) rig.RightUpperArm = t;
                else if (rig.RightForearm == null && Match(n, "R_arm_2_jnt", "rightforearm", "r_forearm")) rig.RightForearm = t;
                else if (rig.RightHand == null && Match(n, "R_arm_3_jnt", "righthand", "r_hand")) rig.RightHand = t;
                else if (rig.LeftThigh == null && Match(n, "L_leg_1_jnt", "leftupleg", "l_thigh")) rig.LeftThigh = t;
                else if (rig.LeftShin == null && Match(n, "L_leg_2_jnt", "leftleg", "l_shin", "l_calf")) rig.LeftShin = t;
                else if (rig.LeftFoot == null && Match(n, "L_leg_3_jnt", "leftfoot", "l_foot")) rig.LeftFoot = t;
                else if (rig.LeftToe == null && Match(n, "L_leg_4_jnt", "lefttoebase", "l_toe")) rig.LeftToe = t;
                else if (rig.RightThigh == null && Match(n, "R_leg_1_jnt", "rightupleg", "r_thigh")) rig.RightThigh = t;
                else if (rig.RightShin == null && Match(n, "R_leg_2_jnt", "rightleg", "r_shin", "r_calf")) rig.RightShin = t;
                else if (rig.RightFoot == null && Match(n, "R_leg_3_jnt", "rightfoot", "r_foot")) rig.RightFoot = t;
                else if (rig.RightToe == null && Match(n, "R_leg_4_jnt", "righttoebase", "r_toe")) rig.RightToe = t;
            }

            return rig;
        }

        private static bool Match(string name, string exact, string alt1, string alt2 = null, string alt3 = null)
        {
            if (string.Equals(name, exact, StringComparison.OrdinalIgnoreCase)) return true;
            if (name.IndexOf("cut", StringComparison.OrdinalIgnoreCase) >= 0) return false;
            if (name.IndexOf("sfx", StringComparison.OrdinalIgnoreCase) >= 0) return false;
            if (string.Equals(name, alt1, StringComparison.OrdinalIgnoreCase)) return true;
            if (alt2 != null && string.Equals(name, alt2, StringComparison.OrdinalIgnoreCase)) return true;
            if (alt3 != null && string.Equals(name, alt3, StringComparison.OrdinalIgnoreCase)) return true;
            return false;
        }
    }

    /// <summary>
    /// Pure-C# analytical Two-Bone IK + world-axis additive bone rotation helpers.
    /// Operates cleanly in LateUpdate on any Generic/Humanoid rig without requiring Animation Rigging package.
    /// </summary>
    public static class LdoeAnalyticalIK
    {
        /// <summary>
        /// Applies an additive rotation around a world-space axis (independent of Maya/Blender joint rest orientation).
        /// </summary>
        public static void ApplyWorldAdditiveRotation(Transform bone, Vector3 worldAxis, float degrees)
        {
            if (bone == null || Mathf.Abs(degrees) < 0.01f) return;
            float sq = worldAxis.sqrMagnitude;
            if (sq < 1e-6f) return;
            Quaternion delta = Quaternion.AngleAxis(degrees, worldAxis / Mathf.Sqrt(sq));
            bone.rotation = delta * bone.rotation;
        }

        /// <summary>
        /// Applies yaw (around world up) and pitch (around character right) to a bone cleanly.
        /// </summary>
        public static void ApplyAimAngles(Transform bone, Vector3 characterRight, float yawDeg, float pitchDeg, float rollDeg = 0f, Vector3 characterForward = default)
        {
            if (bone == null) return;
            Quaternion q = Quaternion.identity;
            if (Mathf.Abs(yawDeg) > 0.01f)
            {
                q = Quaternion.AngleAxis(yawDeg, Vector3.up) * q;
            }
            if (Mathf.Abs(pitchDeg) > 0.01f)
            {
                q = Quaternion.AngleAxis(pitchDeg, characterRight) * q;
            }
            if (Mathf.Abs(rollDeg) > 0.01f && characterForward.sqrMagnitude > 1e-4f)
            {
                q = Quaternion.AngleAxis(rollDeg, characterForward.normalized) * q;
            }
            bone.rotation = q * bone.rotation;
        }

        /// <summary>
        /// Analytical Law-of-Cosines Two-Bone IK (upper -> mid -> tip) blended smoothly by weight [0..1].
        /// </summary>
        public static void SolveTwoBoneIK(
            Transform upper,
            Transform mid,
            Transform tip,
            Vector3 targetPosWS,
            Vector3 poleHintWS,
            float weight)
        {
            if (weight <= 0.001f || upper == null || mid == null || tip == null) return;
            weight = Mathf.Clamp01(weight);

            Vector3 aPos = upper.position;
            Vector3 bPos = mid.position;
            Vector3 cPos = tip.position;

            Vector3 ab = bPos - aPos;
            Vector3 bc = cPos - bPos;
            Vector3 ac = cPos - aPos;
            Vector3 at = targetPosWS - aPos;

            float abLen = ab.magnitude;
            float bcLen = bc.magnitude;
            float acLen = ac.magnitude;
            if (abLen < 1e-4f || bcLen < 1e-4f || acLen < 1e-4f) return;

            float minDist = Mathf.Abs(abLen - bcLen) + 0.015f;
            float maxDist = (abLen + bcLen) * 0.992f;
            float atLen = Mathf.Clamp(at.magnitude, minDist, maxDist);
            if (at.sqrMagnitude < 1e-6f) return;
            Vector3 atDir = at.normalized;

            Quaternion origUpperRot = upper.rotation;
            Quaternion origMidRot = mid.rotation;

            // Current interior angles via Law of Cosines
            float curAngleA = LawOfCosinesAngle(abLen, acLen, bcLen);
            float curAngleB = LawOfCosinesAngle(abLen, bcLen, acLen);

            // Desired interior angles for target distance atLen
            float tgtAngleA = LawOfCosinesAngle(abLen, atLen, bcLen);
            float tgtAngleB = LawOfCosinesAngle(abLen, bcLen, atLen);

            // Bend axis perpendicular to current arm plane
            Vector3 bendAxis = Vector3.Cross(ab, bc);
            if (bendAxis.sqrMagnitude < 1e-6f)
            {
                bendAxis = Vector3.Cross(atDir, poleHintWS - aPos);
                if (bendAxis.sqrMagnitude < 1e-6f) bendAxis = Vector3.right;
            }
            bendAxis.Normalize();

            // 1. Adjust elbow bend (mid) and upper shoulder pitch to match target reach distance
            float dAngleA = (tgtAngleA - curAngleA) * Mathf.Rad2Deg;
            float dAngleB = (tgtAngleB - curAngleB) * Mathf.Rad2Deg;

            Quaternion upperRot = Quaternion.AngleAxis(dAngleA, bendAxis) * origUpperRot;
            // Recompute mid & tip direction after upper rotation
            Vector3 newAb = Quaternion.AngleAxis(dAngleA, bendAxis) * ab;
            Vector3 newBc = Quaternion.AngleAxis(dAngleA - dAngleB, bendAxis) * bc;
            Vector3 newAc = newAb + newBc;

            // 2. Swing the entire arm so A->C aligns with A->T
            if (newAc.sqrMagnitude > 1e-6f)
            {
                Quaternion swing = Quaternion.FromToRotation(newAc.normalized, atDir);
                upperRot = swing * upperRot;
                newAb = swing * newAb;
            }

            // 3. Twist around A->T axis so elbow points toward poleHintWS
            Vector3 curElbowProj = Vector3.ProjectOnPlane(newAb, atDir);
            Vector3 desiredElbowProj = Vector3.ProjectOnPlane(poleHintWS - aPos, atDir);
            if (curElbowProj.sqrMagnitude > 1e-5f && desiredElbowProj.sqrMagnitude > 1e-5f)
            {
                float twistDeg = Vector3.SignedAngle(curElbowProj, desiredElbowProj, atDir);
                Quaternion twist = Quaternion.AngleAxis(twistDeg, atDir);
                upperRot = twist * upperRot;
            }

            // Compute final mid world rotation preserving upper->mid delta
            Quaternion upperDelta = upperRot * Quaternion.Inverse(origUpperRot);
            Quaternion midRot = Quaternion.AngleAxis(-dAngleB, upperDelta * bendAxis) * (upperDelta * origMidRot);

            upper.rotation = Quaternion.Slerp(origUpperRot, upperRot, weight);
            mid.rotation = Quaternion.Slerp(origMidRot, midRot, weight);
        }

        private static float LawOfCosinesAngle(float sideA, float sideB, float oppositeC)
        {
            float denom = 2f * sideA * sideB;
            if (denom < 1e-6f) return 0f;
            float cosVal = Mathf.Clamp((sideA * sideA + sideB * sideB - oppositeC * oppositeC) / denom, -1f, 1f);
            return Mathf.Acos(cosVal);
        }
    }
}
