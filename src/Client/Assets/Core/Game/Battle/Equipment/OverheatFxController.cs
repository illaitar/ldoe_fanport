// PORTED_CLASS: Assets.Core.Game.Battle.Equipment.OverheatFxController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Equipment
{
    public class OverheatFxController : global::Assets.Core.Game.ControllerBase
    {
        public global::UnityEngine.Renderer Renderer;
        [global::UnityEngine.SpaceAttribute]
        public global::UnityEngine.AnimationCurve ShootingEmissionIntencity;
        [global::UnityEngine.SpaceAttribute]
        private float _currentEmission;
        private int _shaderEmissionId;
        private float _emission;
        private float _emissionForwardSpeedIncrease;
        private float _emissionBackwardSpeedIncrease;
        private bool _emissionIncreaseForward = true;
        private bool _init;
        private global::Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack _stack;
        private global::UnityEngine.MaterialPropertyBlock _propertyBlock;

        // PORTED_RVA: 0x4aabdf4
        public void Init(global::Assets.Core.Models.InventoryModels.InventoryStack.OverheatInventoryStack stack)
        {
            _stack = stack;
            _shaderEmissionId = global::UnityEngine.Shader.PropertyToID("_EmitValue");
            _init = true;
            _emissionForwardSpeedIncrease = (float)(1.0 / _stack.OverheatDescription.OverheatTime);
            _emissionBackwardSpeedIncrease = (float)(1.0 / _stack.OverheatDescription.CooldownTime);
            _stack.TemperatureChanged += SetHeatEmission;
            _propertyBlock = new global::UnityEngine.MaterialPropertyBlock();
            Renderer.GetPropertyBlock(_propertyBlock);
        }

        // PORTED_RVA: 0x4aac474
        public void Update()
        {
            if (!_init)
            {
                return;
            }

            _propertyBlock.SetFloat(_shaderEmissionId, ShootingEmissionIntencity.Evaluate(_currentEmission));
            Renderer.SetPropertyBlock(_propertyBlock);
            float speed = _emissionIncreaseForward ? _emissionForwardSpeedIncrease : _emissionBackwardSpeedIncrease;
            _currentEmission = global::UnityEngine.Mathf.MoveTowards(
                _currentEmission,
                _emission,
                global::UnityEngine.Time.deltaTime * (speed * global::UnityEngine.Application.targetFrameRate));
        }

        // PORTED_RVA: 0x4aac588
        public void SetHeatEmission(double newTemperature)
        {
            _emissionIncreaseForward = newTemperature >= _emission;
            _emission = (float)(newTemperature / _stack.OverheatDescription.OverheatTime);
        }

        // PORTED_RVA: 0x4aac5cc
        public override void Dispose()
        {
            _init = false;
            _stack.TemperatureChanged -= SetHeatEmission;
        }

        // PORTED_RVA: 0x4aac660
        public OverheatFxController()
        {
        }
    }
}
