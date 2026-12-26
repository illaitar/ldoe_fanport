// PORTED_CLASS: Assets.Core.Game.Dialogs.Craft.Controllers.DescriptionStatsPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using UnityEngine;
using Assets.Core.Manager;
using Assets.Core.Game.Dialogs.Craft.Containers;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Models.Equip;
using Assets.Core.Models.Items;
using Assets.Core.Models.Recipe;
using Assets.Core.Models.Resources;
using Assets.Core.Models.Resources.Description;
using Assets.Core.Models.Weapon;
using Assets.Core.Models.WeaponStatAmount;
using Assets.Core.UI.Common.ResourceView;
using Assets.Core.UI.Common.ResourceView.Formatters;
using Assets.Core.Extensions;
using Client.UI.Common.ResourceView;

namespace Assets.Core.Game.Dialogs.Craft.Controllers
{
    public class DescriptionStatsPanelController : ControllerBase
    {
        public DescriptionStatsPanelContainer Container;
        private Selection<RecipeDescription> _selection;
        private CraftViewModel _craftViewModel;
        private GameManager _gameManager;
        private readonly Dictionary<string, ResourceViewController> _statControllers = new Dictionary<string, ResourceViewController>();
        private readonly List<StatLabelComponent> _statComponents = new List<StatLabelComponent>();

        // PORTED_RVA: 0x521c274
        public void Init(GameManager manager, CraftViewModel craftViewModel)
        {
            _gameManager = manager;
            _craftViewModel = craftViewModel;
            _selection = _craftViewModel.RecipeSelection;
            _selection.Selected += OnChangeSelection;
        }

        // PORTED_RVA: 0x521dfbc
        private void OnChangeSelection(Selection<RecipeDescription> self, RecipeDescription oldItem, RecipeDescription newItem)
        {
            if (oldItem == newItem)
            {
                return;
            }
            Clear();
            var recipeViewDescription = _gameManager.References.RecipesView[newItem.Id];
            UpdateStatsView(recipeViewDescription);
        }

        // PORTED_RVA: 0x521e350
        private void UpdateStatsView(RecipeViewDescription recipeViewDescription)
        {
            bool hasStats = TryGetEquipStats(recipeViewDescription) || TryGetWeaponStats(recipeViewDescription);
            Container.ShowView(hasStats);
        }

        // PORTED_RVA: 0x521e3c0
        private bool TryGetEquipStats(RecipeViewDescription recipeViewDescription)
        {
            if (recipeViewDescription.ItemDescription is EquipItemDescription equipItem
                && equipItem.EquipBehaviour is StatesEquipBehaviour statesBehaviour
                && statesBehaviour.AddModifiers.Count > 0)
            {
                foreach (var pair in statesBehaviour.AddModifiers)
                {
                    AddStatView(pair.Key, pair.Value);
                }
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x521e6d8
        private bool TryGetWeaponStats(RecipeViewDescription recipeViewDescription)
        {
            if (recipeViewDescription.ItemDescription is WeaponItemDescription weaponItem)
            {
                var weaponDescription = weaponItem.GetWeaponDescription(_gameManager.Player.Character, _gameManager.Player.Character.Context.Arguments);
                AddStatView("damage", weaponDescription.GetStat("damage", _gameManager.Player));
                AddCustomStatView("attack_speed", weaponItem.WeaponId, weaponDescription.GetStat("attack_speed", _gameManager.Player));
                AddStatView("move_speed", weaponDescription.GetStat("move_speed", _gameManager.Player));
                return true;
            }
            return false;
        }

        // PORTED_RVA: 0x521e8d4
        private void AddStatView(string statId, float value)
        {
            if (!_gameManager.References.StatsViewDescriptions.TryGetValue(statId, out var statViewDescr))
            {
                return;
            }
            var node = new Dictionary<string, object>
            {
                ["amount"] = value
            };
            var staticDescr = new StaticResourceDescription(statId, node);
            var staticRes = new StaticResource(statId, staticDescr, node, null);
            IResourceViewFormatter formatter;
            var tooltip = new ResourceViewTooltipInfo(statViewDescr.TooltipCaption, statViewDescr.TooltipDescription);
            if (statViewDescr.AmountFormatter == "percent")
            {
                formatter = new PercentResourceViewFormatter(tooltip);
            }
            else if (statViewDescr.IsInteger)
            {
                formatter = new SimpleResourceViewFormatter(tooltip);
            }
            else
            {
                formatter = new FloatResourceViewFormatter(tooltip);
            }
            var labelComponent = Object.Instantiate(Container.StatLabelPrefab, Container.StatsContainer.transform);
            var controller = new ResourceViewController(_gameManager, labelComponent, formatter, staticRes.AsStatProvider(), true);
            controller.Activate();
            _statControllers.Add(statViewDescr.StatId, controller);
            _statComponents.Add(labelComponent);
        }

        // PORTED_RVA: 0x521edc8
        private void AddCustomStatView(string statId, string itemId, float value)
        {
            if (_gameManager.References.WeaponStatAmounts.TryGetValue(statId, out var statAmount))
            {
                if (statId == "attack_speed")
                {
                    value = AttackSpeedCalculate(_gameManager.References.Weapons[itemId], statAmount, value);
                }
                AddStatView(statId, value);
            }
        }

        // PORTED_RVA: 0x521eedc
        private float AttackSpeedCalculate(WeaponDescription weaponDescription, IWeaponStatAmount weaponSpeedAmount, float value)
        {
            double modifier = _gameManager.Player.Character.Stats["attack_speed_modifier"].GetAmount();
            return 1f / (weaponDescription.AttackDamageTime / (float)(modifier * value) + weaponDescription.AttackEndingTime / (float)(modifier * value));
        }

        // PORTED_RVA: 0x521e064
        private void Clear()
        {
            foreach (var controller in _statControllers.Values)
            {
                controller.Deactivate();
            }
            foreach (var component in _statComponents)
            {
                Object.Destroy(component.gameObject);
            }
            _statComponents.Clear();
            _statControllers.Clear();
        }

        // PORTED_RVA: 0x521f074
        public override void Dispose()
        {
            Clear();
            _selection.Selected -= OnChangeSelection;
        }

        // PORTED_RVA: 0x521f120
        public DescriptionStatsPanelController()
        {
        }
    }
}
