// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.Containers.StatsContainer
using Assets.Core.Game.Battle.Gui.MainUI.HealthBar;
using Assets.Core.Game.Dialogs.Inventory;
using Assets.Core.Game.Dialogs.PlayerPerks.EffectsDialog;
using Client.UI.Common.ResourceView;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory.Containers
{
    public class StatsContainer : MonoBehaviour
    {
        [SpaceAttribute]
        public GameObject Root;
        [SpaceAttribute]
        public Button LevelUpButton;
        public GameObject LevelUpButtonGo;
        public GameObject StatusPanelGo;
        [SpaceAttribute]
        public CustomText NameLabel;
        public CustomText LevelNumberLabel;
        [SpaceAttribute]
        public HealthController HealthController;
        [SpaceAttribute]
        public HungryLabelComponent WaterLevelLabel;
        public HungryLabelComponent FoodLevelLabel;
        public HungryLabelComponent DefecateLevelLabel;
        [SpaceAttribute]
        public Transform CharacterPlacer;
        public RectTransform Rotator;
        [SpaceAttribute]
        public PerksButtonController PerksButton;
        [SpaceAttribute]
        public Image BackpackPatternIcon;
        [SpaceAttribute]
        public SuitButtonController SuitButtonController;
        [HeaderAttribute("Stats Labels")]
        public StatLabelComponent StatLabelPrefab;
        public Transform StatContainer;
        public StatLabelComponent ResistLabelPrefab;
        public Transform ResistContainer;

        // PORTED_RVA: 0x51451d8
        public StatsContainer()
        {
        }
    }
}
