// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.WeaponTooltipController
using Assets.Core.Manager;
using Assets.Core.Models.WeaponSlots;
using Extensions;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.Tooltip
{
    public class WeaponTooltipController : ControllerBase
    {
        private const float RectOffset = 10f;
        private const float MinOffsetX = 60f;
        public WeaponTooltipContainer Container;
        private Vector3 _downLeft;
        private Vector3 _upRight;
        private Color _defaultCaptionColor;
        private Color _defaultTextColor;
        private Vector3 _center;
        private WeaponTooltipParams _params;
        private GameManager _manager;

        // PORTED_RVA: 0x4c93e34
        public void Init(GameManager manager)
        {
            _manager = manager;
            _defaultCaptionColor = Container.CaptionLabel.color;
            _defaultTextColor = Container.TextLabel.color;
            Hide();
        }

        // PORTED_RVA: 0x4c93ee8
        private void RefreshScreenBounds()
        {
            _downLeft = Container.Canvas.PositionFromMouseToRectTransform(Vector2.zero);
            _upRight = Container.Canvas.PositionFromMouseToRectTransform(new Vector2(Screen.width, Screen.height));
            _center = Container.Canvas.PositionFromMouseToRectTransform(new Vector2(Screen.width / 2f, Screen.height / 2f));
        }

        // PORTED_RVA: 0x4c93fd0
        public void Show(WeaponTooltipParams param)
        {
            _params = param;
            Draw();
        }

        // PORTED_RVA: 0x4c93fec
        private void Draw()
        {
            SetText(_params.Caption, _params.Text, _params.UnderText);
            DrawMods();
            DrawPerk();
            InitSizes();
            RefreshScreenBounds();
            Container.CaptionLabel.color = _params.CaptionColor ?? _defaultCaptionColor;
            Container.TextLabel.color = _params.TextColor ?? _defaultTextColor;

            var rectTransform = Container.RectTransform;
            var rect = rectTransform.rect;
            rectTransform.position = _params.Position;
            var pos = rectTransform.localPosition + _params.Offset;
            var halfWidth = rect.width * 0.5f + RectOffset;
            var heightWithOffset = rect.height + RectOffset;
            if (pos.y + heightWithOffset > _upRight.y)
            {
                pos = MoveToSide(pos, MinOffsetX);
            }

            pos.x = Mathf.Clamp(pos.x, _downLeft.x + halfWidth, _upRight.x - halfWidth);
            pos.y = Mathf.Clamp(pos.y, _downLeft.y + RectOffset, _upRight.y - heightWithOffset);
            rectTransform.localPosition = pos;

            var iconsPos = new Vector3(
                Container.IconsTransform.localPosition.x,
                Container.RootContainer.localPosition.y + Container.ModDescriptions.localPosition.y,
                0f);
            Container.IconsTransform.localPosition = iconsPos;
            Container.BackgroundTransform.localPosition = iconsPos;
        }

        // PORTED_RVA: 0x4c94918
        private void InitSizes()
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(Container.RootContainer);
            Container.RectTransform.SetWidth(Container.RootContainer.rect.width);
            Container.RectTransform.SetHeight(Container.RootContainer.rect.height);
        }

        // PORTED_RVA: 0x4c94a08
        private Vector3 MoveToSide(Vector3 pos, float offsetMagnitude)
        {
            if (pos.x < _center.x)
            {
                pos.x += Container.RectTransform.rect.width * 0.5f + offsetMagnitude;
            }
            else
            {
                pos.x -= Container.RectTransform.rect.width * 0.5f + offsetMagnitude;
            }

            return pos;
        }

        // PORTED_RVA: 0x4c943f4
        private void DrawMods()
        {
            var i = 0;
            foreach (var pair in _params.Weapon.Slots)
            {
                DrawMod(i, pair.Value);
                i++;
            }

            for (; i < Container.Descriptions.Count; i++)
            {
                SetModActive(Container.Descriptions[i], false);
            }
        }

        // PORTED_RVA: 0x4c94b08
        private void DrawMod(int moduleIndex, WeaponSlot mod)
        {
            var views = GameManager.Instance.References.WeaponModuleView;
            bool active;
            if (views.ContainsKey(mod.CurrentModule.Id))
            {
                var view = views[mod.CurrentModule.Id];
                Container.Descriptions[moduleIndex].DescriptionText.text = LocalizationManager.GetTermTranslation(view.Caption);
                Container.Descriptions[moduleIndex].IconContainer.Icon.sprite = _manager.LoadManager.GetSprite(view.Icon);
                var rarityColor = _manager.References.WeaponModulesTooltipRarityViewDescription.ViewDescriptions[view.Rarity].FontColor;
                Container.Descriptions[moduleIndex].DescriptionText.color = rarityColor;
                active = !view.AvoidToDraw;
            }
            else
            {
                Container.Descriptions[moduleIndex].DescriptionText.text = "missing_view_description";
                active = false;
            }

            SetModActive(Container.Descriptions[moduleIndex], active);
        }

        // PORTED_RVA: 0x4c9473c
        private void DrawPerk()
        {
            var perkId = _params.Weapon.GetPerkId(_manager.Player, _manager.EntityContext.Arguments);
            var hasPerk = !string.IsNullOrEmpty(perkId);
            var perkDesc = Container.PerkDescription;
            if (hasPerk)
            {
                var view = _manager.References.PlayerPerkViews.Perks[perkId];
                perkDesc.DescriptionText.text = LocalizationManager.GetTermTranslation(view.Caption);
                perkDesc.IconContainer.Icon.sprite = _manager.LoadManager.GetSprite(view.Icon);
            }

            SetModActive(perkDesc, hasPerk);
            Container.PerkSeporator.SetActive(hasPerk);
        }

        // PORTED_RVA: 0x4c94e34
        private static void SetModActive(WeaponModDescriptionContainer descriptionContainer, bool active)
        {
            descriptionContainer.Root.SetSafeActive(active);
            descriptionContainer.IconContainer.Root.SetSafeActive(active);
            descriptionContainer.IconContainer.BackgroundRoot.SetSafeActive(active);
        }

        // PORTED_RVA: 0x4c942d8
        private void SetText(string caption, string text, string underText)
        {
            Container.CanvasGroup.alpha = 1f;
            Container.BackgroundsRoot.SetSafeActive(true);
            Container.IconsRoot.SetSafeActive(true);
            Container.CaptionLabel.text = caption;
            Container.TextLabel.text = text;
            Container.UnderTextLabel.text = underText;
            LayoutRebuilder.ForceRebuildLayoutImmediate(Container.RootContainer);
        }

        // PORTED_RVA: 0x4c93e8c
        public void Hide()
        {
            Container.CanvasGroup.alpha = 0f;
            Container.BackgroundsRoot.SetSafeActive(false);
            Container.IconsRoot.SetSafeActive(false);
        }

        // PORTED_RVA: 0x4c94e94
        public override void Dispose()
        {
            Container.TextLabel.Release();
            Container.CaptionLabel.Release();
            Container.UnderTextLabel.Release();
            for (var i = 0; i < Container.Descriptions.Count; i++)
            {
                Container.Descriptions[i].DescriptionText.Release();
            }

            Container.PerkDescription.DescriptionText.Release();
        }

        // PORTED_RVA: 0x4c94f8c
        public WeaponTooltipController()
        {
        }
    }
}
