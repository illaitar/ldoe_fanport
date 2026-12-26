// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers.SupplyDraftBuildingContainer
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.Models.Location.ComponentBehaviours.LocationComponentsView.Models;
using Extensions;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Containers
{
    public class SupplyDraftBuildingContainer : MonoBehaviour
    {
        public Transform Transform;
        public GameObject Root;
        public List<PipeTypes> PipeTypes;
        public MeshFilter MeshFilter;
        public StateElementBase AvailableState;

        // PORTED_RVA: 0x5d21a84
        public void Draw(PipeType type, int grade, bool isAvailable)
        {
            PipeSettings settings = PipeTypes[grade].GetPipeSettings(type);
            MeshFilter.mesh = settings.Mesh;
            Transform.eulerAngles = Vector3.up * settings.Rotation;
            AvailableState.State = isAvailable ? 0 : 1;
        }

        // PORTED_RVA: 0x5d218e0
        public void ShowDraft(Vector3 position, PipeType type, int grade, bool isAvailable)
        {
            Root.SetSafeActive(true);
            Transform.position = position;
            Transform.localPosition += PipeTypes[grade].GetPipeSettings(type).PipeOffset;
            Draw(type, grade, isAvailable);
        }

        // PORTED_RVA: 0x5d219fc
        public void Hide()
        {
            Root.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5d2b120
        public SupplyDraftBuildingContainer()
        {
        }
    }
}
