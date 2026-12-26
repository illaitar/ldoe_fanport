// PORTED_CLASS: Assets.Core.Game.Battle.Transport.Atv.AtvGeneralController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport.Atv
{
    public sealed class AtvGeneralController : global::Assets.Core.Game.Battle.Transport.GeneralTransportController
    {
        private global::Assets.Core.Game.Battle.Transport.Atv.AtvStaticController _atvStaticController;
        private global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3> _usePoint;

        // PORTED_RVA: 0x4a66568
        protected override void OnInit(global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Transport.StaticTransportContainer container, global::Assets.Core.Models.Transport.TransportModel model, bool isSelf)
        {
            _atvStaticController = (global::Assets.Core.Game.Battle.Transport.Atv.AtvStaticController)_transportMaker.StaticTransport;
            _atvStaticController.RefreshUsePointPositions();
            _usePoint = _model.GetProperty<global::Assets.Core.Models.Property.ActualProperty<global::UnityEngine.Vector3>>("use_point");
            _usePoint.UpdateProperty += OnUpdateUsePoint;
        }

        // PORTED_RVA: 0x4a666d0
        private global::UnityEngine.Vector3 OnUpdateUsePoint()
        {
            if (_atvStaticController != null)
            {
                return _atvStaticController.AtvContainer.UseTransform.position;
            }

            return _model.Position;
        }

        // PORTED_RVA: 0x4a6677c
        protected override void OnMakeDynamicTransport()
        {
            if (_atvStaticController.DragBoxController != null)
            {
                _atvStaticController.DragBoxController.CachedTransform.SetParent(_transportMaker.DynamicTransportContainer.DragBoxTransform, false);
            }
        }

        // PORTED_RVA: 0x4a66834
        protected override void OnMakeStaticTransport()
        {
            _atvStaticController.RefreshUsePointPositions();
            if (_atvStaticController.DragBoxController != null)
            {
                _atvStaticController.DragBoxController.CachedTransform.SetParent(_atvStaticController.GetBoxSlot().Container.DragBoxTransform, false);
            }
        }

        // PORTED_RVA: 0x4a66918
        protected override void OnDispose()
        {
            _usePoint.UpdateProperty -= OnUpdateUsePoint;
        }

        // PORTED_RVA: 0x4a669bc
        public AtvGeneralController()
        {
        }
    }
}
