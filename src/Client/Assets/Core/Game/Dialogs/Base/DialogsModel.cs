// PORTED_CLASS: Assets.Core.Game.Dialogs.Base.DialogsModel
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Linq;
using Common.ReactCore;
using Common.ReactCoreExtensions.EventCollections;

namespace Assets.Core.Game.Dialogs.Base
{
    public sealed class DialogsModel
    {
        // PORTED_RVA: 0x4dcf434
        public EventList<IDialogModel> CurrentDialogs { get; } = new EventList<IDialogModel>();

        // PORTED_RVA: 0x4dcf43c
        public Property<bool> HasCurrent { get; } = new Property<bool>(false);

        // PORTED_RVA: 0x4dcf444
        public DialogsQueue ShowDialog { get; } = new DialogsQueue();

        // PORTED_RVA: 0x4dcf44c
        public IDialogModel CurrentDialog => CurrentDialogs.LastOrDefault();

        // PORTED_RVA: 0x4dcf494
        public void Show(DialogModel model)
        {
            ShowDialog.Enqueue(model);
        }

        // PORTED_RVA: 0x4dcf510
        public bool HasDialog(string dialogId)
        {
            return CurrentDialogs.Any(current => current.DialogDescription.Id == dialogId);
        }

        // PORTED_RVA: 0x4dcf600
        public bool IsDialogShown(string dialogId)
        {
            return CurrentDialogs.Any(current => current.DialogDescription.Id == dialogId && current.IsShow.Value);
        }

        // PORTED_RVA: 0x6615dc8
        public bool TryGetDialog<T>(out T dialogModel) where T : DialogModel
        {
            foreach (IDialogModel current in CurrentDialogs)
            {
                if (current is T typed)
                {
                    dialogModel = typed;
                    return true;
                }
            }

            dialogModel = null;
            return false;
        }

        // PORTED_RVA: 0x4dcf6f0
        public DialogsModel()
        {
        }
    }
}
