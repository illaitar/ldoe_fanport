// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Boat.BoatGeneralController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Boat
{
    public class BoatGeneralController : global::Assets.Core.Game.Battle.Transport.GeneralTransportController
    {
        private global::Assets.Core.Game.Battle.Transport.Boat.BoatStaticController _boatStaticController;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;

        // PORTED_RVA: 0x4a65900
        protected override void OnInit(global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Transport.StaticTransportContainer container, global::Assets.Core.Models.Transport.TransportModel model, bool isSelf)
        {
            _boatStaticController = (global::Assets.Core.Game.Battle.Transport.Boat.BoatStaticController)_transportMaker.StaticTransport;
            _usePoint = _model.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>>("use_point");
            _usePoint.UpdateProperty += OnUpdateUsePoint;
        }

        // PORTED_RVA: 0x4a65a54
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            if (_boatStaticController != null)
            {
                return _boatStaticController.BoatContainer.UseTransform.position;
            }

            return _model.Position;
        }

        // PORTED_RVA: 0x4a65afc
        protected override void OnMakeDynamicTransport()
        {
            if (_boatStaticController.DragBoxController != null)
            {
                _boatStaticController.DragBoxController.CachedTransform.SetParent(_transportMaker.DynamicTransportContainer.DragBoxTransform, false);
            }
        }

        // PORTED_RVA: 0x4a65bb4
        protected override void OnMakeStaticTransport()
        {
            if (_boatStaticController.DragBoxController != null)
            {
                _boatStaticController.DragBoxController.CachedTransform.SetParent(_boatStaticController.GetBoxSlot().Container.DragBoxTransform, false);
            }
        }

        // PORTED_RVA: 0x4a65c88
        protected override void OnDispose()
        {
            _usePoint.UpdateProperty -= OnUpdateUsePoint;
        }

        // PORTED_RVA: 0x4a65d2c
        public BoatGeneralController()
        {
        }
    }
}
