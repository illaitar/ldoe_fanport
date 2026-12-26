// PORTED_CLASS: Assets.Core.Game.Battle.Builder.WeaponModsStructureController
using System;
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Builder
{
    public class WeaponModsStructureController : ControllerBase, IUseTargetController, ITargetController, ILocationObjectTargetController
    {
        public WeaponModsStructureContainer Container;
        private bool _isHome;
        private GameManager _manager;
        private SimpleLocationObject _locationObject;
        private LocationObjectController _locationObjectController;

        // PORTED_RVA: 0x4c53468
        // PORTED_RVA: 0x4c53518
        public event Action<ITargetController> OnDestroyObject;

        // PORTED_RVA: 0x4c535c8
        public float Radius => 0.5f;

        // PORTED_RVA: 0x4c535d0
        public string ControllerTag => "weapon_mods";

        // PORTED_RVA: 0x4c53610
        public Transform Transform => Container.UseTransform;

        // PORTED_RVA: 0x4c53628
        // PORTED_RVA: 0x4c53630
        public bool IsInitialized { get; private set; }

        // PORTED_RVA: 0x4c53638
        public Collider Collider => Container.Collider;

        // PORTED_RVA: 0x4c536b4
        public ILocationObject LocationObject
        {
            get
            {
                if (_locationObject != null)
                {
                    return _locationObject;
                }

                _locationObject = new SimpleLocationObject("weapon_mods");
                _locationObject.GetProperty<ActualProperty<Vector3>>("position").Value = Container.UseTransform.position;
                _locationObject.GetProperty<IPrimitiveProperty<Bounds>>("bounds").Value = Container.Collider.bounds;
                var battleController = (BattleController)GameManager.Instance.GameSceneManager.CurrentScene.SceneController;
                _locationObjectController = new LocationObjectController(_locationObject, battleController.BattleContext);
                _locationObjectController.Init();
                return _locationObject;
            }
        }

        // PORTED_RVA: 0x4c53650
        public void Init(GameManager manager)
        {
            _manager = manager;
            _isHome = manager.Player.GlobalMapMovement.IsHomeLocation;
            IsInitialized = true;
        }

        // PORTED_RVA: 0x4c536ac
        public bool CheckUse(CharacterModel model = null)
        {
            return _isHome;
        }

        // PORTED_RVA: 0x4c539b8
        public void UpdatePosition()
        {
            if (!IsInitialized)
            {
                return;
            }

            LocationObject.GetProperty<ActualProperty<Vector3>>("position").Value = Container.UseTransform.position;
            LocationObject.GetProperty<IPrimitiveProperty<Bounds>>("bounds").Value = Container.Collider.bounds;
        }

        // PORTED_RVA: 0x4c53c4c
        public override void Dispose()
        {
            if (_locationObjectController != null)
            {
                _locationObjectController.Dispose();
            }

            _locationObject = null;
            OnDestroyObject?.Invoke(this);
        }

        // PORTED_RVA: 0x4c53cac
        public WeaponModsStructureController()
        {
        }
    }
}
