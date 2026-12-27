// PORTED_CLASS: Core.Sync.ViewDescriptions.ClanRankViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Framework.Legacy.Core.Identified;
using UnityEngine;

namespace Core.Sync.ViewDescriptions
{
    [global::System.Serializable]
    public class ClanRankViewDescription : IIdentified
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private string _term;

        [SerializeField]
        private string _descriptionTerm;

        [SerializeField]
        private int _sortedPosition;

        public string Id => _id;
        public string Term => _term;
        public string DescriptionTerm => _descriptionTerm;
        public int SortedPosition => _sortedPosition;

        public ClanRankViewDescription()
        {
        }
    }
}
