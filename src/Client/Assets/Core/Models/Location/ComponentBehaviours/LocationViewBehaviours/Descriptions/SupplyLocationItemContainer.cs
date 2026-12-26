// PORTED_CLASS: Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions.SupplyLocationItemContainer
using Assets.Core.Game.UI.State;
using UnityEngine;

namespace Assets.Core.Models.Location.ComponentBehaviours.LocationViewBehaviours.Descriptions
{
    public sealed class SupplyLocationItemContainer : MonoBehaviour
    {
        [SerializeField]
        private Transform _root;
        [SerializeField]
        private MeshFilter _meshFilter;
        [SerializeField]
        private StateElementBase _connectedState;

        // PORTED_RVA: 0x5d23c74
        public MeshFilter MeshFilter => _meshFilter;

        // PORTED_RVA: 0x5d23c7c
        public Transform Root => _root;

        // PORTED_RVA: 0x5d22a3c
        public void DrawSelected(int connectedState, int disconnectedState, bool isConnected)
        {
            _connectedState.State = isConnected ? connectedState : disconnectedState;
        }

        // PORTED_RVA: 0x5d23c84
        public SupplyLocationItemContainer()
        {
        }
    }
}
