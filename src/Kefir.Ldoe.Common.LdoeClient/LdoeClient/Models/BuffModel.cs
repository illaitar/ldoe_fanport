// PORTED_CLASS: LdoeClient.Models.BuffModel
using System;
using LdoeClient.Models.Fields.Base;
using Models.Model.ActiveBuff;

namespace LdoeClient.Models
{
    public class BuffModel : IListener
    {
        private readonly IActiveBuff _activeBuff;

        // PORTED_RVA: 0x8943758
        public event Action Changed;

        // PORTED_RVA: 0x89438c0
        public string Id => _activeBuff.Id;

        // PORTED_RVA: 0x8943960
        public int Level => _activeBuff.Level;

        // PORTED_RVA: 0x8943a04
        public long EndTs => _activeBuff.EndTs;

        // PORTED_RVA: 0x8943890
        public BuffModel(IActiveBuff activeBuff)
        {
            _activeBuff = activeBuff;
        }

        // PORTED_RVA: 0x8943aa8
        public void AddListener()
        {
            _activeBuff.ItemChanged += OnItemChanged;
        }

        // PORTED_RVA: 0x8943b98
        public void RemoveListener()
        {
            _activeBuff.ItemChanged -= OnItemChanged;
        }

        // PORTED_RVA: 0x8943c8c
        private void OnItemChanged(IActiveBuff item)
        {
            Changed?.Invoke();
        }
    }
}
