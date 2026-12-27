// PORTED_CLASS: Core.Sync.ViewDescriptions.SyncMinimapViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using UnityEngine;

namespace Core.Sync.ViewDescriptions
{
    [CreateAssetMenu(fileName = "SyncMinimapViewDescription", menuName = "ScriptableObjects/SyncMinimapViewDescription")]
    public class SyncMinimapViewDescription : ScriptableObject, ISerializationCallbackReceiver
    {
        [SerializeField]
        private List<MinimapIconViewDescription> _list;

        private readonly Dictionary<string, MinimapIconViewDescription> _views;

        public void OnBeforeSerialize()
        {
        }

        public void OnAfterDeserialize()
        {
            _views.Clear();
            if (_list == null)
            {
                return;
            }

            foreach (MinimapIconViewDescription item in _list)
            {
                if (item != null && item.Id != null)
                {
                    _views[item.Id] = item;
                }
            }
        }

        public Mesh GetMesh(string id)
        {
            if (id != null && _views.TryGetValue(id, out MinimapIconViewDescription desc) && desc != null)
            {
                return desc.Mesh;
            }

            return null;
        }

        public SyncMinimapViewDescription()
        {
            _views = new Dictionary<string, MinimapIconViewDescription>();
        }
    }
}
