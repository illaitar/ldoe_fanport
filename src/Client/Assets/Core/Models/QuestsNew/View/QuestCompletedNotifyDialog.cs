// PORTED_CLASS: Assets.Core.Models.QuestsNew.View.QuestCompletedNotifyDialog
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using Assets.Core.Game.Dialogs;
using Assets.Core.Game.Dialogs.TrophyRoad.Descriptions;
using Assets.Core.Game.UI.State;
using Assets.Core.Manager.Audio;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using I2.Loc;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Core.Models.QuestsNew.View
{
    public class QuestCompletedNotifyDialog : ModalDialogController
    {
        private enum NotifyLayout
        {
            Quest = 0,
            Chapter = 1,
        }

        [SerializeField]
        private Localize _descriptionLocalize;
        [SerializeField]
        private Localize _questTitleLocalize;
        [SerializeField]
        private Image _chapterRewardIcon;
        [SerializeField]
        private StateElementBase _notifyLayout;
        [SerializeField]
        private StateElementBase _iconTypeElementBase;
        [SerializeField]
        private StateElementBase _iconStateElementBase;
        private YieldInstruction _waitForShow;
        private Coroutine _notifySequenceCoroutine;
        private ISoundUnit _notifySound;

        // PORTED_RVA: 0x5c6354c
        public override bool BlockingDpad => false;

        // PORTED_RVA: 0x5c63554
        public override bool IsDecorativeNotification => true;

        // PORTED_RVA: 0x5c6355c
        protected override string AppearAnimation => "RewardNotify_Show";

        // PORTED_RVA: 0x5c6359c
        protected override string HideAnimation => "RewardNotify_Hide";

        // PORTED_RVA: 0x5c635dc
        protected override void OnShow()
        {
            base.OnShow();
            string chapterCompleteSound = string.Empty;
            float duration;
            if (GetParam<bool>("isPoiDescription", false))
            {
                bool isPoiEntrance = GetParam<bool>("isPoiEntrance", false);
                string openAudio = GetParam<string>("open_audio", string.Empty);
                if (!string.IsNullOrEmpty(openAudio))
                {
                    OpenDialogSoundId = openAudio;
                }
                if (isPoiEntrance)
                {
                    duration = SetupPoiEntranceNotify();
                }
                else
                {
                    duration = SetupPoiCompleteNotify();
                }
            }
            else if (GetParam<bool>("is_chapter_completed", false))
            {
                NotifyDescription completeChapterNotify = GetParam<NotifyDescription>("complete_chapter_notify_description", null);
                duration = SetupChapterNotify(completeChapterNotify, out chapterCompleteSound);
            }
            else
            {
                duration = SetupQuestNotify();
            }

            _waitForShow = new WaitForSeconds(duration);
            BeginShowSequence(chapterCompleteSound);
        }

        // PORTED_RVA: 0x5c63c9c
        private float SetupChapterNotify(NotifyDescription completeChapterNotifyDescription, out string completeSound)
        {
            _questTitleLocalize.Term = completeChapterNotifyDescription.Title;
            _descriptionLocalize.Term = completeChapterNotifyDescription.Description;
            _chapterRewardIcon.sprite = _manager.LoadManager.GetSprite(completeChapterNotifyDescription.Icon);
            _notifyLayout.State = (int)NotifyLayout.Chapter;
            _iconStateElementBase.State = 0;
            completeSound = completeChapterNotifyDescription.SoundId;
            return completeChapterNotifyDescription.Duration;
        }

        // PORTED_RVA: 0x5c63aa8
        private float SetupQuestNotify()
        {
            IQuestViewDescription questViewDescription = GetParam<IQuestViewDescription>("quest_view_description", null);
            IDictionary<string, object> notifyDescription = GetParam<IDictionary<string, object>>("notify_description", null);
            _questTitleLocalize.Term = questViewDescription.QuestName;
            _descriptionLocalize.Term = notifyDescription.GetString("quest_completed_overlay_notify_description", string.Empty);
            _notifyLayout.State = (int)NotifyLayout.Quest;
            _iconStateElementBase.State = 0;
            if (notifyDescription.TryGetValue("quest_completed_overlay_notify_show_time", out object value))
            {
                return Convert.ToSingle(value, CultureInfo.InvariantCulture);
            }
            return 2f;
        }

        // PORTED_RVA: 0x5c63950
        private float SetupPoiEntranceNotify()
        {
            _questTitleLocalize.Term = GetParam<string>("poi_title", null);
            _descriptionLocalize.Term = GetParam<string>("poi_description", null);
            _notifyLayout.State = (int)NotifyLayout.Quest;
            _iconTypeElementBase.State = GetParam<int>("icon_type", 0);
            _iconStateElementBase.State = 1;
            return 2f;
        }

        // PORTED_RVA: 0x5c637f8
        private float SetupPoiCompleteNotify()
        {
            _questTitleLocalize.Term = GetParam<string>("poi_title", null);
            _descriptionLocalize.Term = GetParam<string>("poi_description", null);
            _notifyLayout.State = (int)NotifyLayout.Quest;
            _iconTypeElementBase.State = GetParam<int>("icon_type", 0);
            _iconStateElementBase.State = 1;
            return 2f;
        }

        // PORTED_RVA: 0x5c63d6c
        private void BeginShowSequence(string chapterCompleteSound)
        {
            if (_notifySequenceCoroutine != null)
            {
                StopCoroutine(_notifySequenceCoroutine);
                StopAnimations();
            }
            _notifySequenceCoroutine = StartCoroutine(NotifySequenceCoroutine(chapterCompleteSound));
        }

        // PORTED_RVA: 0x5c63ed4
        private IEnumerator NotifySequenceCoroutine(string chapterCompleteSound)
        {
            PlaySound(chapterCompleteSound);
            Root.SetSafeActive(true);
            DialogAnimation.Play(AppearAnimation);
            yield return _waitForShow;
            Hide();
        }

        // PORTED_RVA: 0x5c63f84
        private void PlaySound(string chapterCompleteSound)
        {
            if (!string.IsNullOrEmpty(chapterCompleteSound))
            {
                _notifySound = _manager.SoundManager.PlaySound(chapterCompleteSound);
            }
        }

        // PORTED_RVA: 0x5c63fe8
        protected override void OnHidden()
        {
            base.OnHidden();
            _notifySequenceCoroutine = null;
            _iconStateElementBase.State = 0;
        }

        // PORTED_RVA: 0x5c63dd0
        private void StopAnimations()
        {
            _notifySound?.Stop(0.05f);
            DialogAnimation.Stop(AppearAnimation);
            DialogAnimation.Stop(HideAnimation);
        }

        // PORTED_RVA: 0x5c64028
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x5c6402c
        protected override IAwaiter<ValueTuple<bool, object>> GetResult()
        {
            return CompletedAwaiter.Default<ValueTuple<bool, object>>();
        }

        // PORTED_RVA: 0x5c640c0
        public QuestCompletedNotifyDialog()
        {
        }
    }
}
