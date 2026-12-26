// PORTED_CLASS: LdoeClient.Models.AbstractUserModel
using System;
using LdoeClient.Models.Battle;

namespace LdoeClient.Models
{
    public abstract class AbstractUserModel : FieldsModel, IAbstractUserModel
    {
        private bool _isInited;

        // PORTED_RVA: 0x8942b08
        // PORTED_RVA: 0x8942bb8
        public event Action<bool> Inited;

        // PORTED_RVA: 0x8942c68
        // PORTED_RVA: 0x8942d04
        public event Action Updated;

        // PORTED_RVA: 0x8942da0
        public bool IsInited => _isInited;

        // PORTED_RVA: 0x8942da8
        // PORTED_RVA: 0x8942db0
        public long DataVersion { get; private set; }

        // PORTED_RVA: 0x8942db8
        public void Disconnect()
        {
            _isInited = false;
        }

        // PORTED_RVA: 0x8942dc0
        public virtual void Whole(bool isFirstWhole)
        {
            _isInited = true;
            DataVersion++;
            Inited?.Invoke(isFirstWhole);
            CallUpdated();
        }

        // PORTED_RVA: 0x8942e38
        public virtual void Diff()
        {
            DataVersion++;
            CallUpdated();
        }

        // PORTED_RVA: 0x8942e1c
        private void CallUpdated()
        {
            Updated?.Invoke();
        }

        // PORTED_RVA: 0x8942e5c
        protected AbstractUserModel()
        {
        }
    }
}
