// PORTED_CLASS: Assets.Core.Game.Battle.Transport.GeneralTransportController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Transport
{
    public abstract class GeneralTransportController
    {
        protected global::Assets.Core.Models.Transport.TransportModel _model;
        protected global::Assets.Core.Game.Battle.Transport.TransportMaker _transportMaker;
        private global::Assets.Core.Game.Battle.Transport.StaticTransportContainer _staticTransportContainer;
        private global::Assets.Core.Game.Battle.BattleController _battleController;
        private bool _isSelf;
        private global::Assets.Core.Models.Users.LocationObject.LocationObjectController _transportLocationObjectController;

        // PORTED_RVA: 0x4a50d08
        // PORTED_RVA: 0x4a50da4
        public event global::System.Action TransportStateChanged;

        // PORTED_RVA: 0x4a50e40
        public global::Assets.Core.Game.Battle.Transport.StaticTransportContainer StaticTransportContainer => _staticTransportContainer;

        // PORTED_RVA: 0x4a50e48
        public global::Assets.Core.Game.Battle.Transport.Motorcycle.DynamicTransportContainer DynamicTransportContainer => _transportMaker.DynamicTransportContainer;

        // PORTED_RVA: 0x4a50e60
        public global::Assets.Core.Game.Battle.Transport.StaticTransportController StaticTransport => _transportMaker.StaticTransport;

        // PORTED_RVA: 0x4a50e78
        public global::Assets.Core.Game.Battle.Transport.DynamicTransportController DynamicTransport => _transportMaker.DynamicTransport;

        // PORTED_RVA: 0x4a50e90
        public global::Assets.Core.Any.IPlaceholderOwner CurrentPlaceholderOwner => _transportMaker.CurrentPlaceholderOwner;

        // PORTED_RVA: 0x4a50ea8
        public global::Assets.Core.Models.Transport.TransportModel TransportModel => _model;

        // PORTED_RVA: 0x4a50eb0
        // PORTED_RVA: 0x4a50eb8
        public bool InitedController { get; private set; }

        // PORTED_RVA: 0x4a50ec0
        public void Init(global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Transport.StaticTransportContainer container, global::Assets.Core.Models.Transport.TransportModel model, bool isSelf)
        {
            if (InitedController)
            {
                return;
            }

            InitedController = true;
            _staticTransportContainer = container;
            _battleController = battleController;
            _model = model;
            _isSelf = isSelf;
            _transportLocationObjectController = new global::Assets.Core.Models.Users.LocationObject.LocationObjectController(_model, _battleController.BattleContext);
            _transportLocationObjectController.Init();
            _model.SetPosition(container.RootTransform.position);
            _model.SetRotation(container.RootTransform.rotation);
            _model.SetBounds(container.UseCollider.bounds);
            _model.OnPaintChanged += OnPaintChanged;
            _model.OnPositionReset += OnPositionReset;
            _transportMaker = new global::Assets.Core.Game.Battle.Transport.TransportMaker(battleController, container, model, isSelf);
            OnInit(battleController, container, model, isSelf);
            _transportMaker.StaticTransport.RefreshBoxSlotPosition();
            _transportMaker.SetTransportPaint(_model.PaintPattern);
            TransportStateChanged?.Invoke();
        }

        // PORTED_RVA: 0x4a5150c
        public void MakeStaticTransport()
        {
            _transportMaker.MakeStaticTransport(_isSelf);
            TransportStateChanged?.Invoke();
            OnMakeStaticTransport();
            _transportMaker.DestroyDynamicTransport();
            _transportMaker.StaticTransport.RefreshBoxSlotPosition();
        }

        // PORTED_RVA: 0x4a51940
        public void MakeDynamicTransport(global::UnityEngine.Transform parent)
        {
            _transportMaker.MakeDynamicTransport(parent);
            TransportStateChanged?.Invoke();
            OnMakeDynamicTransport();
        }

        // PORTED_RVA: 0x4a514f4
        private void OnPaintChanged(global::Assets.Core.Models.Transport.TransportModel model, string oldPaint, string newPaint)
        {
            _transportMaker.SetTransportPaint(newPaint);
        }

        // PORTED_RVA: 0x4a51ed8
        private void OnPositionReset(global::UnityEngine.Vector3 position, float rotation)
        {
            _staticTransportContainer.RootTransform.position = position;
            _staticTransportContainer.RootTransform.rotation = global::UnityEngine.Quaternion.Euler(0f, rotation, 0f);
        }

        protected abstract void OnMakeDynamicTransport();
        protected abstract void OnMakeStaticTransport();
        protected abstract void OnInit(global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Game.Battle.Transport.StaticTransportContainer container, global::Assets.Core.Models.Transport.TransportModel model, bool isSelf);
        protected abstract void OnDispose();

        // PORTED_RVA: 0x4a51f58
        public void Dispose()
        {
            if (!InitedController)
            {
                return;
            }

            InitedController = false;
            _model.OnPaintChanged -= OnPaintChanged;
            _model.OnPositionReset -= OnPositionReset;
            _battleController.Location.HysteresisZoneLocationObject.RemoveObject(_model);
            _transportLocationObjectController.Dispose();
            _transportLocationObjectController = null;
            _transportMaker.Dispose();
            _staticTransportContainer.Dispose();
            OnDispose();
        }

        // PORTED_RVA: 0x4a52288
        protected GeneralTransportController()
        {
        }
    }
}
