// PORTED_CLASS: Assets.Core.Game.Dialogs.Healer.HealerDialogDarkScreen
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591
using System.Collections;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager.LocalCommands;
using Assets.Core.Manager.ModelViews.Ads;
using Assets.Core.Manager.ServerCommands;
using Assets.Core.Models.Arguments;
using Assets.Core.Models.Healer;
using Assets.Core.Models.Users;
using Extensions;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Models.HybridActions;
using Models.Unit;
using TMPro;
using UnityEngine;

namespace Assets.Core.Game.Dialogs.Healer
{
    public class HealerDialogDarkScreen : ModalDialogController
    {
        public GameObject Background;
        public CanvasGroup CanvasGroup;
        public CustomText Text;
        private readonly WaitForSeconds _waitSecond = new WaitForSeconds(1f);
        private IPlayerHealerModel _healer;
        private Coroutine _animationCoroutine;
        private Player _player;

        // PORTED_RVA: 0x4ffb860
        protected override void OnInit()
        {
            base.OnInit();
            _player = _manager.Player;
        }

        // PORTED_RVA: 0x4ffb898
        protected override void OnShown()
        {
            base.OnShown();
            _healer = _manager.Player.PlayerHealerModel;
            _animationCoroutine = StartCoroutine(AnimationRoutine());
        }

        // PORTED_RVA: 0x4ffb8fc
        private IEnumerator AnimationRoutine()
        {
            Background.SetActive(true);
            while (CanvasGroup.alpha < 1f)
            {
                CanvasGroup.alpha = Mathf.MoveTowards(CanvasGroup.alpha, 1f, Time.deltaTime);
                yield return null;
            }

            Text.enabled = true;
            yield return _waitSecond;
            yield return _waitSecond;

            IEither<Unit, string> actionIdEither = _healer.GetActionId();
            if (actionIdEither.IsRight && _manager.ModelView.AdsModelView.CheckAvailable(_manager.EntityContext, _healer.Description.AdsId))
            {
                RewardedAdsContext adsContext = BuildAdsContext(actionIdEither.AsRight, _healer.GetBuffName().AsRight);
                if (adsContext.Check())
                {
                    yield return _player.Context.LocalCommandController
                        .TryExecuteAction<IAdsContext>(new ActionLocalCommand(_player, adsContext.ActionId), _manager.ModelView.AdsModelView.ShowAds, adsContext)
                        .WaitByRoutine();
                }
            }

            Text.enabled = false;
            Background.SetActive(false);
            _animationCoroutine = null;
            Hide();
        }

        // PORTED_RVA: 0x4ffb990
        private RewardedAdsContext BuildAdsContext(string actionId, string buffName)
        {
            Arguments arguments = new Arguments();
            arguments.AddString("sublabel", buffName);
            if (_healer.IsSyncAction(actionId))
            {
                Dictionary<string, object> serverArgs = new Dictionary<string, object>
                {
                    { "converter_id", _healer.Description.SyncConverterId }
                };
                HybridActionContext hybridActionContext = new HybridActionContext(
                    ServerHybridActionsIds.ConvertResourceAndSpendAdImpression,
                    EmptyRaw.Default,
                    serverArgs,
                    string.Empty,
                    string.Empty);
                return new RewardedAdsContext(
                    _manager.EntityContext,
                    _healer.Description.AdsId,
                    new InvokeServerHybridActionCommand(_player, hybridActionContext),
                    actionId,
                    "healer_fail",
                    arguments);
            }

            return new RewardedAdsContext(_manager.EntityContext, _healer.Description.AdsId, actionId, "healer_fail", arguments);
        }

        // PORTED_RVA: 0x4ffbf4c
        protected override void OnNativeReturn()
        {
        }

        // PORTED_RVA: 0x4ffbf50
        public override void Dispose()
        {
            base.Dispose();
            if (_animationCoroutine != null)
            {
                StopCoroutine(_animationCoroutine);
                _animationCoroutine = null;
            }
            CanvasGroup = null;
            Text = null;
            _healer = null;
        }

        // PORTED_RVA: 0x4ffbfc4
        protected override IAwaiter<(bool, object)> GetResult()
        {
            return CompletedAwaiter.Default<(bool, object)>();
        }

        // PORTED_RVA: 0x4ffc058
        public HealerDialogDarkScreen()
        {
        }
    }
}
