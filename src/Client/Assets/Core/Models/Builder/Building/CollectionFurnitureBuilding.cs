// PORTED_CLASS: Assets.Core.Models.Builder.Building.CollectionFurnitureBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Location;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class CollectionFurnitureBuilding : FurnitureBuilding<CollectionFurnitureBuildingDescription>, ICollectionBuilding
    {
        private readonly IBuildingCollection _collection;

        // PORTED_RVA: 0x5ee8734
        public IBuildingCollection Collection => _collection;

        // PORTED_RVA: 0x5ee873c
        public CollectionFurnitureBuilding(string id, EntityContext context, CollectionFurnitureBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
            IBuildingCollectionDescription collectionDescription = context.References.BuilderCollections[description.CollectionId];
            BuildingCollection collection = new BuildingCollection(context, collectionDescription, initNode.TryGetNode("collection"));
            _collection = AddProperty("collection", collection);
            _collection.Changed += OnCollectionChanged;
            _collection.Completed += OnCollectionComplete;
        }

        // PORTED_RVA: 0x5ee89e8
        private void OnCollectionComplete(IBuildingCollection collection)
        {
            LocationDescription locationDescription = Context.Player.GlobalMapMovement.GetLocation();
            if (!Context.GlobalMap.TryGetLocation(locationDescription.Id, out LocationModel locationModel))
            {
                return;
            }

            Arguments.Arguments args = new Arguments.Arguments();
            args.AddEntity("location", locationModel);
            args.AddEntity("player", Context.Player);
            _innerDescription.CompleteCollectionReward.Award(this, args);
        }

        // PORTED_RVA: 0x5ee8b9c
        private void OnCollectionChanged(IBuildingCollection collection)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5ee8be4
        public override void CreationInit()
        {
        }

        // PORTED_RVA: 0x5ee8be8
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeRotation(writer);
            writer.NextValue();
            SerializeCoords(writer);
            writer.NextValue();
            writer.WriteKeyValue("collection", _collection);
            writer.WriteDictionaryEnd();
        }
    }
}
