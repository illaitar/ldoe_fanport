// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterAnimatorControllerTest
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    public class CharacterAnimatorControllerTest : global::UnityEngine.MonoBehaviour
    {
        public global::Assets.Core.Game.Battle.Character.CharacterContainer Container;
        private bool _ragdoll;

        // PORTED_RVA: 0x4ba2410
        public void Start()
        {
        }

        // PORTED_RVA: 0x4ba2414
        public void Update()
        {
            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Alpha1))
            {
                Container.AnimatorController.SetWeaponAsync(null);
                Container.AnimatorController.SetAttackSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Alpha2))
            {
                Container.AnimatorController.SetWeaponAsync("knife");
                Container.AnimatorController.SetAttackSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Alpha3))
            {
                Container.AnimatorController.SetWeaponAsync("sword");
                Container.AnimatorController.SetAttackSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Alpha4))
            {
                Container.AnimatorController.SetWeaponAsync("axe");
                Container.AnimatorController.SetAttackSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Alpha5))
            {
                Container.AnimatorController.SetWeaponAsync("pistol");
                Container.AnimatorController.SetAttackSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Alpha6))
            {
                Container.AnimatorController.SetWeaponAsync("scout_rifle");
                Container.AnimatorController.SetAttackSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Alpha7))
            {
                Container.AnimatorController.SetWeaponAsync("auto_rifle");
                Container.AnimatorController.SetAttackSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Alpha8))
            {
                Container.AnimatorController.SetWeaponAsync("hatchet");
                Container.AnimatorController.SetAttackSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Alpha9))
            {
                Container.AnimatorController.SetWeaponAsync("pickaxe");
                Container.AnimatorController.SetAttackSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.A))
            {
                Container.AnimatorController.Attack(1);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.Q))
            {
                Container.AnimatorController.SetTool(null);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.W))
            {
                Container.AnimatorController.SetTool("hatchet");
                Container.AnimatorController.SetGatherSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.E))
            {
                Container.AnimatorController.SetTool("pickaxe");
                Container.AnimatorController.SetGatherSpeed(1f);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.S))
            {
                Container.AnimatorController.Gather(0);
            }

            if (global::UnityEngine.Input.GetKey(global::UnityEngine.KeyCode.D))
            {
                Container.AnimatorController.Build();
            }

            if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Space))
            {
                Container.AnimatorController.StopActionStance(false);
            }

            if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.F1))
            {
            }

            if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.UpArrow))
            {
                Container.AnimatorController.StartHitReaction(global::UnityEngine.Vector3.forward);
            }

            if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.DownArrow))
            {
                Container.AnimatorController.StartHitReaction(global::UnityEngine.Vector3.back);
            }

            if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.LeftArrow))
            {
                Container.AnimatorController.StartHitReaction(global::UnityEngine.Vector3.left);
            }

            if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.RightArrow))
            {
                Container.AnimatorController.StartHitReaction(global::UnityEngine.Vector3.right);
            }

            if (global::UnityEngine.Input.GetKeyDown(global::UnityEngine.KeyCode.Tab))
            {
                _ragdoll = !_ragdoll;
                Container.AnimatorController.SetRagdoll(_ragdoll, null, null);
            }
        }

        // PORTED_RVA: 0x4ba2b50
        public CharacterAnimatorControllerTest()
        {
        }
    }
}
