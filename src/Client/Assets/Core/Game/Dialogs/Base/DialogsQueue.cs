// PORTED_CLASS: Assets.Core.Game.Dialogs.Base.DialogsQueue
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections.Generic;
using Common.ReactCore;

namespace Assets.Core.Game.Dialogs.Base
{
    public sealed class DialogsQueue
    {
        private readonly Queue<DialogModel> _dialogs = new Queue<DialogModel>();
        private readonly Trigger _enqueued = new Trigger();

        // PORTED_RVA: 0x4dcfabc
        public ITrigger Enqueued => _enqueued;

        // PORTED_RVA: 0x4dcebb0
        public int Count => _dialogs.Count;

        // PORTED_RVA: 0x4dcf4a8
        public void Enqueue(DialogModel model)
        {
            _dialogs.Enqueue(model);
            _enqueued.Call();
        }

        // PORTED_RVA: 0x4dcea9c
        public DialogModel Dequeue()
        {
            return _dialogs.Dequeue();
        }

        // PORTED_RVA: 0x4dcedbc
        public void Clear()
        {
            _dialogs.Clear();
        }

        // PORTED_RVA: 0x4dcf804
        public DialogsQueue()
        {
        }
    }
}
