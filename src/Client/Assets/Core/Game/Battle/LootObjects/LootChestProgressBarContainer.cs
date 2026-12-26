// PORTED_CLASS: Assets.Core.Game.Battle.LootObjects.LootChestProgressBarContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Any;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.LootObjects
{
    public class LootChestProgressBarContainer : MonoBehaviour
    {
        public GameObject GameObject;
        public Transform Transform;
        [Space]
        public GameObject Root;
        public Transform RootTransform;
        [Space]
        public Image BackgroundImage;
        public Image ProgressBarImage;
        [Space]
        public FollowUi FollowUi;

        // PORTED_RVA: 0x4a80f20
        public LootChestProgressBarContainer()
        {
        }
    }
}
