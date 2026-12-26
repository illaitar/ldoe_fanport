// PORTED_CLASS: Assets.Core.Models.Users.ObjectComponents.RoofPartsJson
using System.Collections.Generic;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Users.ObjectComponents
{
    public static class RoofPartsJson
    {
        public const string PartsKey = "parts";
        public const string PrefabKey = "prefab_addressables";

        // PORTED_RVA: 0x5fb7504
        public static List<RoofPart> Parse(IDictionary<string, object> descrNode)
        {
            List<RoofPart> list = new List<RoofPart>();
            foreach (object obj in descrNode.GetObjectList(PartsKey))
            {
                IDictionary<string, object> node = (IDictionary<string, object>)obj;
                Vector3 position = node.GetVector3("position", default(Vector3));
                Vector3 scale = node.GetVector3("scale", default(Vector3));
                list.Add(new RoofPart
                {
                    Position = position,
                    Scale = scale
                });
            }
            return list;
        }

        // PORTED_RVA: 0x5fb7980
        public static List<object> Emit(IReadOnlyList<RoofPart> parts)
        {
            List<object> list = new List<object>(parts.Count);
            foreach (RoofPart part in parts)
            {
                Dictionary<string, object> item = new Dictionary<string, object>
                {
                    ["position"] = Vector(part.Position),
                    ["scale"] = Vector(part.Scale)
                };
                list.Add(item);
            }
            return list;

            static List<object> Vector(Vector3 v)
            {
                return new List<object> { v.x, v.y, v.z };
            }
        }
    }
}
