// PORTED_CLASS: Core.Sync.ViewDescriptions.SyncPoolItemViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Framework.Legacy.Core.Identified;
using UnityEngine;

namespace Core.Sync.ViewDescriptions
{
    [global::System.Serializable]
    public class SyncPoolItemViewDescription : IIdentified
    {
        [SerializeField]
        private string _id;

        [Space]
        [SerializeField]
        private string _parentPath;

        [SerializeField]
        private bool _isLocalPool;

        [SerializeField]
        private Vector3 _offset;

        [SerializeField]
        private string _addressables;

        public string Id => _id;
        public string ParentPath => _parentPath;
        public bool IsLocalPool => _isLocalPool;
        public Vector3 Offset => _offset;
        public string Addressables => _addressables;

        public SyncPoolItemViewDescription()
        {
            _parentPath = "Location";
            _isLocalPool = true;
            _offset = new Vector3(0f, 10000f, 0f);
        }
    }
}
