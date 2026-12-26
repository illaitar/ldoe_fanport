// PORTED_CLASS: Assets.Core.Game.UI.GraphicState
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.UI
{
    [Serializable]
    public class GraphicState
    {
        public string Name;
        public Sprite Sprite;
        public Material SpriteMaterial;
        public Color SpriteColor;
        public Material Material;
        public bool UseGradient;
        public Color TextColor = Color.white;
        public VertexGradient VertexGradient;
        public GameObject ExtraGameObject;
        public bool UseRectTransform;
        public Vector3 LocalPosition;
        public Vector2 AnchorMin;
        public Vector2 AnchorMax;
        public Vector2 AnchoredPosition;
        public Vector2 SizeDelta;
        public Vector2 Pivot;

        // PORTED_RVA: 0x47fc1e8
        public GraphicState()
        {
        }
    }
}
