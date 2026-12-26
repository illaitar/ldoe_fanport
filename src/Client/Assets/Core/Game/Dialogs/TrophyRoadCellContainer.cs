// PORTED_CLASS: Assets.Core.Game.Dialogs.TrophyRoadCellContainer
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    public sealed class TrophyRoadCellContainer : VisualElement
    {
        [Serializable]
        public sealed class UxmlSerializedData : VisualElement.UxmlSerializedData
        {
            // PORTED_RVA: 0x4d70c80
            public override object CreateInstance()
            {
                return new TrophyRoadCellContainer();
            }

            // PORTED_RVA: 0x4d70cd0
            public UxmlSerializedData()
            {
            }
        }

        private const int BackgroundLayer = 0;
        private const int BlueprintLayer = 1;
        private const int BlueprintStackLayer = 2;
        private const int GlowLayer = 3;
        private const int IconLayer = 4;
        private const int AmountLayer = 5;
        private const int RankLayer = 6;
        private const int CatRankLayer = 7;
        private const int ArmorIconLayer = 8;
        private const int ModificationsLayer = 9;
        private const int LockLayer = 10;
        private const int ClaimedMarkLayer = 11;
        private const int LayerCount = 12;
        private const float GlowScaleFrom = 0.8f;
        private const float GlowScaleDuration = 4f;
        private const float GlowTurnDuration = 16f;

        private readonly VisualElement[] _layers;
        private readonly List<VisualElement> _rankPips;
        private TrophyRoadCellPartTemplates _parts;
        private IVisualElementScheduledItem _glowTick;

        public LongPressManipulator LongPress { get; }
        public VisualElement Icon { get; private set; }
        public Label Amount { get; private set; }
        public VisualElement RankBadge { get; private set; }
        public Label CatRank { get; private set; }

        // PORTED_RVA: 0x4d70410
        public VisualElement Glow => _layers[GlowLayer];

        // PORTED_RVA: 0x4d7007c
        public VisualElement Rank => _layers[RankLayer];

        // PORTED_RVA: 0x4d6fd18
        public VisualElement ArmorIcon => _layers[ArmorIconLayer];

        // PORTED_RVA: 0x4d70360
        public VisualElement Modifications => _layers[ModificationsLayer];

        // PORTED_RVA: 0x4d7043c
        public IReadOnlyList<VisualElement> RankPips => _rankPips;

        // PORTED_RVA: 0x4d70444
        public void Build(TrophyRoadCellPartTemplates parts)
        {
            _parts = parts;
            Icon = this.Q<VisualElement>("reward-icon");
            Amount = this.Q<Label>("amount");
            _layers[BackgroundLayer] = this.Q<VisualElement>("background");
            _layers[IconLayer] = Icon;
            _layers[AmountLayer] = Amount;
            this.AddManipulator(LongPress);
        }

        // PORTED_RVA: 0x4d7065c
        public VisualElement EnsureGlow()
        {
            if (Glow != null)
            {
                return _layers[GlowLayer];
            }

            VisualElement element = _parts.Clone(_parts.Glow);
            element.usageHints |= UsageHints.DynamicTransform;
            InsertLayer(element, GlowLayer);
            return element;
        }

        // PORTED_RVA: 0x4d6ee5c
        public void SetGlowAnimated(bool isAnimated)
        {
            if (isAnimated)
            {
                if (_glowTick == null)
                {
                    VisualElement glow = EnsureGlow();
                    _glowTick = glow.schedule.Execute(UpdateGlow).Every(0L);
                }

                _glowTick.Resume();
            }
            else if (_glowTick != null)
            {
                _glowTick.Pause();
            }
        }

        // PORTED_RVA: 0x4d70060
        public void EnsureBlueprint()
        {
            EnsurePart(BlueprintLayer, _parts.Blueprint);
        }

        // PORTED_RVA: 0x4d70044
        public void EnsureBlueprintStack()
        {
            EnsurePart(BlueprintStackLayer, _parts.BlueprintStack);
        }

        // PORTED_RVA: 0x4d7000c
        public void EnsureLock()
        {
            EnsurePart(LockLayer, _parts.Lock);
        }

        // PORTED_RVA: 0x4d70028
        public void EnsureClaimedMark()
        {
            EnsurePart(ClaimedMarkLayer, _parts.ClaimedMark);
        }

        // PORTED_RVA: 0x4d6fca0
        public VisualElement EnsureArmorIcon()
        {
            return EnsurePart(ArmorIconLayer, _parts.ArmorIcon);
        }

        // PORTED_RVA: 0x4d7038c
        public VisualElement EnsureModifications()
        {
            return EnsurePart(ModificationsLayer, _parts.Modifications);
        }

        // PORTED_RVA: 0x4d700a8
        public VisualElement EnsureRank()
        {
            if (Rank != null)
            {
                return _layers[RankLayer];
            }

            VisualElement element = _parts.Clone(_parts.Rank);
            for (int i = 1; i <= 3; i++)
            {
                _rankPips.Add(element.Q<VisualElement>("rank-pip-" + i));
            }

            RankBadge = element.Q<VisualElement>("rank-badge");
            InsertLayer(element, RankLayer);
            return element;
        }

        // PORTED_RVA: 0x4d702a4
        public Label EnsureCatRank()
        {
            if (CatRank == null)
            {
                CatRank = (Label)_parts.Clone(_parts.CatRank);
                InsertLayer(CatRank, CatRankLayer);
            }

            return CatRank;
        }

        // PORTED_RVA: 0x4d70890
        private void UpdateGlow()
        {
            float unscaledTime = Time.unscaledTime;
            float turn = Mathf.Repeat(unscaledTime / GlowTurnDuration, 1f);
            float degrees = -360f * turn;
            VisualElement glow = Glow;
            if (glow != null)
            {
                float pingPong = Mathf.PingPong(unscaledTime / GlowScaleDuration, 1f);
                float scale = Mathf.Lerp(GlowScaleFrom, 1f, pingPong);
                glow.style.scale = new StyleScale(new Scale(new Vector2(scale, scale)));
                Glow.style.rotate = new StyleRotate(new Rotate(new Angle(degrees, AngleUnit.Degree)));
            }
        }

        // PORTED_RVA: 0x4d70824
        private VisualElement EnsurePart(int layer, VisualTreeAsset template)
        {
            VisualElement element = _layers[layer];
            if (element == null)
            {
                element = _parts.Clone(template);
                InsertLayer(element, layer);
            }

            return element;
        }

        // PORTED_RVA: 0x4d70744
        private void InsertLayer(VisualElement part, int layer)
        {
            _layers[layer] = part;
            for (int i = layer + 1; i < LayerCount; i++)
            {
                VisualElement next = _layers[i];
                if (next != null)
                {
                    int index = IndexOf(next);
                    Insert(index, part);
                    return;
                }
            }

            Add(part);
        }

        // PORTED_RVA: 0x4d70b5c
        public TrophyRoadCellContainer()
        {
            _layers = new VisualElement[LayerCount];
            _rankPips = new List<VisualElement>();
            LongPress = new LongPressManipulator(300L, TrickleDown.NoTrickleDown);
        }
    }
}
