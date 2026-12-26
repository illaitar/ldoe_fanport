// PORTED_CLASS: Assets.Core.Models.Builder.Building.TurretBuilding
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Collections;
using Assets.Core.Models.Characters;
using Assets.Core.Models.DomainSpecificLanguage.Requirement;
using Assets.Core.Models.Entity;
using Assets.Core.Models.TsNow;
using Assets.Core.Models.Users;
using Client.Models.References;
using Extensions;

namespace Assets.Core.Models.Builder.Building
{
    public class TurretBuilding : FurnitureBuilding<TurretBuildingDescription>, ICollectionBuilding
    {
        private string _avatarIndex;
        private readonly IRequirement _brokenRequirement;
        private readonly BuildingCollection _collection;

        // PORTED_RVA: 0x5ef5550
        public string AvatarIndex => _avatarIndex;

        // PORTED_RVA: 0x5ef5558
        public IBuildingCollection Collection => _collection;

        // PORTED_RVA: 0x5ef5560
        public TurretBuilding(string id, EntityContext context, TurretBuildingDescription description, ITsNow tsNow, IDictionary<string, object> initNode)
            : base(id, context, description, initNode)
        {
            _avatarIndex = initNode.GetString("avatar", string.Empty);
            IBuildingCollectionDescription collectionDescr = References.Instance.BuilderCollections[description.CollectionId];
            _collection = AddProperty("collection", new BuildingCollection(context, collectionDescr, initNode.TryGetNode("collection")));
            _collection.Changed += OnCollectionChanged;
            _brokenRequirement = References.Instance.Requirements[description.BrokenRequirement].Requirement;
        }

        // PORTED_RVA: 0x5ef5874
        private void OnCollectionChanged(IBuildingCollection collection)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5ef58bc
        public override void CreationInit()
        {
        }

        // PORTED_RVA: 0x5ef58c0
        public void SetAvatarIndex(string index)
        {
            CallChanged();
        }

        // PORTED_RVA: 0x5ef5908
        public void CreateAvatar(Player player, LocationModel locationModel)
        {
            CharacterModel character = locationModel.Characters.AddAvatar(_innerDescription.AvatarId, locationModel.GetWorldPosition(this), locationModel, player, RotationIndex, string.Empty);
            _avatarIndex = locationModel.Characters.GetIndex(character);
            CallChanged();
        }

        // PORTED_RVA: 0x5ef5a38
        public override void Serialize(ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            SerializeRotation(writer);
            writer.NextValue();
            SerializeCoords(writer);
            writer.NextValue();
            writer.WriteKeyValue("avatar", _avatarIndex);
            writer.NextValue();
            writer.WriteKeyValue("collection", _collection);
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5ef5da4
        public override bool CheckBroken(IEntity location)
        {
            CharacterModel character = location.Get<Characters.Characters>("characters").GetItem(_avatarIndex);
            return _brokenRequirement.Check(character, null);
        }
    }
}
