// PORTED_CLASS: Assets.Core.DynamicObjectsLoaders.BakedDecorationsLoader
using System.Collections.Generic;
using System.Threading.Tasks;
using Assets.Core.Any.BakedToScriptableObjectLevel;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;

namespace Assets.Core.DynamicObjectsLoaders
{
    public class BakedDecorationsLoader : DynamicObjectsLoaderBase
    {
        protected readonly IList<int> _acceptableLayers;
        protected readonly int _defaultLayer;
        private readonly string _addressablesLink;
        private readonly int _objectsPerFrame;
        private readonly Vector3 _place;
        private readonly string _sceneName;
        private readonly int _variantIndex;

        // PORTED_RVA: 0x5b68d84
        public BakedDecorationsLoader(string addressablesLink, int objectsPerFrame, IDictionary<string, object> param)
            : base(param)
        {
            _addressablesLink = addressablesLink;
            _objectsPerFrame = objectsPerFrame;
            _place = (Vector3)_param["place"];
            _sceneName = _param.GetString("scene_name", string.Empty);
            _acceptableLayers = (IList<int>)_param["acceptable_layers"];
            _defaultLayer = _param.GetInt("default_layer", 0);
            _variantIndex = _param.GetInt("material_variant_index", -1);
        }

        // PORTED_RVA: 0x5b690ac
        public override async IAwaiter<LoadedObjects> Load()
        {
            AsyncOperationHandle<BakedDecorations> handle = await LoadAssets<BakedDecorations>(_addressablesLink);
            List<GameObject> objects = await GenerateDecorations(handle.Result, _objectsPerFrame);
            return new LoadedObjects(handle, objects);
        }

        // PORTED_RVA: 0x5b6917c
        private async IAwaiter<List<GameObject>> GenerateDecorations(BakedDecorations decorations, int objectsPerFrame)
        {
            List<GameObject> result = new List<GameObject>();
            int frameCount = 0;
            foreach (Decoration decoration in decorations.Objects)
            {
                if (frameCount >= objectsPerFrame)
                {
                    frameCount = 0;
                    await Task.Yield();
                }

                GameObject go = CreateDecoration(decoration);
                go.transform.position += _place;
                SceneManager.MoveGameObjectToScene(go, SceneManager.GetSceneByName(_sceneName));
                result.Add(go);
                frameCount++;
            }

            return result;
        }

        // PORTED_RVA: 0x5b69270
        protected virtual GameObject CreateDecoration(Decoration decoration)
        {
            GameObject go = new GameObject();
            go.layer = _acceptableLayers.Contains(decoration.Layer) ? decoration.Layer : _defaultLayer;
            MeshRenderer meshRenderer = go.AddComponent<MeshRenderer>();
            meshRenderer.materials = GetMaterials(decoration);
            ApplyShadowSettings(meshRenderer, decoration);
            meshRenderer.allowOcclusionWhenDynamic = true;
            meshRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;
            MeshFilter meshFilter = go.AddComponent<MeshFilter>();
            meshFilter.mesh = decoration.Mesh;
            go.transform.position = decoration.Position;
            go.transform.rotation = decoration.Rotation;
            go.transform.SetGlobalScale(decoration.Scale);
            return go;
        }

        // PORTED_RVA: 0x5b69698
        protected static void ApplyShadowSettings(MeshRenderer meshRenderer, Decoration decoration)
        {
            meshRenderer.shadowCastingMode = decoration.HasShadowSettings ? decoration.ShadowCastingMode : ShadowCastingMode.On;
            meshRenderer.receiveShadows = !decoration.HasShadowSettings || decoration.ReceiveShadows;
        }

        // PORTED_RVA: 0x5b69474
        private Material[] GetMaterials(Decoration decoration)
        {
            if (_variantIndex == -1)
            {
                return decoration.Materials;
            }

            List<Material> materials = new List<Material>(decoration.Materials.Length);
            for (int i = 0; i < decoration.Materials.Length; i++)
            {
                Material mat = decoration.Materials[i];
                if (mat != null && decoration.TryGetMaterialVariant(mat, out List<Material> variants) && _variantIndex < variants.Count)
                {
                    materials.Add(variants[_variantIndex]);
                }
            }

            return materials.ToArray();
        }
    }
}
