using Assets.Core.Extensions;
using Assets.Core.Game.UI.State;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Extensions;

namespace Assets.Core.UI.Common.NotificationBubleView
{
    public class NotificationBubbleView : ViewBase, INotificationBubbleView
    {
        [SerializeField]
        private CustomText NotificationLabel;
        [SerializeField]
        private StateElementBase NotificationState;
        [SerializeField]
        private StateGraphicColor ColorNotifyState;
        [SerializeField]
        private Image NotifyImage;

        // PORTED_RVA: 0x53f0648
        public void Draw(int count, bool showIcon)
        {
            if (count > 0)
            {
                GameObject.SetSafeActive(true);
                NotificationState.State = 1;
                NotificationLabel.text = count.ToString();
            }
            else if (showIcon)
            {
                GameObject.SetSafeActive(true);
                NotificationState.State = 0;
            }
            else
            {
                GameObject.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x53f071c
        public void ChangeColor(int colorState)
        {
            ColorNotifyState.State = colorState;
        }

        // PORTED_RVA: 0x53f0738
        public void ChangeColor(Sprite notifyImage)
        {
            NotifyImage.sprite = notifyImage;
        }

        // PORTED_RVA: 0x53f0750
        protected override void OnInit()
        {
        }

        // PORTED_RVA: 0x53f0754
        protected override void OnDispose()
        {
        }

        // PORTED_RVA: 0x53f0758
        public NotificationBubbleView()
        {
        }
    }
}
