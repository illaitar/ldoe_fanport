// PORTED_CLASS: Assets.Core.Game.Battle.Gui.Tooltip.TooltipController
using Extensions;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Battle.Gui.Tooltip
{
    public class TooltipController : ControllerBase
    {
        private const float RECT_OFFSET = 10f;
        private const float MIN_OFFSET_X = 60f;
        public TooltipContainer Container;
        private Vector3 _downLeft;
        private Vector3 _upRight;
        private Color _defaultCaptionColor;
        private Color _defaultTextColor;
        private Vector3 _center;

        // PORTED_RVA: 0x4c926d4
        public virtual void Init()
        {
            _defaultCaptionColor = Container.CaptionLabel.color;
            _defaultTextColor = Container.TextLabel.color;
            Hide();
        }

        // PORTED_RVA: 0x4c92734
        private void RefreshScreenBounds()
        {
            _downLeft = Container.Canvas.PositionFromMouseToRectTransform(Vector2.zero);
            _upRight = Container.Canvas.PositionFromMouseToRectTransform(new Vector2(Screen.width, Screen.height));
            _center = Container.Canvas.PositionFromMouseToRectTransform(new Vector2(Screen.width / 2f, Screen.height / 2f));
        }

        // PORTED_RVA: 0x4c9281c
        public void Show(TooltipParams param)
        {
            Show(param.Position, param.Offset, param.Caption, param.Text, param.AdditionalText, param.ShowSeparator, param.CaptionColor, param.TextColor);
        }

        // PORTED_RVA: 0x4c92880
        private void Show(Vector3 position, Vector3 offset, string caption, string text, string additionalText = null, bool showSeparator = false, Color? captionColor = null, Color? textColor = null)
        {
            SetText(caption, text, additionalText);
            RefreshScreenBounds();
            Container.CaptionLabel.color = captionColor ?? _defaultCaptionColor;
            Container.TextLabel.color = textColor ?? _defaultTextColor;
            Container.Separator.enabled = showSeparator;
            var rect = Container.RectTransform.rect;
            Container.RectTransform.position = position;
            var pos = Container.RectTransform.localPosition + offset;
            if (pos.y + rect.height + RECT_OFFSET > _upRight.y)
            {
                pos = MoveToSide(pos, MIN_OFFSET_X);
            }

            var halfWidth = rect.width * 0.5f + RECT_OFFSET;
            pos.y = Mathf.Clamp(pos.y, _downLeft.y + RECT_OFFSET, _upRight.y - (rect.height + RECT_OFFSET));
            pos.x = Mathf.Clamp(pos.x, _downLeft.x + halfWidth, _upRight.x - halfWidth);
            Container.RectTransform.localPosition = pos;
        }

        // PORTED_RVA: 0x4c92c18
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

        // PORTED_RVA: 0x4c92b2c
        private void SetText(string caption, string text, string additionalText)
        {
            Container.CanvasGroup.alpha = 1f;
            Container.CaptionLabel.text = caption;
            Container.TextLabel.text = text;
            Container.AdditionalTextLabel.text = additionalText;
            LayoutRebuilder.ForceRebuildLayoutImmediate(Container.RectTransform);
        }

        // PORTED_RVA: 0x4c9270c
        public void Hide()
        {
            Container.CanvasGroup.alpha = 0f;
        }

        // PORTED_RVA: 0x4c92d18
        public override void Dispose()
        {
            Container.TextLabel.Release();
            Container.CaptionLabel.Release();
            Container.AdditionalTextLabel.Release();
        }

        // PORTED_RVA: 0x4c92d70
        public TooltipController()
        {
        }
    }
}
