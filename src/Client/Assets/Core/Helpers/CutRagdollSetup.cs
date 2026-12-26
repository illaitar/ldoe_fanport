// PORTED_CLASS: Assets.Core.Helpers.CutRagdollSetup
namespace Assets.Core.Helpers
{
    [global::UnityEngine.ExecuteInEditMode]
    public class CutRagdollSetup : global::UnityEngine.MonoBehaviour
    {
        public bool ShowGizmos = true;
        public float GizmosLength = 0.25f;
        public global::Assets.Core.Helpers.RagdollForce[] RagdollForces = new global::Assets.Core.Helpers.RagdollForce[11];
        public global::Assets.Core.Helpers.CutLimb[] CutLimbs = new global::Assets.Core.Helpers.CutLimb[6];
        private global::Assets.Core.Game.Battle.Character.CharacterContainer _container;
        private bool _ragdoll;

        // PORTED_RVA: 0x5b4e19c
        public void Awake()
        {
            _container = GetComponent<global::Assets.Core.Game.Battle.Character.CharacterContainer>();
            _container.AnimatorController.Init(null, (global::Assets.Core.Models.Characters.CharacterGender)0);
        }

        // PORTED_RVA: 0x5b4e218
        public void OnEnable()
        {
            FillStrings();
        }

        // PORTED_RVA: 0x5b4e21c
        private void FillStrings()
        {
            RagdollForces[0] = new global::Assets.Core.Helpers.RagdollForce { Key = "head" };
            RagdollForces[1] = new global::Assets.Core.Helpers.RagdollForce { Key = "spine" };
            RagdollForces[2] = new global::Assets.Core.Helpers.RagdollForce { Key = "pelvis" };
            RagdollForces[3] = new global::Assets.Core.Helpers.RagdollForce { Key = "left_upper_arm" };
            RagdollForces[4] = new global::Assets.Core.Helpers.RagdollForce { Key = "left_forearm" };
            RagdollForces[5] = new global::Assets.Core.Helpers.RagdollForce { Key = "right_upper_arm" };
            RagdollForces[6] = new global::Assets.Core.Helpers.RagdollForce { Key = "right_forearm" };
            RagdollForces[7] = new global::Assets.Core.Helpers.RagdollForce { Key = "left_hips" };
            RagdollForces[8] = new global::Assets.Core.Helpers.RagdollForce { Key = "left_knee" };
            RagdollForces[9] = new global::Assets.Core.Helpers.RagdollForce { Key = "right_hips" };
            RagdollForces[10] = new global::Assets.Core.Helpers.RagdollForce { Key = "right_knee" };

            CutLimbs[0] = new global::Assets.Core.Helpers.CutLimb { Key = "head" };
            CutLimbs[1] = new global::Assets.Core.Helpers.CutLimb { Key = "left_arm" };
            CutLimbs[2] = new global::Assets.Core.Helpers.CutLimb { Key = "right_arm" };
            CutLimbs[3] = new global::Assets.Core.Helpers.CutLimb { Key = "left_leg" };
            CutLimbs[4] = new global::Assets.Core.Helpers.CutLimb { Key = "right_leg" };
            CutLimbs[5] = new global::Assets.Core.Helpers.CutLimb { Key = "chest" };
        }

        // PORTED_RVA: 0x5b4ea30
        public void Update()
        {
            if (global::UnityEngine.Application.isPlaying && global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Tab))
            {
                _ragdoll = !_ragdoll;
                global::UnityEngine.Vector3[] forces = new global::UnityEngine.Vector3[11];
                for (int i = 0; i < 11; i++)
                {
                    forces[i] = RagdollForces[i].Force;
                }

                bool[] cutLimbs = new bool[CutLimbs.Length];
                for (int i = 0; i < CutLimbs.Length; i++)
                {
                    cutLimbs[i] = CutLimbs[i].Cut;
                }

                _container.AnimatorController.SetRagdoll(_ragdoll, forces, cutLimbs);
            }

            if (global::UnityEngine.Application.isPlaying && global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Space))
            {
                if (transform.GetComponent<global::Assets.Core.Game.Battle.Character.CharacterAnimatorControllerWitch>() != null)
                {
                    global::System.Collections.Generic.List<global::UnityEngine.Vector3> leftForce = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
                    leftForce.Add(global::UnityEngine.Vector3.up * 3f);
                    leftForce.Add(global::UnityEngine.Vector3.forward * 5f);
                    global::System.Collections.Generic.List<global::UnityEngine.Vector3> rightForce = new global::System.Collections.Generic.List<global::UnityEngine.Vector3>();
                    rightForce.Add(global::UnityEngine.Vector3.up * 3f);
                    rightForce.Add(global::UnityEngine.Vector3.forward * 5f);
                    transform.GetComponent<global::Assets.Core.Game.Battle.Character.CharacterAnimatorControllerWitch>().CutHands(leftForce, rightForce, global::UnityEngine.Vector3.zero);
                }
            }
        }

        // PORTED_RVA: 0x5b4efd8
        public void OnDrawGizmos()
        {
            if (!ShowGizmos)
            {
                return;
            }

            global::UnityEngine.Gizmos.color = new global::UnityEngine.Color(1f, 0f, 1f, 1f);
            for (int i = 0; i < _container.AnimatorController.Ragdoll.Count && i < _container.AnimatorController.ControlledRagdollCount; i++)
            {
                global::UnityEngine.Collider collider = _container.AnimatorController.Ragdoll[i].GetComponent<global::UnityEngine.Collider>();
                if (collider != null)
                {
                    global::UnityEngine.Vector3 center;
                    if (collider is global::UnityEngine.CapsuleCollider capsule)
                    {
                        center = capsule.transform.TransformPoint(capsule.center);
                    }
                    else if (collider is global::UnityEngine.BoxCollider box)
                    {
                        center = box.transform.TransformPoint(box.center);
                    }
                    else if (collider is global::UnityEngine.SphereCollider sphere)
                    {
                        center = sphere.transform.TransformPoint(sphere.center);
                    }
                    else
                    {
                        continue;
                    }

                    global::UnityEngine.Vector3 end = center + RagdollForces[i].Force * GizmosLength;
                    global::UnityEngine.Gizmos.DrawLine(center, end);
                    global::UnityEngine.Gizmos.DrawSphere(end, 0.01f);
                }
            }
        }

        // PORTED_RVA: 0x5b4f28c
        public CutRagdollSetup()
        {
        }
    }
}
