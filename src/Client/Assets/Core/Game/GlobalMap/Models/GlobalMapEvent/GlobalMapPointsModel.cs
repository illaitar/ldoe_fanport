// PORTED_CLASS: Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsModel
using Extensions;

namespace Assets.Core.Game.GlobalMap.Models.GlobalMapEvent
{
    public class GlobalMapPointsModel : global::Assets.Core.Models.Model.IModel, global::Assets.Core.Models.SerializableModels.ISerializableObject
    {
        private const string EventLocationTypeStr = "event";
        private readonly string _globalMapId;
        private readonly global::System.Collections.Generic.HashSet<int> _occupiedPoints = new global::System.Collections.Generic.HashSet<int>();
        private readonly global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsDescription _description;
        private readonly global::System.Collections.Generic.Dictionary<string, int> _locationAssociations = new global::System.Collections.Generic.Dictionary<string, int>();

        // PORTED_RVA: 0x484a650
        // PORTED_RVA: 0x484a6ec
        public event global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsHandler Changed;

        public bool IsSerializable
        {
            // PORTED_RVA: 0x484a788
            get => true;
        }

        // PORTED_RVA: 0x484a790
        public GlobalMapPointsModel(string globalMapId, global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsDescription description, global::System.Collections.Generic.IDictionary<string, object> initNode)
        {
            _globalMapId = globalMapId;
            _description = description;
            global::System.Collections.Generic.IDictionary<string, object> locationAssociationsNode = initNode.TryGetNode("location_associations");
            foreach (global::System.Collections.Generic.KeyValuePair<string, object> pair in locationAssociationsNode)
            {
                int pointId = locationAssociationsNode.GetInt(pair.Key, 0);
                _locationAssociations[pair.Key] = pointId;
                _occupiedPoints.Add(pointId);
            }
        }

        // PORTED_RVA: 0x484abcc
        public void AssociateLocation(global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription location, int pointId)
        {
            _locationAssociations[location.Id] = pointId;
            _occupiedPoints.Add(pointId);
            CallChanged();
        }

        // PORTED_RVA: 0x4848df8
        public void FreeLocation(global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription location)
        {
            if (_locationAssociations.TryGetValue(location.Id, out int pointId))
            {
                _locationAssociations.Remove(location.Id);
                _occupiedPoints.Remove(pointId);
                CallChanged();
            }
        }

        // PORTED_RVA: 0x48370cc
        public global::UnityEngine.Vector3 GetV3Position(global::Client.Models.References.References references, global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription location)
        {
            global::UnityEngine.Vector2 pos = GetPosition(references, location);
            return new global::UnityEngine.Vector3(pos.x, 0f, pos.y);
        }

        // PORTED_RVA: 0x484acac
        public global::UnityEngine.Vector3 GetV3Position(global::Client.Models.References.References references, int pointId)
        {
            global::UnityEngine.Vector2 pos = GetPosition(references, pointId);
            return new global::UnityEngine.Vector3(pos.x, 0f, pos.y);
        }

        // PORTED_RVA: 0x483a72c
        public global::UnityEngine.Vector2 GetPosition(global::Client.Models.References.References references, global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription location)
        {
            global::Assets.Core.Game.GlobalMap.Models.GlobalMapEvent.GlobalMapPointsDescription mapPoints = references.GlobalMaps[_globalMapId].MapPoints;
            if (location.Type != EventLocationTypeStr)
            {
                return mapPoints.Points[location.PointId];
            }
            return mapPoints.Points[GetAssociatedPointId(location)];
        }

        // PORTED_RVA: 0x48347c4
        public global::UnityEngine.Vector2 GetPosition(global::Client.Models.References.References references, int pointId)
        {
            return references.GlobalMaps[_globalMapId].MapPoints.Points[pointId];
        }

        // PORTED_RVA: 0x484acc4
        public int GetAssociatedPointId(global::Assets.Core.Game.GlobalMap.Models.GlobalMapLocationDescription location)
        {
            if (location.Type != EventLocationTypeStr)
            {
                return location.PointId;
            }
            _locationAssociations.TryGetValue(location.Id, out int pointId);
            return pointId;
        }

        // PORTED_RVA: 0x484ad6c
        public bool ExistLocationAssociation(string locationId)
        {
            return _locationAssociations.ContainsKey(locationId);
        }

        // PORTED_RVA: 0x484a1ec
        public global::System.Collections.Generic.List<int> GetFreePoints(string groupId)
        {
            global::System.Collections.Generic.List<int> result = new global::System.Collections.Generic.List<int>();
            foreach (int pointId in _description.Groups[groupId])
            {
                if (CheckEnable(pointId))
                {
                    result.Add(pointId);
                }
            }
            return result;
        }

        // PORTED_RVA: 0x484adc4
        public int CountGroupPoints(string groupId)
        {
            return _description.Groups[groupId].Count;
        }

        // PORTED_RVA: 0x484ae3c
        public int CountFreePoints(string groupId)
        {
            int count = 0;
            foreach (int pointId in _description.Groups[groupId])
            {
                if (CheckEnable(pointId))
                {
                    count++;
                }
            }
            return count;
        }

        // PORTED_RVA: 0x484a484
        public bool CheckEnable(int pointId)
        {
            return !_occupiedPoints.Contains(pointId);
        }

        // PORTED_RVA: 0x484ac8c
        private void CallChanged()
        {
            Changed?.Invoke(this);
        }

        // PORTED_RVA: 0x484afa8
        public void Serialize(global::Assets.Core.Any.ISerializeWriter writer)
        {
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("location_associations", _locationAssociations);
            writer.WriteDictionaryEnd();
        }
    }
}
