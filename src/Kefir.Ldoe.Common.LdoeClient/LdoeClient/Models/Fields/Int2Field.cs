// PORTED_CLASS: LdoeClient.Models.Fields.Int2Field
using Framework.Legacy.Ecs.Entity;
using LdoeClient.Models.Battle.Updater;
using LdoeClient.Models.Fields.Base;
using Models.Maths;
using Models.Model.Int2Model;

namespace LdoeClient.Models.Fields
{
    public class Int2Field : IListener
    {
        private readonly IUpdater<IEntity> _updater;
        private readonly IInt2Model _model;
        private bool _isDirty;
        private int _oldX;
        private int _oldY;

        // PORTED_RVA: 0x89abdbc
        // PORTED_RVA: 0x89abe58
        public event Int2ModelHandler ValueChanged;

        // PORTED_RVA: 0x89ac0c0
        public Int2 Value => _model.Value;

        // PORTED_RVA: 0x89abef4
        public Int2Field(IUpdater<IEntity> updater, IInt2Model model)
        {
            _updater = updater;
            _model = model;
        }

        // PORTED_RVA: 0x89abf38
        private void OnValueChanged(int oldX, int oldY, int newX, int newY)
        {
            if (!_isDirty)
            {
                _oldX = oldX;
                _oldY = oldY;
                _isDirty = true;
            }
        }

        // PORTED_RVA: 0x89abf54
        private void OnUpdated(long ts)
        {
            if (_isDirty)
            {
                _isDirty = false;
                ValueChanged?.Invoke(_oldX, _oldY, _model.Value.x, _model.Value.y);
            }
        }

        // PORTED_RVA: 0x89ac164
        public void AddListener()
        {
            _updater.Updated += OnUpdated;
            _model.ValueChanged += OnValueChanged;
        }

        // PORTED_RVA: 0x89ac310
        public void RemoveListener()
        {
            _updater.Updated -= OnUpdated;
            _model.ValueChanged -= OnValueChanged;
        }
    }
}
