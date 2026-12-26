// PORTED_CLASS: Assets.Core.Game.Dialogs.Base.DialogsControllerBase
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using Common.ReactCore;
using Common.ReactCoreExtensions.Awaiters;
using Common.ReactCoreExtensions.Controllers;
using Common.ReactCoreExtensions.Awaiters.Trigger;

namespace Assets.Core.Game.Dialogs.Base
{
    public abstract class DialogsControllerBase : IController
    {
        protected readonly DialogsModel _model;
        private readonly AwaitComponentCollection _waiters = new AwaitComponentCollection();
        private readonly DictionaryControllersCollection<IDialogModel> _controllers = new DictionaryControllersCollection<IDialogModel>();

        // PORTED_RVA: 0x4dce884
        protected DialogsControllerBase(DialogsModel model)
        {
            _model = model;
        }

        // PORTED_RVA: 0x4dce960
        public void Activate()
        {
            _model.ShowDialog.Enqueued.OnCall += OnShowDialog;
            while (_model.ShowDialog.Count > 0)
            {
                ShowDialog(_model.ShowDialog.Dequeue());
            }
        }

        // PORTED_RVA: 0x4dcebf8
        public void Deactivate()
        {
            _model.ShowDialog.Enqueued.OnCall -= OnShowDialog;
            _waiters.Dispose();
            _controllers.Deactivate();
            _controllers.Clear();
            _model.CurrentDialogs.Clear();
            _model.HasCurrent.Value = false;
            _model.ShowDialog.Clear();
        }

        // PORTED_RVA: 0x4dcee0c
        private void OnShowDialog()
        {
            ShowDialog(_model.ShowDialog.Dequeue());
        }

        // PORTED_RVA: 0x4dceaec
        private async void ShowDialog(IDialogModel model)
        {
            if (!CanShow(model))
            {
                model.Close();
                return;
            }

            AwaitComponent waiter = _waiters.Add();
            _model.CurrentDialogs.Add(model);
            _model.HasCurrent.Value = true;
            model.Show();
            _controllers.Add(model, CreateDialogLoadController(model));
            await waiter.WaitForTrigger(model.CloseDialog);
            _waiters.Remove(waiter);
            _controllers.Remove(model);
            _model.CurrentDialogs.Remove(model);
            if (_model.CurrentDialogs.Count == 0)
            {
                _model.HasCurrent.Value = false;
            }
        }

        // PORTED_RVA: 0x4dcee3c
        protected virtual bool CanShow(IDialogModel model)
        {
            return true;
        }

        protected abstract IController CreateDialogLoadController(IDialogModel model);
    }
}
