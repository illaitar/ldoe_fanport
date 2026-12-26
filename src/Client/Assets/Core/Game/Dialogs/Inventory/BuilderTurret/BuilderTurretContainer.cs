// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.BuilderTurret.BuilderTurretContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.BuilderTurret
{
    public class BuilderTurretContainer : MonoBehaviour
    {
        [Space]
        public GameObject Root;
        public GameObject PanelGo;
        public Transform TurretImageTransform;
        [Space]
        public Image TurretImage;
        public CustomText TitleLabel;
        [Space]
        public TurretInventoryCellController FuelCell;
        public TurretInventoryCellController RepareCell;
        [Space]
        public BuilderTurretStatsController TurretStatsController;
        [Space]
        public Button UpgradeButton;

        // PORTED_RVA: 0x5153c00
        public BuilderTurretContainer()
        {
        }
    }
}
