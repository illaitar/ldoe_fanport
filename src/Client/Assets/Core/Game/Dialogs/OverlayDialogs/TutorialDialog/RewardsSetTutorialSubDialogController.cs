// PORTED_CLASS: Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog.RewardsSetTutorialSubDialogController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Factory;
using Assets.Core.Manager;
using Assets.Core.Models.Description;
using Assets.Core.Models.Equip;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.OverlayDialogs.TutorialDialog
{
    public sealed class RewardsSetTutorialSubDialogController : BaseTutorialSubDialogController<RewardsSetTutorialSubDialogView>
    {
        private readonly TutorialDialogContainer _tutorialDialogContainer;
        private readonly Descriptions<SetDescription> _setDescriptions;
        private readonly GameObject _setPanelPrefab;

        // PORTED_RVA: 0x4f27f68
        public RewardsSetTutorialSubDialogController(GameManager manager, RewardsSetTutorialSubDialogView view)
            : base(manager, view)
        {
            _setDescriptions = _manager.References.EquipSets.Sets;
        }

        // PORTED_RVA: 0x4f27ff8
        protected override void OnActivate()
        {
            InitSets();
        }

        // PORTED_RVA: 0x4f28338
        protected override void OnDeactivate()
        {
            DisposeSets();
        }

        // PORTED_RVA: 0x4f27ffc
        private void InitSets()
        {
            var index = 0;
            foreach (var key in _setDescriptions.Keys)
            {
                var setView = _view.SetViewList[index];
                var setDescription = _setDescriptions[key];
                var (head, chest, legs, boots) = GetSetItems(setDescription.InventoryStacks);
                setView.Root.SetSafeActive(true);
                setView.HeadItem.Init(_manager, head);
                setView.ChestItem.Init(_manager, chest);
                setView.LegsItem.Init(_manager, legs);
                setView.BootsItem.Init(_manager, boots);
                setView.SetName.Term = setDescription.Name;
                index++;
            }

            while (index < _view.SetViewList.Count)
            {
                _view.SetViewList[index].Root.SetSafeActive(false);
                index++;
            }
        }

        // PORTED_RVA: 0x4f2833c
        private void DisposeSets()
        {
            foreach (var setView in _view.SetViewList)
            {
                setView.HeadItem.Dispose();
                setView.ChestItem.Dispose();
                setView.LegsItem.Dispose();
                setView.BootsItem.Dispose();
            }
        }

        // PORTED_RVA: 0x4f284f0
        private (IInventoryStack, IInventoryStack, IInventoryStack, IInventoryStack) GetSetItems(List<string> stackIdList)
        {
            IInventoryStack head = null;
            IInventoryStack chest = null;
            IInventoryStack legs = null;
            IInventoryStack boots = null;

            foreach (var stackId in stackIdList)
            {
                var stackDescription = _manager.Player.Context.References.InventoryStacks[stackId];
                var stack = FactoryManager.Factory.Build<IInventoryStack>(
                    stackDescription.Type,
                    stackDescription.Id,
                    stackDescription,
                    EmptyRaw.Default);

                if (stackDescription.Tags.Contains("head"))
                {
                    head = stack;
                }
                else if (stackDescription.Tags.Contains("chest"))
                {
                    chest = stack;
                }
                else if (stackDescription.Tags.Contains("legs"))
                {
                    legs = stack;
                }
                else if (stackDescription.Tags.Contains("boots"))
                {
                    boots = stack;
                }
            }

            return (head, chest, legs, boots);
        }
    }
}
