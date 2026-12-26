// PORTED_CLASS: I2.Loc.LocalizeTarget_UnityStandard_MeshRenderer

using UnityEngine;

namespace I2.Loc
{
    public class LocalizeTarget_UnityStandard_MeshRenderer : LocalizeTarget<MeshRenderer>
    {
        // PORTED_RVA: 0x8c8eeb4
        static LocalizeTarget_UnityStandard_MeshRenderer()
        {
            AutoRegister();
        }

        // PORTED_RVA: 0x8c8eeb8
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AutoRegister()
        {
            LocalizationManager.RegisterTarget(new LocalizeTargetDesc_Type<MeshRenderer, LocalizeTarget_UnityStandard_MeshRenderer>
            {
                Name = "MeshRenderer",
                Priority = 800
            });
        }

        // PORTED_RVA: 0x8c8ef7c
        public override eTermType GetPrimaryTermType(Localize cmp)
        {
            return eTermType.Mesh;
        }

        // PORTED_RVA: 0x8c8ef84
        public override eTermType GetSecondaryTermType(Localize cmp)
        {
            return eTermType.Material;
        }

        // PORTED_RVA: 0x8c8ef8c
        public override bool CanUseSecondaryTerm()
        {
            return true;
        }

        // PORTED_RVA: 0x8c8ef94
        public override bool AllowMainTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8ef9c
        public override bool AllowSecondTermToBeRTL()
        {
            return false;
        }

        // PORTED_RVA: 0x8c8efa4
        public override void GetFinalTerms(Localize cmp, string Main, string Secondary, out string primaryTerm, out string secondaryTerm)
        {
            if (mTarget == null)
            {
                primaryTerm = secondaryTerm = null;
            }
            else
            {
                MeshFilter filter = mTarget.GetComponent<MeshFilter>();
                if (filter == null || filter.sharedMesh == null)
                {
                    primaryTerm = null;
                }
                else
                {
                    primaryTerm = filter.sharedMesh.name;
                }
            }

            if (mTarget == null || mTarget.sharedMaterial == null)
            {
                secondaryTerm = null;
            }
            else
            {
                secondaryTerm = mTarget.sharedMaterial.name;
            }
        }

        // PORTED_RVA: 0x8c8f190
        public override void DoLocalize(Localize cmp, string mainTranslation, string secondaryTranslation)
        {
            Material newMat = cmp.GetSecondaryTranslatedObj<Material>(ref mainTranslation, ref secondaryTranslation);
            if (newMat != null && mTarget.sharedMaterial != newMat)
            {
                mTarget.material = newMat;
            }

            Mesh newMesh = cmp.FindTranslatedObject<Mesh>(mainTranslation);
            MeshFilter filter = mTarget.GetComponent<MeshFilter>();
            if (newMesh != null && filter.sharedMesh != newMesh)
            {
                filter.mesh = newMesh;
            }
        }

        // PORTED_RVA: 0x8c8f35c
        public LocalizeTarget_UnityStandard_MeshRenderer()
        {
        }
    }
}
