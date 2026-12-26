// PORTED_CLASS: Assets.Core.Game.Battle.Character.CharacterRagdollLayerChangerTest
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Character
{
    [global::UnityEngine.ExecuteInEditMode]
    public class CharacterRagdollLayerChangerTest : global::UnityEngine.MonoBehaviour
    {
        public string FromLayer = "Ragdoll";
        public string ToLayer = "EnemyRagdoll";
        public bool ChangeLayer;

        // PORTED_RVA: 0x4bbcc94
        public void Update()
        {
            if (!ChangeLayer)
            {
                return;
            }

            int from = global::UnityEngine.LayerMask.NameToLayer(FromLayer);
            int to = global::UnityEngine.LayerMask.NameToLayer(ToLayer);
            global::UnityEngine.Transform[] children = GetComponentsInChildren<global::UnityEngine.Transform>();
            for (int i = 0; i < children.Length; i++)
            {
                if (children[i].gameObject.layer == from)
                {
                    children[i].gameObject.layer = to;
                }
            }

            ChangeLayer = false;
        }

        // PORTED_RVA: 0x4bbcda0
        public CharacterRagdollLayerChangerTest()
        {
        }
    }
}
