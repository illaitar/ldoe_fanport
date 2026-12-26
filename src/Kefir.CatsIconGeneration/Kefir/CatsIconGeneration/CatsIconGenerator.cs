// PORTED_CLASS: Kefir.CatsIconGeneration.CatsIconGenerator
using System.Collections.Generic;
using System.IO;
using Assets.Core.Game.Battle.Cats;
using Kefir.DynamicIcons;
using UnityEngine;

namespace Kefir.CatsIconGeneration
{
    public class CatsIconGenerator : MonoBehaviour
    {
        [SerializeField]
        private DynamicIconSettings _settings;

        [SerializeField]
        private CatsPhotoBooth _photoBooth;

        [SerializeField]
        private string _path;

        [SerializeField]
        private string _prefix = "cat";

        [Range(1, 20)]
        [SerializeField]
        private int _bodyCount = 10;

        [Range(1, 20)]
        [SerializeField]
        private int _colorCount = 10;

        [Range(1, 20)]
        [SerializeField]
        private int _neckCount = 2;

        [Range(1, 20)]
        [SerializeField]
        private int _genderCount = 2;

        private DynamicIconService _service;

        // PORTED_RVA: 0x88a808c
        public string Folder => _path;

        // PORTED_RVA: 0x88a8280
        public CatsIconGenerator()
        {
        }

        // PORTED_RVA: 0x88a8094
        private void Awake()
        {
            _service = new DynamicIconService(_settings, _photoBooth, null);
        }

        // PORTED_RVA: 0x88a810c
        // PORTED_RVA: 0x88a853c
        // PORTED_RVA: 0x88a8dac
        public async void Process()
        {
            Directory.CreateDirectory(_path);
            foreach (CatViewGenerationData cat in GetAllCatsData())
            {
                Texture2D texture = await _service.GetIconTexture(cat, "default", destroyCancellationToken, false);
                byte[] bytes = texture.EncodeToPNG();
                File.WriteAllBytes(Path.Combine(_path, string.Format("{0}_{1}_{2}_{3}_{4}.png", _prefix, cat.Body, cat.Color, cat.Neck, cat.Gender)), bytes);
                UnityEngine.Object.Destroy(texture);
            }
        }

        // PORTED_RVA: 0x88a81b4
        // PORTED_RVA: 0x88a8234
        // PORTED_RVA: 0x88a82e4
        // PORTED_RVA: 0x88a82e8
        // PORTED_RVA: 0x88a83f0
        // PORTED_RVA: 0x88a8400
        // PORTED_RVA: 0x88a8438
        // PORTED_RVA: 0x88a8494
        // PORTED_RVA: 0x88a8538
        private IEnumerable<CatViewGenerationData> GetAllCatsData()
        {
            for (int i = 0; i < _bodyCount; i++)
            {
                for (int j = 0; j < _colorCount; j++)
                {
                    for (int k = 0; k < _neckCount; k++)
                    {
                        for (int n = 0; n < _genderCount; n++)
                        {
                            yield return new CatViewGenerationData(i, j, k, n);
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x88a8268
        private void OnDestroy()
        {
            _service.Dispose();
        }
    }
}
