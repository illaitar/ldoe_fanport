// PORTED_CLASS: Assets.Core.Any.HpHud.UiHpHudManager
using System.Collections.Generic;
using Assets.Core.Manager;
using UnityEngine;

namespace Assets.Core.Any.HpHud
{
    public class UiHpHudManager
    {
        private readonly GameManager _gameManager;
        private readonly HashSet<UiHpHudController> _huds;
        private readonly float _defaultHudDelay = 0.19f;
        private readonly int _columnsAmount = 2;

        // PORTED_RVA: 0x5346b60
        public UiHpHudManager(GameManager gameManager)
        {
            _gameManager = gameManager;
            _huds = new HashSet<UiHpHudController>();
        }

        // PORTED_RVA: 0x5346c0c
        public void ShowHud(string message, HpHudType hudType, Transform followTransform, Canvas canvas, Camera camera, HpHudSettings settings = null, string sprite = null, bool inInventory = false)
        {
            if (settings == null)
            {
                settings = HpHudSettings.StandardSettings;
            }

            float delay = GetDelay(settings);
            Vector2 hudPlacement = SetHudPlacement(hudType, settings, _huds);
            UiHpHudController hudController = GetHudControllerItem(hudType, sprite, inInventory);
            _huds.Add(hudController);
            hudController.OnFinish += OnItemFinish;
            hudController.Init(_gameManager, followTransform, canvas, camera);
            hudController.Show(message, settings.Size, delay, settings.Speed, hudType, hudPlacement, settings.LeftBorder, settings.RightBorder, settings.DownBorder, settings.UpBorder);
        }

        // PORTED_RVA: 0x5346e44
        private Vector2 SetHudPlacement(HpHudType hudParams, HpHudSettings settings, HashSet<UiHpHudController> huds)
        {
            if (hudParams == HpHudType.Notify)
            {
                return new Vector2(0f, 150f);
            }

            if (hudParams == HpHudType.Quest)
            {
                return new Vector2(GetXPosPlacement(settings, huds), Random.Range(settings.DownBorder, settings.UpBorder * 1.5f));
            }

            return new Vector2(Random.Range(settings.LeftBorder, settings.RightBorder), Random.Range(settings.DownBorder, settings.UpBorder));
        }

        // PORTED_RVA: 0x5347008
        private float GetXPosPlacement(HpHudSettings settings, HashSet<UiHpHudController> huds)
        {
            float columnWidth = Mathf.Abs(settings.LeftBorder - settings.RightBorder) / _columnsAmount;
            int columnIndex = huds.Count % _columnsAmount;
            float randomOffset = Random.Range(-columnWidth * 0.25f, columnWidth * 0.25f);
            return randomOffset + (settings.LeftBorder + settings.RightBorder + columnIndex * columnWidth * 1.8f - columnWidth * 1.8f * 0.5f);
        }

        // PORTED_RVA: 0x5346dc0
        private float GetDelay(HpHudSettings settings)
        {
            if (!settings.IsCountDelay)
            {
                return 0f;
            }

            return settings.Delay + _defaultHudDelay * Mathf.Clamp(_huds.Count, 0, 10);
        }

        // PORTED_RVA: 0x5346ed4
        private UiHpHudController GetHudControllerItem(HpHudType hudType, string sprite, bool inInventory)
        {
            if (hudType == HpHudType.Quest)
            {
                string key = inInventory ? "quest_in_inventory_hud" : "quest_hud";
                QuestHudController questHud = _gameManager.CacheManager.Take<QuestHudController>(CacheType.Object, key);
                questHud.SetImage(_gameManager.LoadManager.GetSprite(sprite));
                return questHud;
            }

            return _gameManager.CacheManager.Take<UiHpHudController>(CacheType.Object, "hp_hud");
        }

        // PORTED_RVA: 0x53470e4
        private void OnItemFinish(UiHpHudController item)
        {
            _huds.Remove(item);
            item.OnFinish -= OnItemFinish;
            item.Dispose();
        }

        // PORTED_RVA: 0x53471a8
        public void Dispose()
        {
            foreach (UiHpHudController hud in _huds)
            {
                hud.OnFinish -= OnItemFinish;
                hud.Dispose();
            }

            _huds.Clear();
        }
    }
}
