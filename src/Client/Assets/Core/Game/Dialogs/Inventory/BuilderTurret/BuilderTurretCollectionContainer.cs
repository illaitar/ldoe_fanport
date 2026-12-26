// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BuilderTurret.BuilderTurretCollectionContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using Assets.Core.Game.Dialogs.Inventory.Containers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.BuilderTurret
{
    public class BuilderTurretCollectionContainer : BaseCollectionContainer
    {
        [Space]
        public GameObject PanelGo;
        [Space]
        public Image TurretImage;
        public Transform TurretImageTransform;
        public CustomText AttackLabel;
        public CustomText DurabilityLabel;
        [Space]
        public Button BackButton;

        // PORTED_RVA: 0x5153364
        public BuilderTurretCollectionContainer()
        {
        }
    }
}
