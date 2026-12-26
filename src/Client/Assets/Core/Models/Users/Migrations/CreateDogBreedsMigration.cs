// PORTED_CLASS: Assets.Core.Models.Users.Migrations.CreateDogBreedsMigration
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.Pets.Breeds;
using Extensions;

namespace Assets.Core.Models.Users.Migrations
{
    public class CreateDogBreedsMigration : Migration
    {
        private readonly IDictionary<string, object> _avatars;

        // PORTED_RVA: 0x5fe4088
        public CreateDogBreedsMigration(IDictionary<string, object> node, MigrationContext context) : base(node, context)
        {
            _avatars = node.GetNode("avatars");
        }

        // PORTED_RVA: 0x5fe4108
        public override void Migrate(IDictionary<string, object> node)
        {
            var locations = node.GetOrCreateNode("locations");
            var breeds = Context.References.DogBreeds;
            foreach (var locKey in locations.Keys)
            {
                var items = locations.GetOrCreateNode(locKey).GetOrCreateNode("characters").GetOrCreateNode("items");
                foreach (var charKey in items.Keys)
                {
                    ChangeCharacterBreed(breeds, items.GetOrCreateNode(charKey));
                }
            }
        }

        // PORTED_RVA: 0x5fe4798
        private void ChangeCharacterBreed(DogBreeds breeds, IDictionary<string, object> characterNode)
        {
            string descriptionId = characterNode.GetString("description_id", "");
            var avatarNode = _avatars.TryGetNode(descriptionId);
            if (avatarNode == EmptyRaw.Default)
            {
                return;
            }
            characterNode["description_id"] = avatarNode.GetString("avatar", "");
            var stats = characterNode.GetOrCreateNode("item").GetNode("stats");
            var breed = breeds.GetBreed(avatarNode.GetString("breed", ""));
            var breedNode = new Dictionary<string, object>();
            breedNode.Add("amount", breed.BreedNumber);
            stats["breed"] = breedNode;
        }
    }
}
