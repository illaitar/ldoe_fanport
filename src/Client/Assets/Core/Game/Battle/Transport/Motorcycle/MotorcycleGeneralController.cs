// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleGeneralController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Motorcycle
{
    public sealed class MotorcycleGeneralController : global::Assets.Core.Game.Battle.Transport.GeneralTransportController
    {
        private global::Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleStaticController _staticMotorcycleController;
        private global::Assets.Core.Game.Battle.Transport.Motorcycle.StaticMotorcycleContainer _staticMotorcycleContainer;

        // PORTED_RVA: 0x4a5d5c4
        protected override void OnInit(global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Transport.StaticTransportContainer container, global::Assets.Core.Models.Transport.TransportModel model, bool isSelf)
        {
            _staticMotorcycleController = (global::Assets.Core.Game.Battle.Transport.Motorcycle.MotorcycleStaticController)_transportMaker.StaticTransport;
            _staticMotorcycleContainer = (global::Assets.Core.Game.Battle.Transport.Motorcycle.StaticMotorcycleContainer)container;
            _staticMotorcycleController.GetBoxSlot().Init(battleController.BattleContext, battleController.Manager, model, isSelf);
            model.TransportDragBoxModel = _staticMotorcycleController.GetBoxSlot().LocationObject as global::Assets.Core.Models.Transport.TransportUsePointModel;
        }

        // PORTED_RVA: 0x4a5d76c
        protected override void OnMakeDynamicTransport()
        {
            if (_staticMotorcycleController.DragBoxController != null)
            {
                _staticMotorcycleController.DragBoxController.CachedTransform.SetParent(_transportMaker.DynamicTransportContainer.DragBoxTransform, false);
            }
        }

        // PORTED_RVA: 0x4a5d824
        protected override void OnMakeStaticTransport()
        {
            if (_staticMotorcycleController.DragBoxController != null)
            {
                _staticMotorcycleController.DragBoxController.CachedTransform.SetParent(_staticMotorcycleController.GetBoxSlot().Container.DragBoxTransform, false);
            }
        }

        // PORTED_RVA: 0x4a5d8f8
        protected override void OnDispose()
        {
            if (_staticMotorcycleController.DragBoxController != null)
            {
                _staticMotorcycleController.DragBoxController.Dispose();
            }

            _staticMotorcycleController.GetBoxSlot().Dispose();
        }

        // PORTED_RVA: 0x4a5d9a8
        public MotorcycleGeneralController()
        {
        }
    }
}
