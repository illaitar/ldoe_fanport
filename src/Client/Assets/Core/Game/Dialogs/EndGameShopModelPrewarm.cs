// PORTED_CLASS: Assets.Core.Game.Dialogs.EndGameShopModelPrewarm
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections.Generic;
using Assets.Core.Any.Addressable;
using Assets.Core.Game.Shop.RewardInfo;
using Assets.Core.Game.Shop.Views;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Assets.Core.UI.Common.Preview;
using Client.UI.Common.Preview.RewardPreviewViewDescription;
using UnityEngine;
using UnityEngine.UIElements;

namespace Assets.Core.Game.Dialogs
{
    internal sealed class EndGameShopModelPrewarm
    {
        private enum TargetState
        {
            Unknown = 0,
            LoadingRig = 1,
            Skipped = 2,
            RigLoaded = 3,
            Preloading = 4,
            Ready = 5,
        }

        private sealed class Target
        {
            public string RigKey;
            public string SettingsId;
            public SingleRewardInfo RewardInfo;
            public string RewardKey;
            public TargetState State;
            public GameObject RigPrefab;
            public readonly List<(BundleLoader, string)> Preloaded = new List<(BundleLoader, string)>();

            // PORTED_RVA: 0x4d66054
            public Target()
            {
            }
        }

        private const int MaxLoads = 2;
        private const int MaxResolvesPerTick = 2;
        private readonly GameManager _manager;
        private readonly EndGameShopDialogModel _model;
        private readonly NewEndGameShopDialogContainer _view;
        private readonly EndGameShopSlotPayments _payments;
        private readonly Func<string, float> _idleDistance;
        private readonly List<(EndGameShopBlockDescription, string)> _blocks = new List<(EndGameShopBlockDescription, string)>();
        private readonly List<Target[]> _targets = new List<Target[]>();
        private readonly List<int> _order = new List<int>();
        private readonly List<float> _distances = new List<float>();
        private readonly Dictionary<string, float> _keyDistances = new Dictionary<string, float>();
        private int _generation;
        private int _loads;
        private bool _isRunning;

        // PORTED_RVA: 0x4d64008
        public EndGameShopModelPrewarm(GameManager manager, EndGameShopDialogModel model, NewEndGameShopDialogContainer view, EndGameShopSlotPayments payments)
        {
            _manager = manager;
            _model = model;
            _view = view;
            _payments = payments;
            _idleDistance = GetIdleDistance;
        }

        // PORTED_RVA: 0x4d6427c
        public void Start(IEnumerable<(EndGameShopBlockDescription, string)> blocks)
        {
            Stop();
            foreach ((EndGameShopBlockDescription block, string template) entry in blocks)
            {
                _blocks.Add(entry);
                _targets.Add(new Target[entry.block.Slots.Count]);
                _order.Add(_order.Count);
                _distances.Add(0f);
            }
            _isRunning = true;
            _view.RigPool.IdleDistance = _idleDistance;
        }

        // PORTED_RVA: 0x4d647bc
        public void Stop()
        {
            _isRunning = false;
            _generation++;
            _loads = 0;
            foreach (Target[] targets in _targets)
            {
                for (int i = 0; i < targets.Length; i++)
                {
                    Target target = targets[i];
                    if (target != null && target.State != TargetState.Preloading)
                    {
                        ReleasePreload(target);
                    }
                }
            }
            if (_view.RigPool.IdleDistance == _idleDistance)
            {
                _view.RigPool.IdleDistance = null;
            }
            _blocks.Clear();
            _targets.Clear();
            _order.Clear();
            _distances.Clear();
            _keyDistances.Clear();
        }

        // PORTED_RVA: 0x4d64bec
        public void Tick(Func<int, (float, float)> blockRange, float focusStart, float focusEnd, bool canBuild)
        {
            if (!_isRunning || _blocks.Count == 0)
            {
                return;
            }
            UpdateDistances(blockRange, focusStart, focusEnd);
            float farthestIdleDistance = _view.RigPool.GetFarthestIdleDistance();
            int resolves = 0;
            foreach (int blockIndex in _order)
            {
                if (_distances[blockIndex] >= farthestIdleDistance)
                {
                    break;
                }
                (_, string template) = _blocks[blockIndex];
                if (!_view.BlockCardPreviews.ContainsKey(template))
                {
                    ReadCards(template);
                    break;
                }
                Target[] targets = _targets[blockIndex];
                for (int i = 0; i < targets.Length; i++)
                {
                    if (targets[i] == null)
                    {
                        if (resolves >= MaxResolvesPerTick)
                        {
                            return;
                        }
                        targets[i] = CreateTarget(blockIndex, i);
                        resolves++;
                    }
                    Target target = targets[i];
                    if (target != null && target.State != TargetState.Skipped)
                    {
                        if (!_view.RigPool.HasModel(target.RigKey, target.RewardKey) && Advance(target, canBuild))
                        {
                            return;
                        }
                    }
                }
            }
        }

        // PORTED_RVA: 0x4d64fc8
        private void UpdateDistances(Func<int, (float, float)> blockRange, float focusStart, float focusEnd)
        {
            _keyDistances.Clear();
            for (int i = 0; i < _blocks.Count; i++)
            {
                (float start, float end) = blockRange(i);
                float distance = Mathf.Max(0f, start - focusEnd, focusStart - end);
                _distances[i] = distance;
                Target[] targets = _targets[i];
                for (int j = 0; j < targets.Length; j++)
                {
                    Target target = targets[j];
                    if (target != null && target.RewardKey != null)
                    {
                        if (!_keyDistances.TryGetValue(target.RewardKey, out float existing) || distance < existing)
                        {
                            _keyDistances[target.RewardKey] = distance;
                        }
                    }
                }
            }
            _order.Sort((a, b) =>
            {
                float dA = _distances[a];
                float dB = _distances[b];
                return dA == dB ? a.CompareTo(b) : dA.CompareTo(dB);
            });
        }

        // PORTED_RVA: 0x4d65a80
        private float GetIdleDistance(string rewardKey)
        {
            if (rewardKey == null)
            {
                return float.MaxValue;
            }
            return _keyDistances.TryGetValue(rewardKey, out float distance) ? distance : float.MaxValue;
        }

        // PORTED_RVA: 0x4d6529c
        private void ReadCards(string template)
        {
            List<(string, string)> cards = new List<(string, string)>();
            _view.BlockCardPreviews[template] = cards;
            if (!_view.BlockStocks.TryGetValue(template, out Stack<VisualElement> stock))
            {
                stock = new Stack<VisualElement>();
                _view.BlockStocks[template] = stock;
            }
            VisualElement root = stock.Count > 0 ? stock.Peek() : CloneBlock(template, stock);
            if (root == null)
            {
                return;
            }
            List<EndGameShopSlotContainer> containers = root.Query<EndGameShopSlotContainer>().ToList();
            foreach (EndGameShopSlotContainer slot in containers)
            {
                string settings = string.IsNullOrEmpty(slot.PreviewSettings) ? EndGameShopViewNames.SlotPreviewSettingsId : slot.PreviewSettings;
                cards.Add((slot.PreviewRig, settings));
            }
        }

        // PORTED_RVA: 0x4d65b10
        private VisualElement CloneBlock(string template, Stack<VisualElement> stock)
        {
            VisualTreeAsset asset = _view.FindTemplate(template);
            if (asset == null)
            {
                return null;
            }
            VisualElement wrapper = new VisualElement();
            asset.CloneTree(wrapper);
            if (wrapper.childCount == 0)
            {
                return null;
            }
            VisualElement element = wrapper[0];
            element.RemoveFromHierarchy();
            stock.Push(element);
            return element;
        }

        // PORTED_RVA: 0x4d656c0
        private Target CreateTarget(int blockIndex, int slotIndex)
        {
            (EndGameShopBlockDescription block, string template) = _blocks[blockIndex];
            List<(string, string)> cards = _view.BlockCardPreviews[template];
            if (slotIndex >= cards.Count)
            {
                return null;
            }
            string itemId = null;
            int index = -1;
            foreach (string key in block.Slots.Keys)
            {
                index++;
                if (index == slotIndex)
                {
                    itemId = key;
                    break;
                }
            }
            if (itemId == null)
            {
                return null;
            }
            EndGameShopItem slot = _model.Shop.GetSlot(itemId);
            if (slot == null)
            {
                return null;
            }
            (string rigKey, string settingsId) = cards[slotIndex];
            (_, SingleRewardInfo rewardInfo) = _payments.Get(slot);
            Target target = new Target();
            target.RigKey = rigKey;
            target.SettingsId = settingsId;
            target.RewardInfo = rewardInfo;
            target.RewardKey = UiToolkitRewardPreviewController.GetRewardKey(settingsId, false, rewardInfo.Id);
            target.State = string.IsNullOrEmpty(rigKey) ? TargetState.Skipped : TargetState.Unknown;
            return target;
        }

        // PORTED_RVA: 0x4d659c8
        private bool Advance(Target target, bool canBuild)
        {
            switch (target.State)
            {
                case TargetState.Unknown:
                    if (_loads >= MaxLoads)
                    {
                        return false;
                    }
                    LoadRig(target, _generation);
                    return true;
                case TargetState.RigLoaded:
                    if (_loads >= MaxLoads)
                    {
                        return false;
                    }
                    Preload(target, _generation);
                    return true;
                case TargetState.Ready:
                    if (!canBuild)
                    {
                        return false;
                    }
                    if (_view.RigPool.TryTakeBuildFrame())
                    {
                        Build(target);
                    }
                    return true;
                default:
                    return false;
            }
        }

        // PORTED_RVA: 0x4d660dc
        private async void LoadRig(Target target, int generation)
        {
            target.State = TargetState.LoadingRig;
            _loads++;
            GameObject prefab = await _manager.LoadManager.GetLoader(LoaderType.Other).GetAsync<GameObject>(target.RigKey);
            if (generation != _generation)
            {
                return;
            }
            _loads--;
            PreviewRewardView view = prefab != null ? prefab.GetComponent<PreviewRewardView>() : null;
            if (view != null && PreviewRewardController.Needs3dPreview(_manager, view, target.RewardInfo, target.SettingsId))
            {
                target.RigPrefab = prefab;
                target.State = TargetState.RigLoaded;
            }
            else
            {
                target.State = TargetState.Skipped;
            }
        }

        // PORTED_RVA: 0x4d661a8
        private async void Preload(Target target, int generation)
        {
            target.State = TargetState.Preloading;
            _loads++;
            try
            {
                if (target.RewardInfo.PreviewDescription3D is IPreloadableRewardPreview preloadable)
                {
                    foreach ((LoaderType loaderType, string assetName) in preloadable.GetPreloadAssets(_manager, false))
                    {
                        BundleLoader loader = _manager.LoadManager.GetLoader(loaderType);
                        target.Preloaded.Add((loader, assetName));
                        if (await loader.GetAsync<UnityEngine.Object>(assetName) == null)
                        {
                            target.Preloaded.Remove((loader, assetName));
                        }
                        if (generation != _generation)
                        {
                            return;
                        }
                    }
                }
            }
            finally
            {
                if (generation == _generation)
                {
                    _loads--;
                    target.State = TargetState.Ready;
                }
                else
                {
                    ReleasePreload(target);
                }
            }
        }

        // PORTED_RVA: 0x4d66274
        private void Build(Target target)
        {
            UiToolkitPreviewRigPool pool = _view.RigPool;
            UiToolkitPreviewRig rig = pool.TakeFree(target.RigKey) ?? new UiToolkitPreviewRig(target.RigPrefab);
            rig.Build(_manager, target.RewardInfo, _model.ShopDescription.RewardsImages, target.SettingsId, false, target.RewardKey);
            if (rig.Is3d)
            {
                rig.ModelRenderer.InterruptRender();
            }
            pool.AddBuilt(target.RigKey, rig);
            ReleasePreload(target);
            target.State = TargetState.RigLoaded;
        }

        // PORTED_RVA: 0x4d64a70
        private static void ReleasePreload(Target target)
        {
            foreach ((BundleLoader loader, string assetName) in target.Preloaded)
            {
                loader.ReleaseAsset(assetName);
            }
            target.Preloaded.Clear();
        }
    }
}
