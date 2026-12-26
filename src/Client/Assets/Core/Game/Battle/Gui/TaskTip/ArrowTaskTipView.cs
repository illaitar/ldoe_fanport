// PORTED_CLASS: Assets.Core.Game.Battle.Gui.TaskTip.ArrowTaskTipView
using System;
using Assets.Core.Manager;
using Assets.Core.Models.Transport;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Gui.TaskTip
{
    public class ArrowTaskTipView : TaskTipView<ArrowTaskTipDescription>
    {
        private readonly BattleController _battleController;
        private readonly BattleContext _context;
        private GameObject _gameObjectArrow;
        private TaskPointerController _arrowController;

        // PORTED_RVA: 0x4c95cc0
        public ArrowTaskTipView(ArrowTaskTipDescription description, BattleController battleController)
            : base(description, battleController)
        {
            _battleController = battleController;
            _context = _battleController.BattleContext;
        }

        // PORTED_RVA: 0x4c95d50
        protected override void OnShow()
        {
            if (_gameObjectArrow != null)
            {
                return;
            }

            GameObject prefab = _battleController.Manager.LoadManager
                .GetLoader(LoaderType.Character)
                .Get<GameObject>("prefab_task_pointer_controller");
            var characterController = _battleController.Characters[_battleController.BattleContext.Player.Character];
            _gameObjectArrow = UnityEngine.Object.Instantiate(
                prefab,
                _battleController.LocationController.LocationContainer.LocationTransform);
            _arrowController = _gameObjectArrow.GetComponent<TaskPointerController>();
            _arrowController.SetParent(characterController.CharacterContainer.Transfrom);
            _arrowController.SetMinHeight(_context.LocationModel.ViewDescription.GroundMarkersMinHeight);
            Color32 color = Context.References.TaskTipColorViews.TryGetValue(Description.ColorId, out TaskTipColorView colorView)
                ? colorView.Color32
                : (Color32)Color.white;
            _arrowController.SetColor(color);
            Update();
        }

        // PORTED_RVA: 0x4c96130
        public override void Update()
        {
            if (_arrowController == null)
            {
                return;
            }

            ValueTuple<bool, Vector3> nearestPoint = Description.GetNearestPoint(_context);
            if (!nearestPoint.Item1)
            {
                _arrowController.SetColor(Color.clear);
                return;
            }

            HandleOnBikeState();
            _arrowController.SetTargetPosition(nearestPoint.Item2);
            UpdateFade(nearestPoint.Item2);
        }

        // PORTED_RVA: 0x4c96258
        private void HandleOnBikeState()
        {
            TransportModel transport = _context.Player.Character.Transport;
            float offset = transport != null ? transport.TransportDescription.ArrowTutorialOffset : 0f;
            _arrowController.SetOnBike(transport != null, offset);
        }

        // PORTED_RVA: 0x4c962dc
        private void UpdateFade(Vector3 point)
        {
            if (Description.MinDistance <= 0f)
            {
                return;
            }

            Vector3 position = _context.Player.Character.Position;
            Color32 color = Context.References.TaskTipColorViews[Description.ColorId].Color32;
            float sqrDistance = (position - point).sqrMagnitude;
            if (sqrDistance < Description.MinDistance)
            {
                if (Description.FalloffDistance <= 0f)
                {
                    color = Color.clear;
                }
                else
                {
                    color = GetFallOffColor(color, sqrDistance);
                }
            }

            _arrowController.SetColor(color);
        }

        // PORTED_RVA: 0x4c964a8
        private Color32 GetFallOffColor(Color baseColor, float distanceToPoint)
        {
            float startDistance = Description.MinDistance - (Description.FalloffDistance + Description.OffsetFalloffDistance);
            float clampedDistance = Mathf.Clamp(distanceToPoint - startDistance, 0f, Description.MinDistance);
            float alpha = Mathf.Clamp01(clampedDistance / Description.FalloffDistance);
            return new Color(baseColor.r, baseColor.g, baseColor.b, alpha);
        }

        // PORTED_RVA: 0x4c96500
        protected override void OnHide()
        {
            if (_gameObjectArrow != null)
            {
                UnityEngine.Object.Destroy(_gameObjectArrow);
                _gameObjectArrow = null;
                _arrowController = null;
            }
        }

        // PORTED_RVA: 0x4c965c0
        protected override void OnDispose()
        {
        }
    }
}
