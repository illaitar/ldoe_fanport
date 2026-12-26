// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.Durability.DurabilityController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Manager;
using Assets.Core.Models.Characters.Views;
using Assets.Core.Models.InventoryModels;
using Assets.Core.Models.InventoryModels.InventoryCell;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Assets.Core.Models.Items;
using Assets.Core.Models.Weapon.Views;
using Client.Models.References;
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.MainUI.Durability
{
    public class DurabilityController : ControllerBase
    {
        public DurabilityContainer Container;
        private GameManager _manager;
        private CharacterModelView _characterModelView;
        private Dictionary<string, Image> _parts;
        private Dictionary<string, Sprite> _normalSprites;
        private Dictionary<string, Sprite> _brokenSprites;
        private Dictionary<string, bool> _brokenParts;
        private int _brokenCount;
        private List<IDurabilityController> _durabilityControllers;
        private const float BrokenTrigger = 0.25f;

        // PORTED_RVA: 0x4ce3454
        public void Init(GameManager manager, CharacterModelView characterModelView)
        {
            _manager = manager;
            _characterModelView = characterModelView;
            _parts = new Dictionary<string, Image>
            {
                { "weapon", Container.Weapon },
                { "head", Container.Head },
                { "chest", Container.Body },
                { "legs", Container.Legs },
                { "boots", Container.Boots }
            };
            _normalSprites = new Dictionary<string, Sprite>
            {
                { "steelarm_weapon", Container.SteelarmWeaponNormal },
                { "firearm_weapon", Container.FirearmWeaponNormal },
                { "head", Container.HeadNormal },
                { "chest", Container.BodyNormal },
                { "legs", Container.LegsNormal },
                { "boots", Container.BootsNormal }
            };
            _brokenSprites = new Dictionary<string, Sprite>
            {
                { "steelarm_weapon", Container.SteelarmWeaponBroken },
                { "firearm_weapon", Container.FirearmWeaponBroken },
                { "head", Container.HeadBroken },
                { "chest", Container.BodyBroken },
                { "legs", Container.LegsBroken },
                { "boots", Container.BootsBroken }
            };
            _brokenParts = new Dictionary<string, bool>();
            _characterModelView.Model.Equip.InventoryChanged += EquipOnInventoryChanged;
            _characterModelView.EquipmentDurability.Selected += OnEquipmentDurabilityChange;
            UpdateDurability();
            _durabilityControllers.Add(new AtvDurabilityController());
            InitControllers();
        }

        // PORTED_RVA: 0x4ce3d3c
        private void InitControllers()
        {
            foreach (IDurabilityController controller in _durabilityControllers)
            {
                controller.Init(_manager, _characterModelView, Container);
            }
        }

        // PORTED_RVA: 0x4ce3efc
        private void DisposeControllers()
        {
            foreach (IDurabilityController controller in _durabilityControllers)
            {
                controller.Dispose();
            }

            _durabilityControllers.Clear();
        }

        // PORTED_RVA: 0x4ce40d4
        private void EquipOnInventoryChanged(IInventories inventories)
        {
            UpdateDurability();
        }

        // PORTED_RVA: 0x4ce3a90
        private void UpdateDurability()
        {
            _brokenCount = 0;
            foreach (KeyValuePair<string, TagInventoryCell> pair in _characterModelView.Equip)
            {
                if (pair.Value.Tag == "quick" || pair.Value.Tag == "second_quick")
                {
                    continue;
                }

                if (pair.Value.IsEmpty())
                {
                    ResetItem(pair.Key);
                }
                else if (pair.Value.Stack is IDurabilityInventoryStack stack)
                {
                    float durability = ItemDurability(stack);
                    if (durability < BrokenTrigger)
                    {
                        _brokenCount++;
                    }

                    UpdateItem(stack, pair.Key, durability < BrokenTrigger);
                }
            }

            Container.RootGo.SetSafeActive(CheckAvailable());
        }

        // PORTED_RVA: 0x4ce459c
        private bool CheckAvailable()
        {
            return _brokenCount > 0;
        }

        // PORTED_RVA: 0x4ce40d8
        private void ResetItem(string type)
        {
            if (!_parts.ContainsKey(type))
            {
                return;
            }

            Image image = _parts[type];
            string spriteKey = type == "weapon" ? "steelarm_weapon" : type;
            image.sprite = _normalSprites[spriteKey];
            image.SetNativeSize();
        }

        // PORTED_RVA: 0x4ce4318
        private void UpdateItem(IDurabilityInventoryStack stack, string type, bool isBroken)
        {
            string spriteKey = type;
            if (type == "weapon")
            {
                WeaponItemDescription weaponDescr = References.Instance.Items.Get<WeaponItemDescription>(stack.Id);
                WeaponView weaponView = _manager.References.WeaponViews[weaponDescr.WeaponId];
                spriteKey = weaponView.IsSteelarm ? "steelarm_weapon" : "firearm_weapon";
            }

            Image image = _parts[type];
            image.sprite = isBroken ? _brokenSprites[spriteKey] : _normalSprites[spriteKey];
            image.SetNativeSize();
            _brokenParts[type] = isBroken;
        }

        // PORTED_RVA: 0x4ce45ac
        private void OnEquipmentDurabilityChange(Selection<DurabilityParams> self, DurabilityParams oldParam, DurabilityParams newParam)
        {
            float durability = ItemDurability(newParam.Stack);
            if (!_brokenParts.ContainsKey(newParam.Type))
            {
                return;
            }

            bool isBroken = durability < BrokenTrigger;
            if (isBroken == _brokenParts[newParam.Type])
            {
                return;
            }

            _brokenCount += isBroken ? 1 : -1;
            UpdateItem(newParam.Stack, newParam.Type, isBroken);
            Container.RootGo.SetSafeActive(CheckAvailable());
        }

        // PORTED_RVA: 0x4ce4208
        private static float ItemDurability(IDurabilityInventoryStack stack)
        {
            return (float)stack.Durability / (float)stack.GetMaximumDurability();
        }

        // PORTED_RVA: 0x4ce46b4
        public override void Dispose()
        {
            DisposeControllers();
            _characterModelView.Model.Equip.InventoryChanged -= EquipOnInventoryChanged;
            _characterModelView.EquipmentDurability.Selected -= OnEquipmentDurabilityChange;
        }

        // PORTED_RVA: 0x4ce4830
        public DurabilityController()
        {
            _durabilityControllers = new List<IDurabilityController>();
        }
    }
}
