// PORTED_CLASS: Assets.Core.Models.Placement.PlacementGroupDescription
using System;
using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Models.DomainSpecificLanguage.Amount;
using Assets.Core.Models.Location;
using Extensions;

namespace Assets.Core.Models.Placement
{
    public sealed class PlacementGroupDescription : global::Assets.Core.Models.Description.Description
    {
        public IReadOnlyList<IPlacementCandidateDescription> Candidates { get; }
        public int GuaranteedCount { get; }
        public IAmount Count { get; }
        public List<BuilderPlaceDescription> Places { get; }
        public IReadOnlyList<string> ParseIssues { get; }

        // PORTED_RVA: 0x5cab9c4
        public PlacementGroupDescription(string id, IDictionary<string, object> descrNode) : base(id, descrNode)
        {
            Candidates = CreateCandidates(id, descrNode.TryGetNode("candidates"), out List<string> issues);
            GuaranteedCount = descrNode.GetInt("guaranteed_count", 0);
            Count = BuildTypedDescription<IAmount>(descrNode.GetValue("count", (object)1));
            Places = GetPlaces(id, descrNode.GetNodeList("places"), ref issues);
            ParseIssues = (IReadOnlyList<string>)issues ?? Array.Empty<string>();
        }

        // PORTED_RVA: 0x5cabc50
        private static List<IPlacementCandidateDescription> CreateCandidates(string groupId, IDictionary<string, object> rawEntries, out List<string> issues)
        {
            List<IPlacementCandidateDescription> candidates = new List<IPlacementCandidateDescription>(rawEntries.Count);
            issues = null;
            foreach (string key in rawEntries.Keys)
            {
                try
                {
                    IDictionary<string, object> node = rawEntries.GetNode(key);
                    string type = node.GetString("type", "");
                    if (!string.IsNullOrEmpty(type) && !FactoryManager.Factory.HasVariant<IPlacementCandidateDescription>(type))
                    {
                        DropCandidate(groupId, key, ref issues, "names type '" + type + "', which is not a placement candidate");
                        continue;
                    }
                    candidates.Add(FactoryManager.Factory.Build<IPlacementCandidateDescription>(type, key, node));
                }
                catch (Exception ex)
                {
                    DropCandidate(groupId, key, ref issues, string.Format("could not be read ({0})", ex));
                }
            }
            return candidates;
        }

        // PORTED_RVA: 0x5cac674
        private static void DropCandidate(string groupId, string key, ref List<string> issues, string reason)
        {
            AddIssue(groupId, ref issues, "candidates['" + key + "'] " + reason + ", so the candidate is dropped and the group draws from the rest");
        }

        // PORTED_RVA: 0x5cac8cc
        private static void ReportRotation(string groupId, int index, ref List<string> issues, int authored, int rotation)
        {
            AddIssue(groupId, ref issues, "places[" + index + "] sets rotation " + authored + ", which is outside 0..3 quarter turns, so it is read as " + rotation);
        }

        // PORTED_RVA: 0x5cac7c8
        private static void AddIssue(string groupId, ref List<string> issues, string message)
        {
            if (issues == null)
            {
                issues = new List<string>(1);
            }
            issues.Add(message);
        }

        // PORTED_RVA: 0x5cac3c4
        private static List<BuilderPlaceDescription> GetPlaces(string groupId, IList<IDictionary<string, object>> rawData, ref List<string> issues)
        {
            List<BuilderPlaceDescription> places = new List<BuilderPlaceDescription>(rawData.Count);
            for (int i = 0; i < rawData.Count; i++)
            {
                BuilderPlaceDescription place = new BuilderPlaceDescription(rawData[i], out int authored);
                if (authored != place.Rotation)
                {
                    ReportRotation(groupId, i, ref issues, authored, place.Rotation);
                }
                places.Add(place);
            }
            return places;
        }
    }
}
