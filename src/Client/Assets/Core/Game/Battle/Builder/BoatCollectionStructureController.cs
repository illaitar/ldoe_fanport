// PORTED_CLASS: Assets.Core.Game.Battle.Builder.BoatCollectionStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public class BoatCollectionStructureController : global::Assets.Core.Game.Battle.Builder.CollectionStructureController
    {
        [global::UnityEngine.SerializeField]
        private global::Assets.Core.Game.Battle.Builder.BoatRadioController _boatRadioController;
        private global::Assets.Core.Game.Dialogs.DialogsController _dialogsController;
        private string _currentReplicaId;
        private string _lastReplicaId;

        // PORTED_RVA: 0x4befdec
        protected override void OnAttach()
        {
            base.OnAttach();
            _dialogsController = BattleController.DialogsController;
            _boatRadioController.Init(Manager.References.ContentViews[BuildingCollection.Description.Id], BattleController.BattleUiController);
            _dialogsController.OnDialogHide += OnDialogHide;
        }

        // PORTED_RVA: 0x4bf045c
        protected override void OnCollectionPartComplete(string replicaId)
        {
            _currentReplicaId = replicaId;
        }

        // PORTED_RVA: 0x4bf046c
        private void OnDialogHide(global::Assets.Core.Game.Dialogs.DialogController curDialog)
        {
            if (CheckToShowReplica(curDialog))
            {
                _boatRadioController.ShowMessage(_currentReplicaId);
                _lastReplicaId = _currentReplicaId;
            }
        }

        // PORTED_RVA: 0x4bf0800
        protected override void OnCollectionIsCompleted()
        {
            _currentReplicaId = "completed";
        }

        // PORTED_RVA: 0x4bf04ac
        private bool CheckToShowReplica(global::Assets.Core.Game.Dialogs.DialogController curDialog)
        {
            if (curDialog is global::Assets.Core.Game.Dialogs.Inventory.BaseCollectionDialog collectionDialog)
            {
                if (collectionDialog.Collection.Description.Id == BuildingCollection.Description.Id)
                {
                    return !string.Equals(_currentReplicaId, _lastReplicaId);
                }
            }

            return false;
        }

        // PORTED_RVA: 0x4bf084c
        public override void Dispose()
        {
            base.Dispose();
            if (_dialogsController != null && _dialogsController.InitedController)
            {
                _dialogsController.OnDialogHide -= OnDialogHide;
            }

            _boatRadioController.Dispose();
        }

        // PORTED_RVA: 0x4bf0938
        public BoatCollectionStructureController()
        {
        }
    }
}
