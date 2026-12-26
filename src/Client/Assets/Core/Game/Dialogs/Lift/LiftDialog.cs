// PORTED_CLASS: Assets.Core.Game.Dialogs.Lift.LiftDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Extensions;
using Assets.Core.Game.Battle;
using Assets.Core.Game.Dialogs.Inventory.InventoryEventHandlers;
using Assets.Core.Game.Dialogs.Lift.Containers;
using Assets.Core.Game.Dialogs.Lift.Controller;
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Lift
{
    public class LiftDialog : DialogController
    {
        public LiftDialogContainer Container;
        private readonly float _from = 75f;
        private readonly float _to = -75f;
        private readonly Selection<LiftDialogSlotController> _selection = new Selection<LiftDialogSlotController>();
        private List<string> _requirements = new List<string>();
        private BattleController _battleController;
        private LiftDialogSlotController _oldItem;
        private Coroutine _animationCoroutine;
        private string _entrancePointId;
        private int _currentStage;
        private List<int> _levels;

        // PORTED_RVA: 0x4fcaf84
        public override string DialogId => "lift";

        // PORTED_RVA: 0x4fcafc4
        protected override void OnInit()
        {
            _battleController = (BattleController)DialogsController.SceneController;
        }

        // PORTED_RVA: 0x4fcb080
        protected override void OnShow()
        {
            Manager.InputController.InputModel.MainDpadAxesEventSource.OnAxesStartMoving += OnMove;
            _levels = GetParam<List<int>>("levels") ?? new List<int>();
            _entrancePointId = GetParam<string>("entrance_point_id");
            string contentView = GetParam<string>("content_view");
            if (!string.IsNullOrEmpty(contentView))
            {
                _requirements = Manager.References.ContentViews[contentView].ParamsNode.GetStringList("requirements");
            }

            if (_levels.Contains(Player.GlobalMapMovement.CurrentLevel))
            {
                _currentStage = _levels.IndexOf(Player.GlobalMapMovement.CurrentLevel);
                _oldItem = Container.Slots[_currentStage];
            }
            else
            {
                _currentStage = -1;
            }

            Container.Root.SetActive(true);
            for (int i = 0; i < Container.Slots.Count; i++)
            {
                Container.Slots[i].Init(Manager, _selection, Container, (i + 1).ToString());
                if (i < _levels.Count)
                {
                    if (i == _currentStage)
                    {
                        Container.Slots[i].SetEnable(LiftStates.Active);
                    }
                    else if (_requirements != null && Manager.References.Requirements[_requirements[_levels[i]]].Requirement.Check(Player))
                    {
                        Container.Slots[i].SetEnable(LiftStates.Normal);
                    }
                    else
                    {
                        Container.Slots[i].SetEnable(LiftStates.Inactive);
                    }
                }
                else
                {
                    Container.Slots[i].SetEnable(LiftStates.Inactive);
                }
            }

            Container.MarkerTransform.rotation = Quaternion.Euler(GetRotation(_currentStage));
            _selection.Selected += OnSelected;
            Player.Character.OnChangePosition += OnChangePosition;
        }

        // PORTED_RVA: 0x4fcb9e0
        private Vector3 GetRotation(int level)
        {
            return new Vector3(0f, 0f, Mathf.Lerp(_from, _to, (float)level / 5f));
        }

        // PORTED_RVA: 0x4fcba20
        protected override GameObject GetRoot()
        {
            return Container.Root;
        }

        // PORTED_RVA: 0x4fcba38
        private void OnSelected(Selection<LiftDialogSlotController> selection, LiftDialogSlotController oldItem, LiftDialogSlotController newItem)
        {
            if (_animationCoroutine != null || newItem == null)
            {
                return;
            }

            int index = Container.Slots.IndexOf(newItem);
            if (index >= _levels.Count)
            {
                return;
            }

            if (index == _currentStage)
            {
                DialogsController.HideDialog();
                return;
            }

            if (!Manager.References.Requirements[_requirements[_levels[index]]].Requirement.Check(Player))
            {
                return;
            }

            if (_oldItem != null)
            {
                _oldItem.SetEnable(LiftStates.Normal);
            }

            _oldItem = newItem;
            _oldItem.SetEnable(LiftStates.Active);
            _animationCoroutine = StartCoroutine(ProcessSwitchLevel(index));
        }

        // PORTED_RVA: 0x4fcbd7c
        protected void OnCancelClick()
        {
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4fcbd94
        private IEnumerator ProcessSwitchLevel(int level)
        {
            float duration = Mathf.Lerp((float)Math.Abs(_currentStage - level) / 5f * 0.6f, 0.6f, (float)level / 5f);
            PlayAnimation(level, duration);
            yield return new WaitForSeconds(duration + 0.3f);
            LoadLevel(_levels[level]);
            _animationCoroutine = null;
        }

        // PORTED_RVA: 0x4fcbe38
        private void LoadLevel(int level)
        {
            if (Player.Character.Stats["health"].GetAmount() > 0.0)
            {
                _battleController.Location.StopOnLeave();
                Player.GlobalMapMovement.SetLocation(Player.GlobalMapMovement.GlobalMapLocationDescription, level, _entrancePointId);
                Manager.LoadingScreensManager.SetLocationScreen(true);
            }

            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4fcc004
        private void OnChangePosition(Vector3 vector3, Vector3 vector4, bool arg3, bool strictConform)
        {
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4fcc01c
        private void OnMove()
        {
            OnNativeReturn();
        }

        // PORTED_RVA: 0x4fcc02c
        private void PlayAnimation(int level, float duration)
        {
            Container.Animation.From = GetRotation(_currentStage);
            Container.Animation.To = GetRotation(level);
            Container.Animation.Duration = duration;
            Container.Animation.Play();
        }

        // PORTED_RVA: 0x4fcc0fc
        protected override void OnHide()
        {
            Detach();
            Container.Root.SetActive(false);
        }

        // PORTED_RVA: 0x4fcc12c
        private void Detach()
        {
            if (Manager != null)
            {
                Manager.InputController.InputModel.MainDpadAxesEventSource.OnAxesStartMoving -= OnMove;
                Player.Character.OnChangePosition -= OnChangePosition;
            }

            _selection.Selected -= OnSelected;
        }

        // PORTED_RVA: 0x4fcc2e8
        protected override void OnNativeReturn()
        {
            DialogsController.HideDialog();
        }

        // PORTED_RVA: 0x4fcc300
        protected override void OnDispose()
        {
            StopAllCoroutines();
            for (int i = 0; i < Container.Slots.Count; i++)
            {
                Container.Slots[i].Dispose();
            }

            Detach();
        }

        // PORTED_RVA: 0x4fcc3a8
        public LiftDialog()
        {
        }
    }
}
