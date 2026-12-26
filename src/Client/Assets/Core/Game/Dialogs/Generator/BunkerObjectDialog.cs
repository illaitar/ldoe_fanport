// PORTED_CLASS: Assets.Core.Game.Dialogs.Generator.BunkerObjectDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Assets.Core.Game.Dialogs.Generator.Containers;
using Assets.Core.Models.Actions;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Generator;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Generator
{
    public class BunkerObjectDialog : DialogController
    {
        public GeneratorDialogContainer Container;
        private string _triggerId;

        // PORTED_RVA: 0x51764fc
        public override string DialogId => "bunker_object";

        // PORTED_RVA: 0x517653c
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x5176540
        protected override void OnShow()
        {
            Player.Character.OnChangePosition += OnChangePosition;
            Container.Root.SetActive(true);
            Container.BackgroundGo.SetActive(true);
            foreach (BunkerGeneratorPriceCellController cellController in Container.CellControllers)
            {
                cellController.Container.Cell.SetActive(false);
            }

            _triggerId = GetParam<string>("trigger_id");
            ObjectPriceViews views = Manager.References.BunkerObjectViews[_triggerId];
            Container.Caption.text = LocalizationManager.GetTermTranslation(views.Caption);
            Container.Description.text = LocalizationManager.GetTermTranslation(views.Description);
            Container.Confirm.text = LocalizationManager.GetTermTranslation(views.Confirm);

            bool canApply = true;
            for (int i = 0; i < views.StacksPrice.Count; i++)
            {
                BunkerGeneratorPriceCellController cellController = Container.CellControllers[i];
                cellController.Container.Cell.SetActive(true);
                cellController.Init(Manager, views.StacksPrice[i]);
                canApply &= cellController.CheckRequired(Player);
            }

            Container.ApplyButton.SetActive(canApply);
            Container.CancelButton.SetActive(true);

            for (int i = 0; i < views.StacksPrice.Count; i++)
            {
                Container.CellControllers[i].Show(Player);
            }

            Container.BackgroundButton.onClick.AddListener(OnCancelClick);
            Container.CancelButton.Container.Button.onClick.AddListener(OnCancelClick);
            Container.ApplyButton.Container.Button.onClick.AddListener(OnApplyClick);
        }

        // PORTED_RVA: 0x51770f8
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x5177110
        protected override void OnHide()
        {
            Manager.ModelView.TooltipModelView.HideTooltip();
            InnerDispose();
            Container.Root.SetActive(false);
            Container.BackgroundGo.SetSafeActive(false);
        }

        // PORTED_RVA: 0x5177494
        private void OnChangePosition(Vector3 vector3, Vector3 vector4, bool arg3, bool strictConform)
        {
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x51774ac
        private void OnApplyClick()
        {
            IActionDescription action = Player.References.Actions[_triggerId];
            Arguments arguments = new Arguments();
            arguments.AddEntity("location", Manager.LocationsManager.Current);
            if (action.Check(Player, arguments))
            {
                action.Make(Player, arguments);
            }

            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x5177680
        protected override void OnNativeReturn()
        {
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x5177698
        private void OnCancelClick()
        {
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x5177180
        private void InnerDispose()
        {
            StopAllCoroutines();
            Player.Character.OnChangePosition -= OnChangePosition;
            Container.BackgroundButton.onClick.RemoveListener(OnCancelClick);
            Container.CancelButton.Container.Button.onClick.RemoveListener(OnCancelClick);
            Container.ApplyButton.Container.Button.onClick.RemoveListener(OnApplyClick);
            foreach (BunkerGeneratorPriceCellController cellController in Container.CellControllers)
            {
                cellController.Dispose();
            }

            Container.ApplyButton.Dispose();
            Container.CancelButton.Dispose();
        }

        // PORTED_RVA: 0x51776b0
        protected override void OnDispose()
        {
            InnerDispose();
        }

        // PORTED_RVA: 0x51776b4
        public BunkerObjectDialog()
        {
        }
    }
}
