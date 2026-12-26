// PORTED_CLASS: DigitalOpus.MB.Core.MB3_MeshCombinerSettings
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using UnityEngine;

namespace DigitalOpus.MB.Core
{
    [CreateAssetMenu(fileName = "MeshBakerSettings", menuName = "Mesh Baker/Mesh Baker Settings")]
    public class MB3_MeshCombinerSettings : ScriptableObject, MB_IMeshBakerSettingsHolder
    {
        public MB3_MeshCombinerSettingsData data;

        // PORTED_RVA: 0x8ce4494
        public MB_IMeshBakerSettings GetMeshBakerSettings()
        {
            return data;
        }

        // PORTED_RVA: 0x8ce449c
        public void GetMeshBakerSettingsAsSerializedProperty(out string propertyName, out Object targetObj)
        {
            targetObj = this;
            propertyName = "data";
        }

        // PORTED_RVA: 0x8ce4508
        public MB3_MeshCombinerSettings()
        {
        }
    }
}
