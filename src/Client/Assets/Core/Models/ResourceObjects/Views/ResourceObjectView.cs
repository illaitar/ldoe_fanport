// PORTED_CLASS: Assets.Core.Models.ResourceObjects.Views.ResourceObjectView
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.ResourceObjects.Views
{
    public class ResourceObjectView
    {
        public string Id { get; }
        public string Tool { get; }
        public string DisolveSound { get; }
        public List<string> Prefabs { get; }
        public List<string> Addressables { get; }
        public Vector2 Scale { get; }
        public Vector2 Rotation { get; }
        public Vector2 Translate { get; }
        public bool SetZoneA { get; }
        public string UseIcon { get; }
        public string CustomMapIcon { get; }
        public string CustomSceneLayerName { get; }

        // PORTED_RVA: 0x5c42f8c
        public ResourceObjectView(string id, IDictionary<string, object> node)
        {
            Id = id;
            Prefabs = node.GetStringList("prefabs");
            Addressables = node.GetStringList("addressables");
            Tool = node.GetString("tool", "");
            List<float> scaleList = node.GetFloatList("scale");
            Scale = new Vector2(scaleList[0], scaleList[1]);
            List<float> rotationList = node.GetFloatList("rotation");
            Rotation = new Vector2(rotationList[0], rotationList[1]);
            List<float> translateList = node.GetFloatList("translate");
            Translate = new Vector2(translateList[0], translateList[1]);
            SetZoneA = node.GetBool("set_zone_a", false);
            DisolveSound = node.GetString("disolve_sound", "");
            UseIcon = node.GetString("use_icon", "");
            CustomMapIcon = node.GetString("custom_minimap_icon", "");
            CustomSceneLayerName = node.GetString("custom_scene_layer_name", "");
        }

        // PORTED_RVA: 0x5c432cc
        private void DebugAddressables()
        {
        }
    }
}
