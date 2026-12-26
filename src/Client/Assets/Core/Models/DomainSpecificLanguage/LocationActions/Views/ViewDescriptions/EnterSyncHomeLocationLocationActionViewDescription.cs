// PORTED_CLASS: Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions.EnterSyncHomeLocationLocationActionViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Extensions;

namespace Assets.Core.Models.DomainSpecificLanguage.LocationActions.Views.ViewDescriptions
{
    public class EnterSyncHomeLocationLocationActionViewDescription : SimpleLocationActionViewDescription
    {
        private readonly string _genderResource;
        private readonly IDictionary<string, string> _skinGroupsStats = new Dictionary<string, string>();
        private readonly global::Assets.Core.Sync.Utils.ReadOnlyList.IReadOnlyList<string> _emptySkinGroups;

        // PORTED_RVA: 0x466a8a4
        public string GenderResourceId => _genderResource;

        // PORTED_RVA: 0x466a8ac
        public IEnumerable<KeyValuePair<string, string>> SkinGroupsStats => _skinGroupsStats;

        // PORTED_RVA: 0x466a8b4
        public global::Assets.Core.Sync.Utils.ReadOnlyList.IReadOnlyList<string> EmptySkinGroups => _emptySkinGroups;

        // PORTED_RVA: 0x466a380
        public EnterSyncHomeLocationLocationActionViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            _genderResource = descrNode.GetString("gender_resource", string.Empty);
            IDictionary<string, object> node = descrNode.GetNode("skin_groups_stats");
            foreach (string key in node.Keys)
            {
                _skinGroupsStats.Add(key, node.GetString(key, string.Empty));
            }
            _emptySkinGroups = new global::Assets.Core.Sync.Utils.ReadOnlyList.ReadOnlyList<string>(descrNode.GetStringList("empty_skin_groups"));
        }
    }
}
