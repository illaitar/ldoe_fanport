// PORTED_CLASS: Assets.Core.Models.Placement.DragBoxCandidate
using System;
using System.Collections.Generic;
using Assets.Core.Models.Location;
using Client.Models.References;
using Core.Models.Typed;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Placement
{
    public sealed class DragBoxCandidate : IPlacementCandidateDescription, ITyped
    {
        private const float _defaultWeight = 1f;
        private const float _quarterTurn = 90f;
        private const string _weightKey = "weight";
        private readonly IDictionary<string, object> _descrNode;

        // PORTED_RVA: 0x5ca9cac
        public string Type => "drag_box";

        public string Id { get; }
        public float Weight { get; }
        public string DragBoxId { get; }

        // PORTED_RVA: 0x5ca9d04
        public ICollection<string> AuthoredKeys => _descrNode.Keys;

        // PORTED_RVA: 0x5ca9da8
        public DragBoxCandidate(string id, IDictionary<string, object> descrNode)
        {
            if (descrNode == null)
            {
                throw new InvalidCastException("loot group candidates['" + id + "'] must be a node, and it is 'null'");
            }
            Id = id;
            Weight = descrNode.GetFloat(_weightKey, _defaultWeight);
            string dragBox = descrNode.GetString("drag_box", "");
            DragBoxId = string.IsNullOrEmpty(dragBox) ? id : dragBox;
            _descrNode = descrNode;
        }

        // PORTED_RVA: 0x5ca9f10
        public string GetAuthoredString(string key)
        {
            if (_descrNode.TryGetValue(key, out object value))
            {
                return value == null ? string.Empty : value.ToString();
            }
            return "";
        }

        // PORTED_RVA: 0x5ca9f6c
        public bool TryPrepare(IClientReferences references)
        {
            if (references != null && references.DragBoxes != null)
            {
                return references.DragBoxes.ContainsKey(DragBoxId);
            }
            return false;
        }

        // PORTED_RVA: 0x5caa0a4
        public bool TryPlace(in PlacementContext context, in BuilderPlaceDescription place)
        {
            if (!TryPrepare(context.References))
            {
                return false;
            }
            bool exists = context.Grid.TryGetDragBoxAt(place.Position.Item1, place.Position.Item2, out string existingId);
            if (exists && !string.Equals(existingId, DragBoxId, StringComparison.Ordinal))
            {
                return false;
            }
            bool reserved = context.Grid.TryReserveCell(place.Position.Item1, place.Position.Item2);
            if (!reserved || exists)
            {
                return reserved;
            }
            Vector3 position = context.Location.Description.GridPointToReal(place.Position.Item1, place.Position.Item2);
            context.Location.CreateDragBox(DragBoxId, position, new Vector3(0f, place.Rotation * _quarterTurn, 0f));
            return true;
        }

        // PORTED_RVA: 0x5caa284
        bool IPlacementCandidateDescription.TryPlace(in PlacementContext context, in BuilderPlaceDescription place)
        {
            return TryPlace(in context, in place);
        }
    }
}
