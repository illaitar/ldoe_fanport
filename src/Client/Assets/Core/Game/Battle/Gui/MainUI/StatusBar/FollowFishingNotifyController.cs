// PORTED_CLASS: Assets.Core.Game.Battle.Gui.MainUI.StatusBar.FollowFishingNotifyController
using System.Collections.Generic;
using Assets.Core.Any.Tween;
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace Assets.Core.Game.Battle.Gui.MainUI.StatusBar
{
    public class FollowFishingNotifyController : ControllerBase
    {
        [Space]
        public TextMeshProUGUI Label;
        public Image FishIcon;
        public GameObject RecordPanel;
        public GameObject MassPanel;
        public CustomText Mass;

        [SerializeField]
        private GameObject _pointsPanel;

        [SerializeField]
        private CustomText _pointsText;

        public List<GameObject> Stars;
        public List<Color> ColorGrades;
        public List<Image> ColorAttributes;

        [Space]
        public AlphaAnimation AlphaAnimation;
        public LineAnimation LineAnimation;
        public float AnimationDelay;
        private GameManager _manager;

        public bool IsAnimated
        {
            // PORTED_RVA: 0x4ccc620
            get;
            // PORTED_RVA: 0x4ccc628
            private set;
        }

        // PORTED_RVA: 0x4ccc630
        public void Init(GameManager manager)
        {
            _manager = manager;
        }

        // PORTED_RVA: 0x4ccc638
        public void Show(string text, string icon, float mass, bool isRecord, int grade, float points, bool fullNotification = true)
        {
            IsAnimated = true;
            Label.text = text;
            FishIcon.sprite = _manager.LoadManager.GetSprite(icon);
            RecordPanel.SetSafeActive(fullNotification && isRecord);
            MassPanel.SetSafeActive(fullNotification);
            _pointsPanel.SetSafeActive(false);
            Mass.text = TextHelper.LocalizeMass(mass);
            FishIcon.enabled = true;
            FishIcon.SetNativeSize();
            SetNotifyAttributesColor(grade);
            foreach (GameObject star in Stars)
            {
                star.SetSafeActive(false);
            }

            AlphaAnimation.Delay = 0f;
            AlphaAnimation.Duration = 0.2f;
            AlphaAnimation.From = 0f;
            AlphaAnimation.To = 1f;
            AlphaAnimation.Play();
            LineAnimation.Duration = 0.6f;
            LineAnimation.AddOnFinish(_ =>
            {
                AlphaAnimation.Delay = AnimationDelay;
                AlphaAnimation.Duration = 0.3f;
                AlphaAnimation.From = 1f;
                AlphaAnimation.To = 0f;
                AlphaAnimation.AddOnFinish(__ => IsAnimated = false);
                AlphaAnimation.Play();
            });
            LineAnimation.Play();
        }

        // PORTED_RVA: 0x4ccc990
        private void SetNotifyAttributesColor(int grade)
        {
            foreach (Image attribute in ColorAttributes)
            {
                Color color = ColorGrades[grade];
                color.a = attribute.color.a;
                attribute.color = color;
            }
        }

        // PORTED_RVA: 0x4cccb3c
        public override void Dispose()
        {
            LineAnimation.Stop();
            AlphaAnimation.Stop();
            Mass.Release();
        }

        // PORTED_RVA: 0x4cccb7c
        public FollowFishingNotifyController()
        {
            AnimationDelay = 3f;
        }
    }
}
