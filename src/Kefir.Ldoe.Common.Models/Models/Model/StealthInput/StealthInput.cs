// PORTED_CLASS: Models.Model.StealthInput.StealthInput
using Framework.Legacy.Core.Identified;
using Framework.Legacy.Core.Property;
using Framework.Legacy.Ecs.Entity;
using Framework.Legacy.Ecs.Model;

namespace Models.Model.StealthInput
{
    public class StealthInput : Framework.Legacy.Ecs.Model.Model, IStealthInput, IModel, IProperty, IIdentified
    {
        private bool _isHaveInput;
        private bool _isEnterStealth;
        private bool _isLeaveStealth;

        // PORTED_RVA: 0x8b3d718
        public bool IsHaveInput => _isHaveInput;

        // PORTED_RVA: 0x8b3d720
        public bool IsEnterStealth => _isEnterStealth;

        // PORTED_RVA: 0x8b3d728
        public bool IsLeaveStealth => _isLeaveStealth;

        // PORTED_RVA: 0x8b3d710
        public StealthInput(string id, IEntity entity)
            : base(id, entity)
        {
        }

        // PORTED_RVA: 0x8b3d730
        public void SetEnterStealthInput()
        {
            _isHaveInput = true;
            _isEnterStealth = true;
            _isLeaveStealth = false;
        }

        // PORTED_RVA: 0x8b3d740
        public void SetLeaveStealthInput()
        {
            _isHaveInput = true;
            _isEnterStealth = false;
            _isLeaveStealth = true;
        }

        // PORTED_RVA: 0x8b3d750
        public void Clear()
        {
            _isHaveInput = false;
            _isEnterStealth = false;
            _isLeaveStealth = false;
        }
    }
}
