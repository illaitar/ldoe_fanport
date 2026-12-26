// PORTED_CLASS: Assets.Core.Models.Pets.Breeds.DogBreedDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using Assets.Core.Models.Description;
using Assets.Core.Models.Identified;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Pets.Breeds
{
    public class DogBreedDescription : TypedDescription, IDogBreedDescription, ITypedDescription, IDescription, IIdentified, ITyped
    {
        private readonly IDictionary<string, string> _uiControllerIds;
        private readonly IDictionary<string, Vector3> _uiControllerOffsets;

        // PORTED_RVA: 0x5cba80c
        public int BreedNumber { get; }

        // PORTED_RVA: 0x5cba814
        public string PrefabBundle { get; }

        // PORTED_RVA: 0x5cba81c
        public string PuppyPrefabBundle { get; }

        // PORTED_RVA: 0x5cba824
        public int DefaultCollarIndex { get; }

        // PORTED_RVA: 0x5cba82c
        public DogBreedDescription(string id, IDictionary<string, object> descrNode)
            : base(id, descrNode)
        {
            BreedNumber = descrNode.GetInt("breed_number", 0);
            PrefabBundle = descrNode.GetString("prefab_bundle", "");
            PuppyPrefabBundle = descrNode.GetString("puppy_prefab_bundle", "");
            DefaultCollarIndex = descrNode.GetInt("default_collar_index", -1);
            _uiControllerIds = descrNode.TryGetDictionary("ui_controller_ids");
            _uiControllerOffsets = new Descriptions<Vector3>();
            foreach (KeyValuePair<string, object> pair in descrNode.TryGetNode("ui_controller_offsets"))
            {
                IList<object> list = (IList<object>)pair.Value;
                _uiControllerOffsets[pair.Key] = new Vector3(
                    Convert.ToSingle(list[0]),
                    Convert.ToSingle(list[1]),
                    Convert.ToSingle(list[2]));
            }
        }

        // PORTED_RVA: 0x5cbaefc
        private void DebugAddressables()
        {
        }

        // PORTED_RVA: 0x5cbaf00
        public string GetUiControllerId(string petType)
        {
            return _uiControllerIds[petType];
        }

        // PORTED_RVA: 0x5cbafa8
        public Vector3 GetUiControllerOffset(string petType)
        {
            return _uiControllerOffsets[petType];
        }
    }
}
