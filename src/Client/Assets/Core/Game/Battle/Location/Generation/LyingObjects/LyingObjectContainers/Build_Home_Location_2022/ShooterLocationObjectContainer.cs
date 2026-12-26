// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Build_Home_Location_2022.ShooterLocationObjectContainer
using System.Collections.Generic;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Build_Home_Location_2022
{
    public class ShooterLocationObjectContainer : LyingObjectContainer, ILyingObjectTriggerContainer
    {
        public SkinnedMeshRenderer DummyMeshRenderer;
        public Material DummyMaterial;
        public Animator AnimatorController;
        public ParticleSystem ShootingSfx;
        [Space]
        public int Head = 3;
        public int Mask = -1;
        public int Torso = 5;
        public int Legs = 5;
        public int Feet = 5;
        private bool _currentState;
        private CharacterGenerationData _generatedView;
        private bool _bodyGenerated;

        // PORTED_RVA: 0x4b046a8
        public override void Init(IViewContext viewContext)
        {
            base.Init(viewContext);
            GenerateDummyBody(viewContext);
        }

        // PORTED_RVA: 0x4b046d4
        private void GenerateDummyBody(IViewContext viewContext)
        {
            _generatedView = new CharacterGenerationData(0, 0, 0, -1, -1, Head, Mask, Torso, Legs, Feet, -1);
            List<SkinnedMeshRenderer> renderers = new List<SkinnedMeshRenderer> { DummyMeshRenderer };
            _bodyGenerated = true;
            ((IMainSceneController)viewContext.SceneController).CharacterGeneration.GenerateBody(renderers, _generatedView);
            Material sharedMaterial = DummyMeshRenderer.sharedMaterial;
            Texture mainTex = sharedMaterial.GetTexture("_MainTex");
            Texture emitTex = sharedMaterial.GetTexture("_EmitTex");
            float emitValue = sharedMaterial.GetFloat("_EmitValue");
            Material material = new Material(DummyMaterial);
            material.SetTexture("_MainTex", mainTex);
            material.SetTexture("_EmitTex", emitTex);
            material.SetFloat("_EmitValue", emitValue);
            material.SetOverrideTag("XRay", "Empty");
            material.SetShaderPassEnabled("XRay", false);
            MaterialPropertyBlock properties = new MaterialPropertyBlock();
            properties.SetTexture("_MainTex", mainTex);
            properties.SetTexture("_EmitTex", emitTex);
            properties.SetFloat("_EmitValue", emitValue);
            DummyMeshRenderer.SetPropertyBlock(properties);
            DummyMeshRenderer.sharedMaterial = material;
        }

        // PORTED_RVA: 0x4b04bdc
        public override void Dispose()
        {
            if (_bodyGenerated)
            {
                ((IMainSceneController)ViewContext.SceneController).CharacterGeneration.ReleaseBody(_generatedView);
                _bodyGenerated = false;
            }

            DummyMeshRenderer.sharedMesh = null;
            base.Dispose();
        }

        // PORTED_RVA: 0x4b04d98
        public void InitTrigger(bool state)
        {
            _currentState = state;
        }

        // PORTED_RVA: 0x4b04da0
        public void UpdateTrigger(bool state)
        {
            if (_currentState == state)
            {
                return;
            }

            _currentState = state;
            if (state)
            {
                AnimatorController.SetTrigger("Start");
            }
        }

        // PORTED_RVA: 0x4b04e44
        public ShooterLocationObjectContainer()
        {
        }
    }
}
