// PORTED_CLASS: Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season10.DummyLocationObjectContainer
using System.Collections.Generic;
using Assets.Core.Game.Battle.Character;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Game.Battle.Location.Generation.LyingObjects.LyingObjectContainers.Season10
{
    public class DummyLocationObjectContainer : LyingObjectContainer
    {
        public SkinnedMeshRenderer DummyMeshRenderer;
        public Material DummyMaterial;
        public Animator AnimatorController;
        public int AnimatorPose;
        [Space]
        public int Head;
        public int Mask;
        public int Torso;
        public int Legs;
        public int Feet;
        private CharacterGenerationData _generatedView;
        private bool _bodyGenerated;

        // PORTED_RVA: 0x4afdf6c
        public override void Init(IViewContext viewContext)
        {
            base.Init(viewContext);
            GenerateDummyBody(viewContext);
        }

        // PORTED_RVA: 0x4afdf98
        private void GenerateDummyBody(IViewContext viewContext)
        {
            _generatedView = new CharacterGenerationData(0, 0, 0, -1, -1, Head, Mask, Torso, Legs, Feet, -1);
            CharacterGenerationController charGen = ((IMainSceneController)viewContext.SceneController).CharacterGeneration;
            List<SkinnedMeshRenderer> renderers = new List<SkinnedMeshRenderer> { DummyMeshRenderer };
            charGen.GenerateBody(renderers, _generatedView);
            _bodyGenerated = true;
            AnimatorController.SetInteger("DummyPose", AnimatorPose);
            Material sharedMaterial = DummyMeshRenderer.sharedMaterial;
            Texture mainTex = sharedMaterial != null ? sharedMaterial.GetTexture("_MainTex") : null;
            Texture emitTex = sharedMaterial != null ? sharedMaterial.GetTexture("_EmitTex") : null;
            float emitValue = sharedMaterial != null ? sharedMaterial.GetFloat("_EmitValue") : 0f;
            DummyMeshRenderer.material = DummyMaterial;
            MaterialPropertyBlock mpb = new MaterialPropertyBlock();
            mpb.SetTexture("_MainTex", mainTex);
            mpb.SetFloat("_EmitValue", emitValue);
            if (emitTex != null)
            {
                mpb.SetTexture("_EmitTex", emitTex);
            }
            DummyMeshRenderer.SetPropertyBlock(mpb);
            DummyMeshRenderer.material.SetOverrideTag("XRay", "Empty");
            DummyMeshRenderer.material.SetShaderPassEnabled("XRay", false);
        }

        // PORTED_RVA: 0x4afe4d4
        public override void Dispose()
        {
            if (_bodyGenerated)
            {
                CharacterGenerationController charGen = ((IMainSceneController)ViewContext.SceneController).CharacterGeneration;
                charGen.ReleaseBody(_generatedView);
                _bodyGenerated = false;
                if (DummyMeshRenderer != null)
                {
                    DummyMeshRenderer.sharedMesh = null;
                }
            }
            base.Dispose();
        }

        // PORTED_RVA: 0x4afe694
        public DummyLocationObjectContainer()
        {
            AnimatorPose = 8;
            Head = 3;
            Mask = -1;
            Torso = 5;
            Legs = 5;
            Feet = 5;
        }
    }
}
