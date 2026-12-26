// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.WeaponGenerationChecker
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class WeaponGenerationChecker : global::UnityEngine.MonoBehaviour
    {
        public global::Assets.Core.Game.Battle.Equipment.WeaponGenerationController WeaponGenerationController;
        public global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView WeaponGenerationView;
        public bool GenerateSfx = true;
        [global::UnityEngine.HideInInspector]
        public string WeaponId;
        [global::UnityEngine.HideInInspector]
        public global::System.Collections.Generic.Dictionary<string, string> Modules = new global::System.Collections.Generic.Dictionary<string, string>();
        [global::UnityEngine.HideInInspector]
        public int WeaponIdIndex;
        [global::UnityEngine.HideInInspector]
        public int[] ModuleIdIndexes = new int[0];
        [global::UnityEngine.HideInInspector]
        public bool AutoGenerate;

        // PORTED_RVA: 0x4aaf638
        public void Generate()
        {
            var data = new global::Assets.Core.Game.Battle.Equipment.WeaponGenerationData(WeaponId, Modules, string.Empty);
            var views = new global::System.Collections.Generic.List<global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>>
            {
                new global::System.Collections.Generic.KeyValuePair<global::Assets.Core.Game.Battle.Equipment.WeaponGenerationView, bool>(WeaponGenerationView, GenerateSfx)
            };
            WeaponGenerationController.GenerateWeapon(views, data, true);
        }

        // PORTED_RVA: 0x4aafa2c
        public void PlaySfx()
        {
            if (WeaponGenerationView.WeaponContainer != null)
            {
                if (WeaponGenerationView.WeaponContainer.WeaponAttackSfx != null)
                {
                    WeaponGenerationView.WeaponContainer.WeaponAttackSfx.Activate(false, global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.zero);
                }

                if (WeaponGenerationView.WeaponContainer.WeaponBulletShellSfx != null)
                {
                    WeaponGenerationView.WeaponContainer.WeaponBulletShellSfx.Activate(false, global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.zero);
                }

                if (WeaponGenerationView.WeaponContainer.WeaponStartAttackSfx != null)
                {
                    WeaponGenerationView.WeaponContainer.WeaponStartAttackSfx.Activate(false, global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.zero);
                }

                if (WeaponGenerationView.WeaponContainer.WeaponSpellSfx != null)
                {
                    WeaponGenerationView.WeaponContainer.WeaponSpellSfx.Activate(false, global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.zero);
                }

                if (WeaponGenerationView.WeaponContainer.WeaponHitSfx != null)
                {
                    WeaponGenerationView.WeaponContainer.WeaponHitSfx.Activate(false, global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.zero);
                }

                if (WeaponGenerationView.WeaponContainer.WeaponBreakSfx != null)
                {
                    WeaponGenerationView.WeaponContainer.WeaponBreakSfx.Activate(false, global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.zero);
                }
            }

            if (WeaponGenerationView.ToolContainer != null)
            {
                if (WeaponGenerationView.ToolContainer.ToolBreakSfx != null)
                {
                    WeaponGenerationView.ToolContainer.ToolBreakSfx.Activate(false, global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.zero);
                }

                if (WeaponGenerationView.ToolContainer.ToolWorkSfx != null)
                {
                    WeaponGenerationView.ToolContainer.ToolWorkSfx.Activate(false, global::UnityEngine.Vector3.zero, global::UnityEngine.Vector3.zero);
                }
            }
        }

        // PORTED_RVA: 0x4ab0024
        public WeaponGenerationChecker()
        {
        }
    }
}
