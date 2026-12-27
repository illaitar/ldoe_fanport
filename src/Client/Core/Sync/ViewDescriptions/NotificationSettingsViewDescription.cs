// PORTED_CLASS: Core.Sync.ViewDescriptions.NotificationSettingsViewDescription
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using System.Linq;
using Assets.Core.Models.Sync.Notifications;
using UnityEngine;

namespace Core.Sync.ViewDescriptions
{
    [CreateAssetMenu(fileName = "NotificationSettings", menuName = "ScriptableObjects/NotificationSettings")]
    public class NotificationSettingsViewDescription : ScriptableObject
    {
        [SerializeField]
        private List<NotificationColor> _notificationColorList;

        [SerializeField]
        private float _timeout;

        [SerializeField]
        private float _duration;

        [SerializeField]
        private float _minimalResumeDuration;

        [SerializeField]
        private string _notificationSound;

        private Dictionary<int, Color> _colors;

        public float Timeout => _timeout;
        public float Duration => _duration;
        public float MinResumeDuration => _minimalResumeDuration;
        public string NotificationSound => _notificationSound;

        public Color GetColor(NotifyChannel channel)
        {
            if (_colors == null)
            {
                InitColors();
            }

            foreach (int key in _colors.Keys)
            {
                if ((key & (int)channel) != 0 && _colors.TryGetValue(key, out Color color))
                {
                    return color;
                }
            }

            return Color.white;
        }

        private void InitColors()
        {
            _colors = new Dictionary<int, Color>(_notificationColorList != null ? _notificationColorList.Count : 0);
            if (_notificationColorList == null)
            {
                return;
            }

            foreach (NotificationColor item in _notificationColorList)
            {
                if (item == null || item.Channels == null)
                {
                    continue;
                }

                int mask = item.Channels.Aggregate(0, Sum);
                _colors[mask] = item.Color;
            }
        }

        private int Sum(int source, NotifyChannel channel)
        {
            return source | (int)channel;
        }

        public NotificationSettingsViewDescription()
        {
            _duration = 4f;
            _minimalResumeDuration = 2f;
        }
    }
}
