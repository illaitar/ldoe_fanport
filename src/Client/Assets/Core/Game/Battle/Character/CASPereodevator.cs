// PORTED_CLASS: Assets.Core.Game.Battle.Character.CASPereodevator
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Character
{
    public class CASPereodevator : MonoBehaviour
    {
        private static readonly int _maskColorR;
        private static readonly int _maskColorG;
        [Header("Data")]
        public List<CharacterGenerationBodypartResourcesAsset> Data;
        [Header("Target")]
        [SerializeField]
        private GameObject _gameObject;
        [SerializeField]
        private MeshRenderer _meshRenderer;
        [SerializeField]
        private TextureMaskColorData[] _maskColorDataArray;
        public Material Material;
        [Header("MaskColors")]
        public Color ColorR;
        public Color ColorG;
        public Texture2D TextureB;
        [Header("Preview for results")]
        [SerializeField]
        private RawImage _uvPreviewOverlay;
        [SerializeField]
        private Color _uvBgColor;
        [SerializeField]
        private Color _uvLineColor;
        [Header("Debug")]
        [SerializeField]
        private TextMeshProUGUI _debugLabel;
        [SerializeField]
        private TextMeshProUGUI _sizeLabel;
        [SerializeField]
        private TextMeshProUGUI _textureSupportLabel;
        [SerializeField]
        private bool _isCreateNew;
        [SerializeField]
        private bool _needDestroyResult;
        [SerializeField]
        private Toggle _updatePreviewOnBake;
        [SerializeField]
        private Toggle _useAdditiveMeshOnBake;
        public Texture2D[] PreviewTextureDataArray;
        [Header("Texture Format Switcher")]
        [SerializeField]
        private Dropdown _txDropdown;
        [SerializeField]
        private TextMeshProUGUI _textureFormatSupportLabel;
        [SerializeField]
        private Button _txLeftTextureFormatButton;
        [SerializeField]
        private Button _txRightTextureFormatButton;
        [Header("Render Format Switcher")]
        [SerializeField]
        private Dropdown _rxDropdown;
        [SerializeField]
        private Button _rxLeftTextureFormatButton;
        [SerializeField]
        private Button _rxRightTextureFormatButton;
        private int _selectedTxIndex;
        private List<string> _textureFormats;
        private int _selectedRxIndex;
        private List<string> _renderFormats;
        private GameObject _lastObject;

        // PORTED_RVA: 0x4bc2d20
        static CASPereodevator()
        {
            _maskColorR = Shader.PropertyToID("_MaskColorR");
            _maskColorG = Shader.PropertyToID("_MaskColorG");
        }

        // PORTED_RVA: 0x4bc1280
        private void Start()
        {
            PreviewTextureDataArray = new Texture2D[5];
            _textureSupportLabel.text = string.Format("Device 'Graphics.CopyTexture' Support: {0}", SystemInfo.copyTextureSupport);
            InitTextureSwitcher();
        }

        // PORTED_RVA: 0x4bc16d0
        public void CombineSkinned(DemoSkinnedContainer skinnedContainer)
        {
            List<ValueTuple<CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool>> objects =
                new List<ValueTuple<CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool>>();
            foreach (CharacterGenerationBodypartResourcesAsset asset in Data)
            {
                Texture2D main;
                if (asset.Texture == null)
                {
                    if (asset.TextureMask != null)
                    {
                        main = KMBakerUtility.GetEmptyTexture2DWithColor(_maskColorDataArray[0].TargetColor, asset.TextureMask.width, asset.TextureMask.height);
                    }
                    else
                    {
                        main = KMBakerUtility.GetEmptyTexture2DWithColor(_maskColorDataArray[0].TargetColor);
                    }
                }
                else
                {
                    main = asset.Texture;
                }
                TextureCombineData textureData = new TextureCombineData
                {
                    Main = main,
                    Mask = asset.TextureMask,
                    Detail = asset.TextureDetail,
                    EmissionTexture = asset.TextureEmission,
                    Colors = _maskColorDataArray
                };
                bool useAdditive = asset.MeshAdditive != null && _useAdditiveMeshOnBake.isOn;
                objects.Add(new ValueTuple<CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool>(
                    asset,
                    BodyPartMeshModifyData.StandardMeshData,
                    textureData,
                    useAdditive));
            }
            CombineSkinnedMeshes(objects, skinnedContainer);
        }

        // PORTED_RVA: 0x4bc1c34
        private void CombineSkinnedMeshes(List<ValueTuple<CharacterGenerationBodypartResourcesAsset, BodyPartMeshModifyData, TextureCombineData, bool>> objects, DemoSkinnedContainer skinnedContainer)
        {
            if (_needDestroyResult && _lastObject != null)
            {
                UnityEngine.Object.Destroy(_lastObject);
                _lastObject = null;
            }
            KMBaker.UseDebug = _updatePreviewOnBake.isOn;
            long memoryBefore = GC.GetTotalMemory(false);
            (Mesh combinedMesh, GameObject resultObject, List<TextureCombineData> textures) = KMBaker.CombineSkinnedMeshes(objects, skinnedContainer.Go, null, skinnedContainer.SkinnedMeshRenderer);
            (Texture2D mainAtlas, Texture2D emissionAtlas, Texture2D maskAtlas, Texture2D detailAtlas) = KMBaker.CombineTextures(objects, textures, combinedMesh, 1024);
            _lastObject = resultObject;
            _lastObject.transform.position = Vector3.zero;
            Material = skinnedContainer.SkinnedMeshRenderer.material;
            Material.SetColor(_maskColorR, ColorR);
            Material.SetColor(_maskColorG, ColorG);
            LocalKeyword keyword = new LocalKeyword(Material.shader, "CHARACTERCOLORMASK");
            Material.SetKeyword(keyword, false);
            KMBaker.ApplyTexturesToTargetMaterial(Material, mainAtlas, emissionAtlas, maskAtlas, TextureB, true, KMBaker.GetFirstDetailTextureScale(objects));
            if (_updatePreviewOnBake.isOn)
            {
                PreviewTextureDataArray[0] = mainAtlas;
                PreviewTextureDataArray[1] = KMBakerDebugUtility.PreviewUVLayout(combinedMesh, mainAtlas.width, mainAtlas.height, _uvBgColor, _uvLineColor);
                PreviewTextureDataArray[2] = maskAtlas;
                PreviewTextureDataArray[3] = emissionAtlas;
                PreviewTextureDataArray[4] = detailAtlas;
                _uvPreviewOverlay.texture = PreviewTextureDataArray[1];
                _debugLabel.text = KMBakerDebugUtility.GetDebugResult();
                _sizeLabel.text = string.Format("Size:{0}x{1}", mainAtlas.width, mainAtlas.height);
            }
            long memoryAfter = GC.GetTotalMemory(false);
            float memoryAfterMb = memoryAfter / 1024f / 1024f;
            float memoryBeforeMb = memoryBefore / 1024f / 1024f;
            _debugLabel.text += string.Format("\nMemory Usage: {0:F2} MB \n", memoryAfterMb);
            _debugLabel.text += string.Format("Delta: {0:F2} MB \n", memoryAfterMb - memoryBeforeMb);
        }

        // PORTED_RVA: 0x4bc1400
        private void InitTextureSwitcher()
        {
            string[] names = Enum.GetNames(typeof(TextureFormat));
            _txDropdown.ClearOptions();
            _textureFormats = new List<string>(names);
            _selectedTxIndex = _textureFormats.IndexOf(TextureFormat.RGB24.ToString());
            _txDropdown.AddOptions(_textureFormats);
            _txDropdown.value = _selectedTxIndex;
            _txDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
            OnDropdownValueChanged(_selectedTxIndex);
            _txLeftTextureFormatButton.onClick.AddListener(MoveLeftTextureFormat);
            _txRightTextureFormatButton.onClick.AddListener(MoveRightTextureFormat);
        }

        // PORTED_RVA: 0x4bc2848
        private void MoveLeftTextureFormat()
        {
            _selectedTxIndex--;
            if (_selectedTxIndex < 0)
            {
                _selectedTxIndex = _textureFormats.Count - 1;
            }
            _txDropdown.value = _selectedTxIndex;
            OnDropdownValueChanged(_selectedTxIndex);
        }

        // PORTED_RVA: 0x4bc28c0
        private void MoveRightTextureFormat()
        {
            _selectedTxIndex++;
            if (_selectedTxIndex >= _textureFormats.Count)
            {
                _selectedTxIndex = 0;
            }
            _txDropdown.value = _selectedTxIndex;
            OnDropdownValueChanged(_selectedTxIndex);
        }

        // PORTED_RVA: 0x4bc262c
        private void OnDropdownValueChanged(int value)
        {
            TextureFormat format = (TextureFormat)Enum.Parse(typeof(TextureFormat), _textureFormats[value]);
            KMBaker.SelectedTextureFormat = format;
            bool supported = KMBakerUtility.IsFormatSupported(format);
            _textureFormatSupportLabel.text = string.Format("Support: {0}", supported);
            _textureFormatSupportLabel.color = supported ? new Color(194f, 194f, 194f, 1f) : Color.red;
        }

        // PORTED_RVA: 0x4bc29c8
        public void BakeMaskToMainTexture(Color bakeSkinColor, Color bakeHairColor, Texture2D bakeUnderwearTexture)
        {
            Material material = new Material(Shader.Find("Hidden/BakeMaskToMainTex"));
            Texture2D mainTex = PreviewTextureDataArray[0];
            material.SetTexture("_MainTex", mainTex);
            material.SetTexture("_CharacterMask", PreviewTextureDataArray[2]);
            material.SetColor("_MaskColorR", bakeSkinColor);
            material.SetColor("_MaskColorG", bakeHairColor);
            material.SetTexture("_MaskTextureB", bakeUnderwearTexture);
            RenderTexture renderTexture = new RenderTexture(mainTex.width, mainTex.height, 0);
            renderTexture.name = "CASPereodevator.BakeMaskToMainTexture";
            Graphics.Blit(null, renderTexture, material);
            RenderTexture.active = renderTexture;
            mainTex.ReadPixels(new Rect(0f, 0f, mainTex.width, mainTex.height), 0, 0);
            mainTex.Apply();
            RenderTexture.active = null;
            renderTexture.Release();
            UnityEngine.Object.Destroy(renderTexture);
        }

        // PORTED_RVA: 0x4bc2d18
        public CASPereodevator()
        {
        }
    }
}
