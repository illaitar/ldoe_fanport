// PORTED_CLASS: Core.Sync.ViewDescriptions.SyncFollowStatViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Framework.Legacy.Core.Identified;
using UnityEngine;

namespace Core.Sync.ViewDescriptions
{
    [global::System.Serializable]
    public class SyncFollowStatViewDescription : IIdentified
    {
        [SerializeField]
        private string _id;

        [SerializeField]
        private int _criticalAmount;

        [SerializeField]
        private int _damageAmount;

        [SerializeField]
        private string _criticalTerm;

        [SerializeField]
        private string _damageTerm;

        public string Id => _id;
        public int CriticalAmount => _criticalAmount;
        public int DamageAmount => _damageAmount;
        public string CriticalTerm => _criticalTerm;
        public string DamageTerm => _damageTerm;

        public SyncFollowStatViewDescription()
        {
        }
    }
}
