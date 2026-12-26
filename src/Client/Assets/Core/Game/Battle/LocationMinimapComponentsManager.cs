// PORTED_CLASS: Assets.Core.Game.Battle.LocationMinimapComponentsManager
using System;
using System.Collections.Generic;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components;
using UnityEngine;

namespace Assets.Core.Game.Battle
{
    public class LocationMinimapComponentsManager
    {
        public event Action<MapRadiusComponentController> ComponentVisibleChanged;
        public event Action<MapRadiusComponentController, Transform> ComponentAdded;
        public event Action<MapRadiusComponentController> ComponentRemoved;
        public event Action<MiniMapPointerComponentController, Transform> PointerComponentAdded;
        public event Action<MiniMapPointerComponentController> PointerComponentRemoved;

        // PORTED_RVA: 0x4a3cad8
        public Dictionary<MapRadiusComponentController, Transform> MapComponents { get; }

        // PORTED_RVA: 0x4a3cae0
        public Dictionary<MiniMapPointerComponentController, Transform> PointerComponents { get; }

        // PORTED_RVA: 0x4a3cef8
        public LocationMinimapComponentsManager()
        {
            MapComponents = new Dictionary<MapRadiusComponentController, Transform>();
            PointerComponents = new Dictionary<MiniMapPointerComponentController, Transform>();
        }

        // PORTED_RVA: 0x4a3cae8
        public void AddComponent(MapRadiusComponentController component, Transform containerRootTransform)
        {
            MapComponents.Add(component, containerRootTransform);
            ComponentAdded?.Invoke(component, containerRootTransform);
        }

        // PORTED_RVA: 0x4a3cb80
        public void RemoveComponent(MapRadiusComponentController component)
        {
            MapComponents.Remove(component);
            ComponentRemoved?.Invoke(component);
        }

        // PORTED_RVA: 0x4a3cc00
        public void UpdateVisible(MapRadiusComponentController component)
        {
            ComponentVisibleChanged?.Invoke(component);
        }

        // PORTED_RVA: 0x4a3cc1c
        public void AddPointerComponent(MiniMapPointerComponentController component, Transform containerRootTransform)
        {
            PointerComponents.Add(component, containerRootTransform);
            PointerComponentAdded?.Invoke(component, containerRootTransform);
        }

        // PORTED_RVA: 0x4a3ccb4
        public void RemovePointerComponent(MiniMapPointerComponentController component)
        {
            PointerComponents.Remove(component);
            PointerComponentRemoved?.Invoke(component);
        }

        // PORTED_RVA: 0x4a3cd34
        public void RevealPointerComponents()
        {
            foreach (MiniMapPointerComponentController component in PointerComponents.Keys)
            {
                component.MarkAsExplored();
            }
        }

        // PORTED_RVA: 0x4a3ce84
        public void Dispose()
        {
            MapComponents.Clear();
            PointerComponents.Clear();
        }
    }
}
