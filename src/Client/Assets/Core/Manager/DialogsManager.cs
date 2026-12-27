using System.Collections.Generic;
using Assets.Core.Game.Dialogs;
using Framework.Legacy.Core.Awaiter;
using Models.Unit;

namespace Assets.Core.Manager
{
    public class DialogsManager : MonoManagerBase
    {
        public DialogsController DialogsController;
        private GameManager _manager;

        public IAwaiter<Unit> InitProcess { get; private set; }

        private void Awake()
        {
            Awaiter<Unit> awaiter = new Awaiter<Unit>();
            awaiter.Complete(Unit.unit);
            InitProcess = awaiter;
        }

        public override IAwaiter<Unit> Init(GameManager manager, IDictionary<string, object> data = null)
        {
            _manager = manager;
            InitProcess = DialogsController.Init(_manager, null, "start_preload_dialogs");
            _manager.ModelView.ModalDialogModelView.SetDialogs(DialogsController);
            return CompletedAwaiter.Default<Unit>();
        }

        public override void Dispose()
        {
            _manager.ModelView.ModalDialogModelView.ClearDialogs();
            DialogsController.Dispose();
        }

        public DialogsManager()
        {
        }
    }
}
