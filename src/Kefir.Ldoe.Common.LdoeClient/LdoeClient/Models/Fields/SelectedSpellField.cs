// PORTED_CLASS: LdoeClient.Models.Fields.SelectedSpellField
using System;
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Model.Spell;

namespace LdoeClient.Models.Fields
{
    public class SelectedSpellField : ISelectedSpellField, IListener
    {
        private readonly IUpdater<IEntity> _updater;
        private readonly ISelectedSpell _selectedSpell;
        private bool _isDirty;

        // PORTED_RVA: 0x89ae4d0
        // PORTED_RVA: 0x89ae56c
        public event Action Changed;

        // PORTED_RVA: 0x89ae9e0
        public ISelectedSpell SelectedSpell => _selectedSpell;

        // PORTED_RVA: 0x89ae608
        public SelectedSpellField(IUpdater<IEntity> updater, ISelectedSpell selectedSpell)
        {
            _updater = updater;
            _selectedSpell = selectedSpell;
        }

        // PORTED_RVA: 0x89ae64c
        private void OnSelectedSpellChanged()
        {
            _isDirty = true;
        }

        // PORTED_RVA: 0x89ae658
        public void AddListener()
        {
            _updater.Updated += OnUpdated;
            _selectedSpell.SelectedSpellChanged += OnSelectedSpellChanged;
        }

        // PORTED_RVA: 0x89ae804
        private void OnUpdated(long ts)
        {
            if (_isDirty)
            {
                _isDirty = false;
                Changed?.Invoke();
            }
        }

        // PORTED_RVA: 0x89ae82c
        public void RemoveListener()
        {
            _updater.Updated -= OnUpdated;
            _selectedSpell.SelectedSpellChanged -= OnSelectedSpellChanged;
        }
    }
}
