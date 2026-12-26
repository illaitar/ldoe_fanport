// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.SettlementCageController
using System.Collections;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation
{
    public class SettlementCageController : global::Assets.Core.Game.Battle.Location.Generation.LocationDecorController
    {
        private global::Assets.Core.Game.Battle.Location.Generation.SettlementCageContainer _container;
        private const string PlayerTrigger = "player_stay_trigger";
        private bool _canClose;
        private bool _closed;

        // PORTED_RVA: 0x4adb524
        public override void Init(global::Assets.Core.Manager.GameManager manager, global::Assets.Core.Game.Battle.BattleController battleController, global::Assets.Core.Models.Users.LocationModel location, global::Assets.Core.Models.DecorObjects.Views.LocationDecorObjectView view)
        {
            base.Init(manager, battleController, location, view);
            _container = (SettlementCageContainer)Container;
            LocationModel.TriggerChanged += OnTriggerChanged;
        }

        // PORTED_RVA: 0x4adb670
        private void OnTriggerChanged(string triggerId, bool value)
        {
            if (View.TriggerId == triggerId)
            {
                _canClose = value;
                if (!LocationModel.CheckTrigger("player_stay_trigger"))
                {
                    if (value)
                    {
                        CloseDoor();
                    }
                    else
                    {
                        OpenDoor();
                    }
                }
            }
            else if (_canClose && "player_stay_trigger" == triggerId && !value)
            {
                CloseDoor();
            }
        }

        // PORTED_RVA: 0x4adb808
        private void OpenDoor()
        {
            if (_closed)
            {
                _closed = false;
                _container.CageAnimator.SetTrigger("Open");
                _container.ObstacleDoor.SetActive(false);
                StartCoroutine(PlayFxAnimation(0.05f));
            }
        }

        // PORTED_RVA: 0x4adb754
        private void CloseDoor()
        {
            if (!_closed)
            {
                _closed = true;
                _container.CageAnimator.SetTrigger("Close");
                _container.ObstacleDoor.SetActive(true);
                StartCoroutine(PlayFxAnimation(0.05f));
            }
        }

        // PORTED_RVA: 0x4adb8b8
        // PORTED_RVA: 0x4adba0c
        private global::System.Collections.IEnumerator PlayFxAnimation(float time)
        {
            yield return new WaitForSeconds(time);
            _container.SfxController.Play();
        }

        // PORTED_RVA: 0x4adb95c
        public override void Dispose()
        {
            base.Dispose();
            StopAllCoroutines();
            LocationModel.TriggerChanged -= OnTriggerChanged;
        }

        // PORTED_RVA: 0x4adba00
        public SettlementCageController()
        {
        }
    }
}
