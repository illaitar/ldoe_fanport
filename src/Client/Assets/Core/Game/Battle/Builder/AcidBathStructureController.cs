// PORTED_CLASS: Assets.Core.Game.Battle.Builder.AcidBathStructureController
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Assets.Core.Game.Battle.Builder
{
    public sealed class AcidBathStructureController : global::Assets.Core.Game.Battle.Builder.DragBoxOpenStructureController
    {
        private global::Assets.Core.Game.Battle.Builder.AcidBathStructureContainer _acidBathContainer;
        private float _emission;
        private float _emissionNext;
        private int _propertyEmitValue;
        private int _propertyColor;
        private bool _inited;

        // PORTED_RVA: 0x4bef304
        protected override string SetBoxSound => "sounds_other_chest_zombie_to_acid";

        // PORTED_RVA: 0x4bef344
        protected override void OnInit()
        {
            _acidBathContainer = (global::Assets.Core.Game.Battle.Builder.AcidBathStructureContainer)Container;
            base.OnInit();
            _propertyEmitValue = global::UnityEngine.Shader.PropertyToID("_EmitValue");
            _propertyColor = global::UnityEngine.Shader.PropertyToID("_Color");
        }

        // PORTED_RVA: 0x4bef458
        protected override void OnAttach()
        {
            base.OnAttach();
            _inited = true;
        }

        // PORTED_RVA: 0x4bef478
        protected override void OnStartFx()
        {
            _acidBathContainer.SteamSfx.Play(true);
            _emissionNext = 1f;
        }

        // PORTED_RVA: 0x4bef4b8
        protected override void WorkbenchOnStopped(global::Assets.Core.Models.Builder.Workbench.IWorkbench workbench)
        {
            _acidBathContainer.SteamSfx.Stop(true);
            _emissionNext = 0f;
            base.WorkbenchOnStopped(workbench);
        }

        // PORTED_RVA: 0x4bef504
        public override bool CheckUse(global::Assets.Core.Models.Characters.CharacterModel model = null)
        {
            return base.CheckUse(model) && BattleController.IsHome;
        }

        // PORTED_RVA: 0x4bef540
        public override void TakeTheBox(global::Assets.Core.Game.Battle.Character.CharacterController controller, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell selectedCell)
        {
            controller.CharacterContainer.AnimatorController.TakeTheBox(1, null);
            StartCoroutine(DelayedTakeBox(0.7f, selectedCell));
        }

        // PORTED_RVA: 0x4bef5a4
        private global::System.Collections.IEnumerator DelayedTakeBox(float delay, global::Assets.Core.Models.InventoryModels.InventoryCell.IInventoryCell selectedCell)
        {
            yield return new global::UnityEngine.WaitForSeconds(delay);
            if (!_characterModel.IsDead)
            {
                if (Manager.SoundManager != null)
                {
                    Manager.SoundManager.PlaySound(SetBoxSound);
                }

                _characterDragBoxCell.Add(selectedCell.Stack);
                selectedCell.Clear();
            }
        }

        // PORTED_RVA: 0x4bef664
        protected override void Update()
        {
            if (!_inited)
            {
                return;
            }

            base.Update();
            _emission = global::UnityEngine.Mathf.MoveTowards(_emission, _emissionNext, global::UnityEngine.Time.deltaTime);
            _acidBathContainer.DefaultMaterial.SetFloat(_propertyEmitValue, _emission);
            global::UnityEngine.MaterialPropertyBlock block = new global::UnityEngine.MaterialPropertyBlock();
            block.SetColor(_propertyColor, global::UnityEngine.Color.Lerp(_acidBathContainer.WaterColorOff, _acidBathContainer.WaterColorOn, _emission));
            _acidBathContainer.WaterRenderer.SetPropertyBlock(block);
        }

        // PORTED_RVA: 0x4bef7a8
        public AcidBathStructureController()
        {
        }
    }
}
