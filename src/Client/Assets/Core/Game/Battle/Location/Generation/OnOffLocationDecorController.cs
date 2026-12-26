// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.OnOffLocationDecorController
using Extensions;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class OnOffLocationDecorController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        private global::Assets.Core.Game.Battle.Location.Generation.OnOffLocationDecorContainer _container;

        // PORTED_RVA: 0x4ad67b4
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            _container = (OnOffLocationDecorContainer)Container;
            base.Init(manager, battleController, location, view);
            LocationModel.TriggerChanged += OnTriggerChanged;
            UpdateState(LocationModel.CheckTrigger(View.TriggerId));
        }

        // PORTED_RVA: 0x4ad6a6c
        private void OnTriggerChanged(string triggerid, bool value)
        {
            if (triggerid == View.TriggerId)
            {
                UpdateState(value);
            }
        }

        // PORTED_RVA: 0x4ad692c
        private void UpdateState(bool triggerValue)
        {
            foreach (GameObject onOffObject in _container.OnOffObjects)
            {
                onOffObject.SetSafeActive(!triggerValue);
            }
        }

        // PORTED_RVA: 0x4ad6ac0
        public override void Dispose()
        {
            if (LocationModel != null)
            {
                LocationModel.TriggerChanged -= OnTriggerChanged;
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4ad6b4c
        public OnOffLocationDecorController()
        {
        }
    }
}
