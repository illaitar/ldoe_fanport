// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.PlayerCharacterPlacerContainer
using System.Collections;
using Assets.Core.Game.Battle.Location.Generation.LyingObjects.Components;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers
{
    public class PlayerCharacterPlacerContainer : MonoBehaviour, ILocationObjectContainer, IPlayerCharacterPlacerContainer
    {
        // PORTED_RVA: 0x4aefaec
        public Transform GetTransform()
        {
            return transform;
        }

        // PORTED_RVA: 0x4aefaf4
        public Transform GetHpBarTransform()
        {
            return transform;
        }

        // PORTED_RVA: 0x4aefafc
        public void SetVisible(bool state)
        {
        }

        // PORTED_RVA: 0x4aefb00
        public void Init(string id, Vector3 position, Vector3 rotation, string scenario, string pointOfInterestId)
        {
        }

        // PORTED_RVA: 0x4aefb04
        public Collider[] ObjectResourceCheckers { get; }

        // PORTED_RVA: 0x4aefb0c
        Coroutine ILocationObjectContainer.StartCoroutine(IEnumerator routine)
        {
            return StartCoroutine(routine);
        }

        // PORTED_RVA: 0x4aefb14
        void ILocationObjectContainer.StopCoroutine(Coroutine routine)
        {
            StopCoroutine(routine);
        }

        // PORTED_RVA: 0x4aefb1c
        void ILocationObjectContainer.StopCoroutine(IEnumerator routine)
        {
            StopCoroutine(routine);
        }

        // PORTED_RVA: 0x4aefb24
        public Transform CharacterPlacer { get; }

        // PORTED_RVA: 0x4aefb2c
        public PlayerCharacterPlacerContainer()
        {
        }
    }
}
