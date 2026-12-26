// PORTED_CLASS: Assets.Core.Game.Battle.Location.HarpoonLocationObjectTargetController
using Assets.Core.Game.Battle.Target;
using Assets.Core.Manager;
using Assets.Core.Models.Property;
using Assets.Core.Models.Users.LocationObject;
using Assets.Core.Models.Users.ObjectComponents;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location
{
    internal class HarpoonLocationObjectTargetController : HarpoonTargetController
    {
        private const string PullOutActionsKey = "harpoon_pullout";
        [SerializeField]
        private UseLocationObjectController _locationObjectController;

        // PORTED_RVA: 0x4abae94
        public LocationObjectModel LocationObjectModel => _locationObjectController?.LocationObject as LocationObjectModel;

        // PORTED_RVA: 0x4abaf18
        public override void PullOut(Vector3 pullDirection, Vector3 position)
        {
            if (!_ignorePullOut)
            {
                RunPullOutActions();
                Unlock();
                base.PullOut(pullDirection, position);
            }
        }

        // PORTED_RVA: 0x4abaf8c
        private void RunPullOutActions()
        {
            LocationObjectModel locationObjectModel = LocationObjectModel;
            if (locationObjectModel != null && locationObjectModel.TryGetProperty<IPrimitiveProperty<IActionRunnerComponentController>>(PullOutActionsKey, out IPrimitiveProperty<IActionRunnerComponentController> property))
            {
                property.Value.Run();
            }
        }

        // PORTED_RVA: 0x4abb0f4
        private void Unlock()
        {
            LocationObjectModel locationObjectModel = LocationObjectModel;
            if (locationObjectModel != null)
            {
                BattleController battleController = GameManager.Instance.GameSceneManager.CurrentScene.SceneController as BattleController;
                battleController.BattleContext.LocationModel.AddLocationObjectToRemoveOnLeaveLocationList(locationObjectModel);
            }
        }

        // PORTED_RVA: 0x4abb2d4
        public HarpoonLocationObjectTargetController()
        {
        }
    }
}
