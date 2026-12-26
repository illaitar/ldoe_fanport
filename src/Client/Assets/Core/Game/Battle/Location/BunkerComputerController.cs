// PORTED_CLASS: Assets.Core.Game.Battle.Location.BunkerComputerController
using System;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.CodeLocations;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    public class BunkerComputerController : ControllerBase, IUseTargetController, ITargetController, ILocationObjectTargetController
    {
        public BunkerComputerContainer Container;
        private GameManager _manager;
        private CodeLocation _codeLocation;
        private SimpleLocationObject _locationObject;
        private LocationObjectController _locationObjectController;
        private ActualProperty<Vector3> _actualPosition;
        private ActualProperty<Bounds> _actualBounds;

        // PORTED_RVA: 0x4ab738c
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4ab7384
        public ILocationObject LocationObject => _locationObject;

        // PORTED_RVA: 0x4ab74ec
        public float Radius => Container.Radius;

        // PORTED_RVA: 0x4ab7504
        public string ControllerTag => "bunker_computer";

        // PORTED_RVA: 0x4ab7544
        public Transform Transform => Container.Transform;

        // PORTED_RVA: 0x4ab755c
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4ab756c
        public Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4ab7584
        public CodeLocation CodeLocation => _codeLocation;

        // PORTED_RVA: 0x4ab758c
        public GameObject ScreenBlocker => Container.ScreenBlocker;

        // PORTED_RVA: 0x4ab75a4
        public GameObject Lamp => Container.Lamp;

        // PORTED_RVA: 0x4ab75bc
        public ParticleSystem TerminalSfx => Container.TerminalSfx;

        // PORTED_RVA: 0x4ab75d4
        public void Init(GameManager manager, BattleController battleController, LocationModel location)
        {
            _manager = manager;
            _codeLocation = _manager.Player.GlobalMapMovement.CodeLocationsCollection.Dictionary[_manager.Player.GlobalMapMovement.GlobalMapLocationDescription.CodeLocation];
            IsInitialized = true;
            _locationObject = new SimpleLocationObject("bunker_computer");
            _locationObject.SetBounds(Container.Collider.bounds);
            _locationObject.SetAsPrimitiveProperty("unlocked", _codeLocation.CheckUnlocked());
            _locationObject.SetProperty("code_location", _codeLocation);
            _actualPosition = _locationObject.GetProperty<ActualProperty<Vector3>>("position");
            _actualPosition.UpdateProperty += OnUpdatePosition;
            _actualBounds = _locationObject.GetProperty<ActualProperty<Bounds>>("bounds");
            _actualBounds.UpdateProperty += OnUpdateBounds;
            _locationObjectController = new LocationObjectController(_locationObject, battleController.BattleContext);
            _locationObjectController.Init();
        }

        // PORTED_RVA: 0x4ab799c
        protected virtual Vector3 OnUpdatePosition()
        {
            return Container.Transform.position;
        }

        // PORTED_RVA: 0x4ab79c0
        protected virtual Bounds OnUpdateBounds()
        {
            return Container.Collider.bounds;
        }

        // PORTED_RVA: 0x4ab7a08
        public bool CheckUse(CharacterModel model = default)
        {
            return !_codeLocation.CheckUnlocked();
        }

        // PORTED_RVA: 0x4ab7a30
        public override void Dispose()
        {
            IsInitialized = false;
            if (_actualPosition != null)
            {
                _actualPosition.UpdateProperty -= OnUpdatePosition;
            }
            if (_actualBounds != null)
            {
                _actualBounds.UpdateProperty -= OnUpdateBounds;
            }
            _locationObjectController.Dispose();
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4ab7b64
        public BunkerComputerController()
        {
        }
    }
}
