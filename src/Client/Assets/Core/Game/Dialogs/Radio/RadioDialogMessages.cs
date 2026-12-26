// PORTED_CLASS: Assets.Core.Game.Dialogs.Radio.RadioDialogMessages
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections;
using System.Collections.Generic;
using Assets.Core.Game.Dialogs.Radio.RadioStates;
using Assets.Core.Manager;
using Assets.Core.Models.Users;
using Extensions;
using I2.Loc;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Radio
{
    public class RadioDialogMessages : ControllerBase
    {
        public List<RadioDialogMessage> Messages;
        [SerializeField]
        private RectTransform _rootTransform;
        private RadioStateViewDescription _viewDescription;

        // PORTED_RVA: 0x4ecef4c
        public void Show(RadioStateViewDescription viewDescription)
        {
            _viewDescription = viewDescription;
            StopAllCoroutines();
            SetMessage(Messages[0], _viewDescription.Messages[0]);
            for (int i = 1; i < Messages.Count; i++)
            {
                Messages[i].Root.SetSafeActive(false);
            }
        }

        // PORTED_RVA: 0x4ecf270
        public void ShowNext(GameManager manager)
        {
            SetupMessages(manager);
            StartCoroutine(DelayedShow(1f));
        }

        // PORTED_RVA: 0x4ecf514
        public void ShowNextImmediate(GameManager manager)
        {
            SetupMessages(manager);
            StartCoroutine(DelayedShow(0f));
        }

        // PORTED_RVA: 0x4ecf498
        private IEnumerator DelayedShow(float delay)
        {
            if (Messages.Count < 2)
            {
                yield break;
            }

            for (int i = 1; i < _viewDescription.Messages.Count; i++)
            {
                Messages[i].Root.SetSafeActive(true);
                if (delay > 0f)
                {
                    yield return new WaitForSeconds(delay);
                }
            }
        }

        // PORTED_RVA: 0x4ecf29c
        private void SetupMessages(GameManager manager)
        {
            if (Messages.Count < 2)
            {
                return;
            }

            int diff = _viewDescription.Messages.Count - Messages.Count;
            if (diff > 0)
            {
                for (int i = 0; i < diff; i++)
                {
                    Messages.Add(CreateMessageContainer(manager, _rootTransform));
                }
            }

            for (int i = 1; i < _viewDescription.Messages.Count; i++)
            {
                SetMessage(Messages[i], _viewDescription.Messages[i], GetMessageSenderName(_viewDescription.Messages[i], manager.Player));
            }
        }

        // PORTED_RVA: 0x4ecf064
        private void SetMessage(RadioDialogMessage message, RadioStateMessageViewDescription descriptionMessage, string name = null)
        {
            if (string.IsNullOrEmpty(name))
            {
                name = LocalizationManager.GetTermTranslation(descriptionMessage.Caption, true);
            }

            message.CaptionLabel.text = name;
            string label = descriptionMessage.Description.GetLabel(GameManager.Instance.Player, GameManager.Instance.EntityContext.Arguments);
            message.DescriptionLabel.text = LocalizationManager.GetTermTranslation(label, true);
        }

        // PORTED_RVA: 0x4ecf66c
        private static string GetMessageSenderName(RadioStateMessageViewDescription description, Player player)
        {
            if (description.Type != RadioStateMessageType.PlayerResponse)
            {
                return null;
            }

            return player.Name;
        }

        // PORTED_RVA: 0x4ecf568
        private static RadioDialogMessage CreateMessageContainer(GameManager manager, RectTransform root)
        {
            GameObject go = Object.Instantiate(manager.LoadManager.GetLoader(LoaderType.Dialogs).Get<GameObject>("prefab_RadioDialogMessage"), root);
            go.SetSafeActive(false);
            return go.GetComponent<RadioDialogMessage>();
        }

        // PORTED_RVA: 0x4ecf6a4
        public override void Dispose()
        {
            Object.Destroy(gameObject);
        }

        // PORTED_RVA: 0x4ecf6ac
        public RadioDialogMessages()
        {
        }
    }
}
