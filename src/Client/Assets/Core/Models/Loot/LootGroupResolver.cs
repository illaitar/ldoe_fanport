// PORTED_CLASS: Assets.Core.Models.Loot.LootGroupResolver
using Assets.Core.Models.Location;
using Assets.Core.Models.Placement;
using Client.Models.References;

namespace Assets.Core.Models.Loot
{
    public static class LootGroupResolver
    {
        private const int _groupSalt = 6221079;
        private const int _poolSalt = 3952149;
        private const int _orderSalt = 1940227;
        private const string _orderKey = "placement_groups";

        // PORTED_RVA: 0x5cd8a90
        public static bool TryFindBadCandidate(IClientReferences references, PlacementGroupDescription group, out PlacementResolution resolution, out string candidateId)
        {
            candidateId = null;
            if (references == null || group == null)
            {
                resolution = new PlacementResolution(null, PlacementIssue.GroupIsEmpty);
                return true;
            }

            if (group.Candidates.Count == 0)
            {
                resolution = new PlacementResolution(null, PlacementIssue.CandidatesNotSet);
                return true;
            }

            for (int i = 0; i < group.Candidates.Count; i++)
            {
                IPlacementCandidateDescription candidate = group.Candidates[i];
                if (!candidate.TryPrepare(references))
                {
                    resolution = PlacementDiagnosis.Of(references, candidate);
                    candidateId = candidate.Id;
                    return true;
                }
            }

            resolution = new PlacementResolution(null, PlacementIssue.None);
            return false;
        }

        // PORTED_RVA: 0x5cd8e78
        public static int GroupSeed(string groupId, int locationSeed)
        {
            return SeedHash.Of(groupId, locationSeed ^ _groupSalt);
        }

        // PORTED_RVA: 0x5cd8e8c
        public static int PoolSeed(string groupId, int locationSeed)
        {
            return SeedHash.Of(groupId, locationSeed ^ _poolSalt);
        }

        // PORTED_RVA: 0x5cd8ea0
        public static int OrderSeed(int locationSeed)
        {
            return SeedHash.Of(_orderKey, locationSeed ^ _orderSalt);
        }

        // PORTED_RVA: 0x5cd8ef4
        public static string Report(in PlacementResolution resolution, string groupId, string candidateId)
        {
            string viewPart = resolution.View != null
                ? ", object '" + resolution.View.Id + "' of type '" + resolution.View.Type + "'"
                : string.Empty;
            string detailPart = !string.IsNullOrEmpty(resolution.Detail)
                ? " (" + resolution.Detail + ")"
                : string.Empty;
            return "candidate '" + candidateId + "' of loot group '" + groupId + "' is not placed: " + NameOf(resolution.Issue) + viewPart + detailPart;
        }

        // PORTED_RVA: 0x5cd930c
        private static string NameOf(PlacementIssue issue)
        {
            switch (issue)
            {
                case PlacementIssue.GroupIsEmpty:
                    return "the group is empty";
                case PlacementIssue.CandidatesNotSet:
                    return "the group sets no candidates";
                case PlacementIssue.ViewNotSet:
                    return "it names no object";
                case PlacementIssue.ViewNotFound:
                    return "its object is not among builder furnitures";
                case PlacementIssue.ViewHasNoInventory:
                    return "its object names no inventory that is in References";
                case PlacementIssue.ViewHasNoInitializer:
                    return "no furniture initializer is registered for its object type";
                case PlacementIssue.ViewHasNoBuildingDescription:
                    return "no building description is registered for its object type";
                case PlacementIssue.BuildingIsNotReadable:
                    return "its object cannot read the keys the candidate authors";
                case PlacementIssue.DragBoxNotFound:
                    return "its drag box is not among drag box objects";
                case PlacementIssue.CandidateTypeIsUnknown:
                    return "its type cannot be placed";
                default:
                    return "no issue";
            }
        }
    }
}
