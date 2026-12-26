// PORTED_CLASS: Assets.Core.Game.Battle.Location.Triggers.BunkerGeneratorCoomingSoonTriggerController
using Assets.Core.Manager;
using Assets.Core.Models.Characters;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Triggers
{
    public class BunkerGeneratorCoomingSoonTriggerController : UseTriggerController
    {
        private LocationObjectController _locationObjectController;

        // PORTED_RVA: 0x4ac095c
        public override string ControllerTag => "bunker_generator_cooming_soon";

        // PORTED_RVA: 0x4ac099c
        public override ILocationObject LocationObject
        {
            get
            {
                if (_locationObject == null)
                {
                    _locationObject = new SimpleLocationObject(ControllerTag);
                    _locationObject.GetProperty<ActualProperty<Vector3>>("position").Value = Transform.position;
                    _locationObject.SetBounds(Collider.bounds);
                    BattleController battleController = (BattleController)GameManager.Instance.GameSceneManager.CurrentScene.SceneController;
                    _locationObjectController = new LocationObjectController(_locationObject, battleController.BattleContext);
                    _locationObjectController.Init();
                }
                return _locationObject;
            }
        }

        // PORTED_RVA: 0x4ac0bfc
        public override bool CheckUse(CharacterModel model = default)
        {
            return true;
        }

        // PORTED_RVA: 0x4ac0c04
        private void OnDestroy()
        {
            if (_locationObjectController != null)
            {
                _locationObjectController.Dispose();
            }
            _locationObject = null;
            CallDestroyed();
        }

        // PORTED_RVA: 0x4ac0c84
        public BunkerGeneratorCoomingSoonTriggerController()
        {
        }
    }
}
