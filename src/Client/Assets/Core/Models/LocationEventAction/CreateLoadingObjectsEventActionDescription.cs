// PORTED_CLASS: Assets.Core.Models.LocationEventAction.CreateLoadingObjectsEventActionDescription
using System;
using System.Collections.Generic;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Entity;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;
using UnityEngine;

namespace Assets.Core.Models.LocationEventAction
{
    public class CreateLoadingObjectsEventActionDescription : AsyncLocationEventActionDescription
    {
        private readonly string _addressablesLink;
        private readonly string _loadingObjectsType;
        private readonly int _decorationsPerFrame;
        private readonly Vector3 _place;
        private readonly string _sceneName;
        private readonly List<int> _acceptableLayers;
        private readonly int _defaultLayer;
        private readonly KeyValuePair<string, object>[] _additionalParams;

        // PORTED_RVA: 0x5cdd628
        public CreateLoadingObjectsEventActionDescription(IDictionary<string, object> descrNode)
            : base(descrNode)
        {
            _addressablesLink = descrNode.GetString("addressables_link", "");
            _loadingObjectsType = descrNode.GetString("loading_objects_type", "");
            _decorationsPerFrame = descrNode.GetInt("decorations_per_frame", 5);
            _place = descrNode.GetVector3("place", Vector3.zero);
            _sceneName = descrNode.GetString("scene_name", "Battle");
            _acceptableLayers = descrNode.GetIntList("acceptable_layers");
            if (_acceptableLayers.Count == 0)
            {
                _acceptableLayers = new List<int> { 30, 31 };
            }
            _defaultLayer = descrNode.GetInt("default_layer", 31);
            _additionalParams = BuildParams(descrNode.TryGetNode("additional_params"));
        }

        // PORTED_RVA: 0x5cdde58
        protected override IAwaiter<Unit> OnAsyncMake(IEntity player, IEntity location, IArguments arguments)
        {
            LocationModel locationModel = (LocationModel)location;
            Dictionary<string, object> dictionary = BuildParamsDictionary(_additionalParams);
            dictionary["place"] = _place;
            dictionary["scene_name"] = _sceneName;
            dictionary["acceptable_layers"] = _acceptableLayers;
            dictionary["default_layer"] = _defaultLayer;
            return locationModel.DynamicLoadingObjectsModel.AsyncLoad(_loadingObjectsType, _addressablesLink, _decorationsPerFrame, dictionary);
        }

        // PORTED_RVA: 0x5cdd9c0
        private static KeyValuePair<string, object>[] BuildParams(IDictionary<string, object> node)
        {
            if (node.Count == 0)
            {
                return Array.Empty<KeyValuePair<string, object>>();
            }
            KeyValuePair<string, object>[] array = new KeyValuePair<string, object>[node.Count];
            int num = 0;
            foreach (KeyValuePair<string, object> item in node)
            {
                array[num++] = new KeyValuePair<string, object>(item.Key, RawNodeDetacher.DetachRawValue(item.Value));
            }
            return array;
        }

        // PORTED_RVA: 0x5cde004
        private static Dictionary<string, object> BuildParamsDictionary(KeyValuePair<string, object>[] entries)
        {
            Dictionary<string, object> dictionary = new Dictionary<string, object>((entries?.Length ?? 0) + 4);
            if (entries != null)
            {
                for (int i = 0; i < entries.Length; i++)
                {
                    dictionary[entries[i].Key] = entries[i].Value;
                }
            }
            return dictionary;
        }
    }
}
