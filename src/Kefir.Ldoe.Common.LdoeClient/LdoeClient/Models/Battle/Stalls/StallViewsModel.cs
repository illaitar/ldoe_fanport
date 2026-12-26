// PORTED_CLASS: LdoeClient.Models.Battle.Stalls.StallViewsModel
using System;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields;
using LdoeClient.Models.Fields.Base;
using Models.Entities;
using Models.Model.Stall;

namespace LdoeClient.Models.Battle.Stalls
{
    public class StallViewsModel : IStallViewsModel
    {
        private readonly IField<long> _viewsField;

        // PORTED_RVA: 0x8a29e28
        public event Action ViewsChanged;

        // PORTED_RVA: 0x8a29f84
        public long Views => _viewsField.Value;

        // PORTED_RVA: 0x8a265cc
        public StallViewsModel(IUpdater<IBattleWorldEntity> updater, IStall stall)
        {
            _viewsField = new GenericField<IStall, long>(
                updater,
                handler => stall.ViewsChanged += handler,
                handler => stall.ViewsChanged -= handler,
                () => stall.Views);
        }

        // PORTED_RVA: 0x8a29f68
        private void OnViewsChange(string entityid, long oldvalue, long newvalue)
        {
            ViewsChanged?.Invoke();
        }

        // PORTED_RVA: 0x8a271dc
        public void AddListener()
        {
            _viewsField.AddListener();
            _viewsField.ValueChanged += OnViewsChange;
        }

        // PORTED_RVA: 0x8a278fc
        public void RemoveListener()
        {
            _viewsField.RemoveListener();
            _viewsField.ValueChanged -= OnViewsChange;
        }
    }
}
