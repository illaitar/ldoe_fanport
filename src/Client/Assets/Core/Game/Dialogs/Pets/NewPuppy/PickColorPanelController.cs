// PORTED_CLASS: Assets.Core.Game.Dialogs.Pets.NewPuppy.PickColorPanelController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Manager;
using Assets.Core.Models.InventoryModels.InventoryStack;
using Extensions;

namespace Assets.Core.Game.Dialogs.Pets.NewPuppy
{
    public class PickColorPanelController : ControllerBase
    {
        public PickColorPanelContainer Container;
        private ChildPetInventoryStack _stack;
        private Dictionary<string, ColorSelectorItemController> _selectionControllers;

        // PORTED_RVA: 0x4eee720
        public void Init(GameManager manager, ChildPetInventoryStack stack)
        {
            _stack = stack;
            Container.Root.SetSafeActive(true);
            _selectionControllers = new Dictionary<string, ColorSelectorItemController>();
            List<string> colors = new List<string>(stack.ParentColors);
            int index = 0;
            foreach (ColorSelectorItemController controller in Container.ColorSetControllers)
            {
                controller.Init(manager, colors[index], manager.References.PetColors[colors[index]].IsRare);
                controller.OnColorSelected += OnColorSelected;
                if (stack.Color == colors[index] || (index == 0 && !colors.Contains(stack.Color)))
                {
                    controller.SetSelected();
                }
                _selectionControllers.Add(colors[index], controller);
                index++;
            }
        }

        // PORTED_RVA: 0x4eefbc4
        private void OnColorSelected(string color)
        {
            if (color == _stack.Color)
            {
                return;
            }

            _stack.SetColor(color);
            foreach (KeyValuePair<string, ColorSelectorItemController> pair in _selectionControllers)
            {
                if (pair.Key == color)
                {
                    pair.Value.SetSelected();
                }
                else
                {
                    pair.Value.ResetSelected();
                }
            }
        }

        // PORTED_RVA: 0x4eefd9c
        public override void Dispose()
        {
            Container.Root.SetSafeActive(false);
            foreach (ColorSelectorItemController controller in Container.ColorSetControllers)
            {
                controller.Dispose();
                controller.OnColorSelected -= OnColorSelected;
            }
        }

        // PORTED_RVA: 0x4eeff58
        public PickColorPanelController()
        {
        }
    }
}
