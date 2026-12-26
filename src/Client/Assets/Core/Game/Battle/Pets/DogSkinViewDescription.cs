// PORTED_CLASS: Assets.Core.Game.Battle.Pets.DogSkinViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Extensions;
using Assets.Core.Models.Description;

namespace Assets.Core.Game.Battle.Pets
{
    public class DogSkinViewDescription : Description
    {
        private Dictionary<int, DogBodyParts> _bodyPartByBreed = new Dictionary<int, DogBodyParts>();

        // PORTED_RVA: 0x4a7e0f4
        public DogSkinViewDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            foreach (IDictionary<string, object> node in descrNode.GetNodeList("body_part_by_breed"))
            {
                int body = node.GetInt("body_index", -1);
                int chest = node.GetInt("chest_index", -1);
                int neck = node.GetInt("neck_index", -1);
                _bodyPartByBreed.Add(node.GetInt("breed_number", 0), new DogBodyParts(body, chest, neck));
            }
        }

        // PORTED_RVA: 0x4a7e52c
        public DogBodyParts GetBodyPartsByBreed(int breed)
        {
            if (_bodyPartByBreed.TryGetValue(breed, out DogBodyParts result))
            {
                return result;
            }
            return new DogBodyParts(-1, -1, -1);
        }
    }
}
