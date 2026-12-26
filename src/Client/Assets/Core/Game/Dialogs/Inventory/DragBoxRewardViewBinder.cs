// PORTED_CLASS: Assets.Core.Game.Dialogs.Inventory.DragBoxRewardViewBinder
using System.Collections.Generic;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager;
using Extensions;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Game.Dialogs.Inventory
{
    public sealed class DragBoxRewardViewBinder
    {
        private readonly GameManager _manager;
        private readonly Dictionary<string, Sprite> _iconCache = new Dictionary<string, Sprite>();
        private readonly GameObject _eventReputationObject;
        private readonly StateElementBase _eventReputationState;
        private readonly CustomText _pointsLabel;
        private readonly Image _reputationIcon;
        private readonly GameObject _gradeObject;
        private readonly StateElementBase _gradeState;
        private readonly GameObject _timeLimitObject;
        private readonly StateElementBase _timeLimitState;

        // PORTED_RVA: 0x50375e4
        public DragBoxRewardViewBinder(GameManager manager, Transform root)
        {
            _manager = manager;
            Transform eventRepTransform = root.FindObject("EventReputation");
            _eventReputationObject = eventRepTransform != null ? eventRepTransform.gameObject : null;
            _eventReputationState = _eventReputationObject != null ? _eventReputationObject.GetComponent<StateElementBase>() : null;
            Transform pointsTransform = root.FindObject("TxtPointsCount");
            _pointsLabel = pointsTransform != null ? pointsTransform.GetComponent<CustomText>() : null;
            Transform iconTransform = root.FindObject("IcReputation");
            _reputationIcon = iconTransform != null ? iconTransform.GetComponent<Image>() : null;
            Transform gradeTransform = root.FindObject("IconGrade");
            _gradeObject = gradeTransform != null ? gradeTransform.gameObject : null;
            _gradeState = _gradeObject != null ? _gradeObject.GetComponent<StateElementBase>() : null;
            Transform timeLimitTransform = root.FindObject("IconTimeLimit");
            _timeLimitObject = timeLimitTransform != null ? timeLimitTransform.gameObject : null;
            _timeLimitState = _timeLimitObject != null ? _timeLimitObject.GetComponent<StateElementBase>() : null;
        }

        // PORTED_RVA: 0x503789c
        public void Hide()
        {
            if (_eventReputationObject != null)
            {
                _eventReputationObject.SetActive(false);
            }
            if (_gradeObject != null)
            {
                _gradeObject.SetActive(false);
            }
            if (_timeLimitObject != null)
            {
                _timeLimitObject.SetActive(false);
            }
        }

        // PORTED_RVA: 0x503799c
        public void Apply(DragBoxRewardViewData data)
        {
            if (_eventReputationObject == null)
            {
                return;
            }
            _eventReputationObject.SetActive(data.ShowReputation);
            if (data.ShowReputation)
            {
                _eventReputationState.State = data.ReputationState;
                _pointsLabel.text = string.Format("+{0}", data.ReputationPoints.ToString());
                if (!string.IsNullOrEmpty(data.ReputationIconId))
                {
                    _reputationIcon.sprite = GetIcon(data.ReputationIconId);
                }
            }
            _gradeState.State = data.GradeState;
            _gradeObject.SetActive(data.ShowGrade);
            _timeLimitObject.SetActive(data.ShowTimeLimit);
            _timeLimitState.State = data.GradeState;
        }

        // PORTED_RVA: 0x5037b90
        private Sprite GetIcon(string iconId)
        {
            if (_iconCache.TryGetValue(iconId, out Sprite sprite))
            {
                return sprite;
            }
            sprite = _manager.LoadManager.GetSprite(iconId);
            _iconCache[iconId] = sprite;
            return sprite;
        }
    }
}
