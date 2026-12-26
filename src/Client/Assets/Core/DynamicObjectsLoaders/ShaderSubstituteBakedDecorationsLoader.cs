// PORTED_CLASS: Assets.Core.DynamicObjectsLoaders.ShaderSubstituteBakedDecorationsLoader
using System.Collections.Generic;
using Assets.Core.Any.BakedToScriptableObjectLevel;
using Assets.Core.Models.Users.LocationObject;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Assets.Core.DynamicObjectsLoaders
{
    public class ShaderSubstituteBakedDecorationsLoader : BakedDecorationsLoader
    {
        private readonly string _shaderLink;
        private readonly HashSet<string> _materialShaderNameFilter;
        private readonly bool _include;
        private Shader _shaderSubstitute;

        // PORTED_RVA: 0x5b6a474
        public ShaderSubstituteBakedDecorationsLoader(string addressablesLink, int objectsPerFrame, IDictionary<string, object> param)
            : base(addressablesLink, objectsPerFrame, param)
        {
            _shaderLink = _param.GetString("substitute_shader_link", string.Empty);
            _materialShaderNameFilter = _param.GetHashSetString("material_shader_name_filter");
            _include = _param.GetBool("include", false);
        }

        // PORTED_RVA: 0x5b6a58c
        public override async IAwaiter<LoadedObjects> Load()
        {
            AsyncOperationHandle<Shader> shaderHandle = await LoadAssets<Shader>(_shaderLink);
            _shaderSubstitute = shaderHandle.Result;
            LoadedObjects loadedObjects = await base.Load();
            loadedObjects.AddHandle(shaderHandle);
            return loadedObjects;
        }

        // PORTED_RVA: 0x5b6a65c
        protected override GameObject CreateDecoration(Decoration decoration)
        {
            GameObject go = new GameObject();
            go.layer = _acceptableLayers.Contains(decoration.Layer) ? decoration.Layer : _defaultLayer;
            MeshRenderer meshRenderer = go.AddComponent<MeshRenderer>();
            meshRenderer.materials = decoration.Materials;
            ApplyShadowSettings(meshRenderer, decoration);
            meshRenderer.allowOcclusionWhenDynamic = true;
            meshRenderer.motionVectorGenerationMode = MotionVectorGenerationMode.ForceNoMotion;

            Material[] materials = meshRenderer.materials;
            for (int i = 0; i < materials.Length; i++)
            {
                Material material = materials[i];
                if (material != null && CheckFilter(material))
                {
                    int renderQueue = material.renderQueue;
                    material.shader = _shaderSubstitute;
                    material.renderQueue = renderQueue;
                }
            }

            MeshFilter meshFilter = go.AddComponent<MeshFilter>();
            meshFilter.mesh = decoration.Mesh;
            go.transform.position = decoration.Position;
            go.transform.rotation = decoration.Rotation;
            go.transform.SetGlobalScale(decoration.Scale);
            return go;
        }

        // PORTED_RVA: 0x5b6a920
        private bool CheckFilter(Material material)
        {
            if (_materialShaderNameFilter.Count == 0)
            {
                return true;
            }

            bool contains = _materialShaderNameFilter.Contains(material.shader.name);
            return _include ? contains : !contains;
        }
    }
}
