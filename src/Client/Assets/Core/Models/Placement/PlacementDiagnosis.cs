// PORTED_CLASS: Assets.Core.Models.Placement.PlacementDiagnosis
using Assets.Core.Factory;
using Assets.Core.Models.Builder.Building;
using Assets.Core.Models.Location;
using Assets.Core.Models.Location.FurnitureInitializer;
using Assets.Core.Models.Loot;
using Client.Models.References;

namespace Assets.Core.Models.Placement
{
    public static class PlacementDiagnosis
    {
        // PORTED_RVA: 0x5cab28c
        public static string Describe(IClientReferences references, IPlacementCandidateDescription candidate, string groupId)
        {
            PlacementResolution resolution = Of(references, candidate);
            return LootGroupResolver.Report(in resolution, groupId, candidate?.Id);
        }

        // PORTED_RVA: 0x5cab38c
        public static PlacementResolution Of(IClientReferences references, IPlacementCandidateDescription candidate)
        {
            if (references == null || candidate == null)
            {
                return new PlacementResolution(null, PlacementIssue.GroupIsEmpty);
            }
            if (candidate is DragBoxCandidate dragBox)
            {
                return OfDragBox(references, dragBox);
            }
            if (candidate is BuilderFurnitureCandidate furniture)
            {
                return OfFurniture(references, furniture);
            }
            return new PlacementResolution(null, PlacementIssue.CandidateTypeIsUnknown);
        }

        // PORTED_RVA: 0x5cab498
        private static PlacementResolution OfDragBox(IClientReferences references, DragBoxCandidate dragBox)
        {
            if (references.DragBoxes == null || !references.DragBoxes.ContainsKey(dragBox.DragBoxId))
            {
                return new PlacementResolution(null, PlacementIssue.DragBoxNotFound);
            }
            return new PlacementResolution(null, PlacementIssue.None);
        }

        // PORTED_RVA: 0x5cab600
        private static PlacementResolution OfFurniture(IClientReferences references, BuilderFurnitureCandidate furniture)
        {
            if (string.IsNullOrEmpty(furniture.ObjectId))
            {
                return new PlacementResolution(null, PlacementIssue.ViewNotSet);
            }
            if (!references.BuilderFurnitures.TryGetValue(furniture.ObjectId, out IFurnitureBuildingDescription view))
            {
                return new PlacementResolution(null, PlacementIssue.ViewNotFound);
            }
            if (!FactoryManager.Factory.HasVariant<IFurnitureInitializer>(view.Type))
            {
                return new PlacementResolution(view, PlacementIssue.ViewHasNoInitializer);
            }
            if (view is IContainerFurnitureBuildingDescription container && !BuilderFurnitureCandidate.HasInventory(references, container))
            {
                return new PlacementResolution(view, PlacementIssue.ViewHasNoInventory);
            }
            if (furniture.Building == null)
            {
                if (FactoryManager.Factory.HasVariant<IBuildingFurnitureLocationDescription>(view.Type))
                {
                    return new PlacementResolution(view, PlacementIssue.BuildingIsNotReadable, furniture.BuildError);
                }
                return new PlacementResolution(view, PlacementIssue.ViewHasNoBuildingDescription);
            }
            return new PlacementResolution(view, PlacementIssue.None);
        }
    }
}
