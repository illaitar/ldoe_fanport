// PORTED_CLASS: Client.UI.Demo.UISpriteAtlasWindow
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace Client.UI.Demo
{
    public class UISpriteAtlasWindow : MonoBehaviour
    {
        [SerializeField]
        private Image[] _images;

        [SerializeField]
        private GameObject _body;

        // PORTED_RVA: 0x48eb598
        public void InitWithAtlas(List<(string, string)> keys, Dictionary<string, SpriteAtlas> atlases)
        {
            for (int i = 0; i < _images.Length; i++)
            {
                Image image = _images[i];
                int index = UnityEngine.Random.Range(0, keys.Count);
                (string spriteName, string atlasKey) = keys[index];
                image.sprite = atlases[atlasKey].GetSprite(spriteName);
            }
        }

        // PORTED_RVA: 0x48ea6a4
        public void InitWithAtlasSprites(List<(string, Sprite)> values)
        {
            for (int i = 0; i < _images.Length; i++)
            {
                Image image = _images[i];
                int index = UnityEngine.Random.Range(0, values.Count);
                image.sprite = values[index].Item2;
            }
        }

        // PORTED_RVA: 0x48ea77c
        public void Show()
        {
            _body.SetActive(true);
        }

        // PORTED_RVA: 0x48ea7ac
        public void Hide()
        {
            _body.SetActive(false);
        }

        // PORTED_RVA: 0x48ea994
        public void Clear()
        {
            for (int i = 0; i < _images.Length; i++)
            {
                _images[i].sprite = null;
            }
        }

        // PORTED_RVA: 0x48eb6c0
        public UISpriteAtlasWindow()
        {
        }
    }
}
