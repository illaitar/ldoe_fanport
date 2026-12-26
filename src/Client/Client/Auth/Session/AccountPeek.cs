// PORTED_CLASS: Client.Auth.Session.AccountPeek
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Threading.Tasks;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Factory;
using Assets.Core.Game.Dialogs.TrophyRoad.Models;
using Assets.Core.Manager;
using Assets.Core.Manager.Requests.Socket;
using Client.Auth.Service;
using Extensions;
using Framework.Http.Dto.Response;
using Framework.Http.Protocol;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Callbacks;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using LdoeClient.Network;
using Models.Message;
using UnityEngine;

namespace Client.Auth.Session
{
    public sealed class AccountPeek
    {
        public const string Busy = "busy";
        public const string AccountOnline = "account_online";
        private const string ConnectTimeoutReason = "peek_connect_timeout";
        private const float StepTimeoutSeconds = 15f;
        private const int LoadAttempts = 5;

        private readonly IAuthService _authService;
        private readonly IUdpWrapper _wrapper;
        private readonly CryptoManager _crypto;
        private readonly TrophyRoadChapterOrder _chapterOrder;
        private readonly string _versionSync;
        private readonly long _specInfo;
        private bool _busy;

        // PORTED_RVA: 0x53682a0
        public AccountPeek(
            IAuthService authService,
            IUdpWrapper wrapper,
            CryptoManager crypto,
            TrophyRoadChapterOrder chapterOrder,
            string versionSync,
            long specInfo)
        {
            _authService = authService;
            _wrapper = wrapper;
            _crypto = crypto;
            _chapterOrder = chapterOrder;
            _versionSync = versionSync;
            _specInfo = specInfo;
        }

        // PORTED_RVA: 0x536833c
        // PORTED_RVA: 0x5369ecc
        public async IAwaiter<IEither<string, AccountPreview>> Peek(string jwt)
        {
            if (_busy)
            {
                return Fail(Busy);
            }

            _busy = true;
            try
            {
                return await Run(jwt);
            }
            finally
            {
                _wrapper.Close("peek_done");
                _busy = false;
            }
        }

        // PORTED_RVA: 0x5368424
        // PORTED_RVA: 0x536b1ec
        private async IAwaiter<IEither<string, AccountPreview>> Run(string jwt)
        {
            CrashlyticsManager.LogCustom("[peek] Peek started");

            var loginResult = await _authService.Login(jwt);
            if (loginResult.IsLeft)
            {
                if (!GhkFailures.Of(loginResult.AsLeft).Transport)
                {
                    CrashlyticsManager.LogException(new FirstCustomException(
                        "[AccountPeek] Kefir ID login rejected right after a link conflict",
                        new StackTrace().ToString()));
                }

                return Fail("login", loginResult.AsLeft);
            }

            CrashlyticsManager.LogCustom(string.Format("[peek] Login completed new_account={0}", loginResult.AsRight.NewUser));

            var gameResult = await _authService.Game(loginResult.AsRight.AuthToken);
            if (gameResult.IsLeft)
            {
                return Fail("game", gameResult.AsLeft);
            }

            GameResponse room = gameResult.AsRight;
            CrashlyticsManager.LogCustom("[peek] Room received uid=" + room.Uid);

            var connectAwaiter = _wrapper.Connect(room.Host, room.Port, room.Uid, room.Uid, room.Token, 0);
            if (!await WaitUntil(() => connectAwaiter.IsCompleted))
            {
                _wrapper.Close(ConnectTimeoutReason);
                if (!await WaitUntil(() => connectAwaiter.IsCompleted))
                {
                    return FailReported("connect: timeout");
                }
            }

            var connectResult = connectAwaiter.GetResult();
            if (connectResult.IsLeft)
            {
                PeerConnectFail reason = connectResult.AsLeft.Item1;
                string failReason = reason == PeerConnectFail.AlreadyConnected
                    ? AccountOnline
                    : string.Format("connect: {0}", reason);
                return Fail(failReason);
            }

            if (!await WaitUntil(() => _wrapper.IsAuthenticated))
            {
                return FailReported("authorize timeout");
            }

            CrashlyticsManager.LogCustom("[peek] Peer connected");

            string syncError = await Send("send_client_sync_version", new Dictionary<string, string>
            {
                { "version", _versionSync }
            });
            if (syncError != null)
            {
                return Fail("sync_version: " + syncError);
            }

            AccountServerInfo serverInfo = await RequestServerInfo();
            return await LoadPreview(room.Uid, serverInfo);
        }

        // PORTED_RVA: 0x5368510
        // PORTED_RVA: 0x536a390
        private async IAwaiter<AccountServerInfo> RequestServerInfo()
        {
            IValue response = null;
            IValue error = null;
            bool completed = false;

            ActionCallbacks callbacks = new ActionCallbacks(
                value =>
                {
                    response = value;
                    completed = true;
                },
                value =>
                {
                    error = value;
                    completed = true;
                });

            _wrapper.SendMessage(new GetAccountPreviewMessage(), callbacks);

            if (!await WaitUntil(() => completed))
            {
                CrashlyticsManager.LogCustom("[peek] Account preview timeout");
                return null;
            }

            if (response == null)
            {
                CrashlyticsManager.LogCustom("[peek] Account preview failed: " + (error != null ? error.ToString() : null));
                return null;
            }

            AccountServerInfo parsed = AccountServerInfo.Parse(response);
            if (parsed == null)
            {
                CrashlyticsManager.LogException(new FirstCustomException(
                    "[AccountPeek] Account preview response does not match the contract",
                    new StackTrace().ToString()));
                return null;
            }

            CrashlyticsManager.LogCustom("[peek] Account preview received");
            return parsed;
        }

        // PORTED_RVA: 0x53685dc
        // PORTED_RVA: 0x5369484
        private async IAwaiter<IEither<string, AccountPreview>> LoadPreview(string uid, AccountServerInfo serverInfo)
        {
            string lastError = "no_attempts";
            for (int i = 0; i < LoadAttempts; i++)
            {
                Dictionary<string, string> parameters = new Dictionary<string, string>
                {
                    { "crc", _specInfo.ToString() }
                };
                SocketRequest request = BuildRequest("load", parameters);
                string error = await SendRequest(request);
                if (error != null)
                {
                    if (error == "account_deleted")
                    {
                        return Fail(error);
                    }

                    lastError = error;
                    if (PlayerBlobLoader.RetriableErrors.Contains(error))
                    {
                        await Task.Delay(1000).ContinueInMainThread();
                    }

                    continue;
                }

                IEither<string, IDictionary<string, object>> parsed = PlayerBlobLoader.ParseResponse(request.GetResponse());
                if (parsed.IsRight)
                {
                    return BuildPreview(uid, parsed.AsRight, serverInfo);
                }

                lastError = parsed.AsLeft;
            }

            return FailReported("load: " + lastError);
        }

        // PORTED_RVA: 0x53686dc
        internal IEither<string, AccountPreview> BuildPreview(string uid, IDictionary<string, object> blob, AccountServerInfo serverInfo)
        {
            string data = blob.GetString("data", "");
            if (string.IsNullOrEmpty(data))
            {
                CrashlyticsManager.LogCustom("[peek] Peek completed: account has no progress");
                return new Right<string, AccountPreview>(new AccountPreview(uid, 1, true, string.Empty, string.Empty, serverInfo));
            }

            IDictionary<string, object> save = _crypto.GetData(data, 6291456);
            if (save == null)
            {
                return FailReported("blob parse failed");
            }

            AccountPreview preview = PreviewFromSave(uid, save, _chapterOrder, serverInfo);
            CrashlyticsManager.LogCustom(string.Format("[peek] Peek completed: level={0} chapter={1}", preview.Level, preview.ChapterNameTerm));
            return new Right<string, AccountPreview>(preview);
        }

        // PORTED_RVA: 0x5368b04
        internal static AccountPreview PreviewFromSave(
            string uid,
            IDictionary<string, object> save,
            TrophyRoadChapterOrder chapterOrder,
            AccountServerInfo serverInfo)
        {
            IDictionary<string, object> player = save.TryGetNode("player");
            int level = player.TryGetNode("resources").TryGetNode("experience").GetInt("current_level", 0) + 1;
            string chapterNameTerm = chapterOrder.ResolveCurrentChapterTerm(player.TryGetNode("trophy_road"));
            string saveName = player.GetString("name", "");
            return new AccountPreview(uid, level, false, chapterNameTerm, saveName, serverInfo);
        }

        // PORTED_RVA: 0x5368cb0
        // PORTED_RVA: 0x536d23c
        private async IAwaiter<string> Send(string requestId, Dictionary<string, string> parameters)
        {
            return await SendRequest(BuildRequest(requestId, parameters));
        }

        // PORTED_RVA: 0x5368dac
        // PORTED_RVA: 0x536d60c
        private async IAwaiter<string> SendRequest(SocketRequest request)
        {
            _wrapper.SendMessage(request.Message, request.Callbacks);
            if (!await WaitUntil(() => request.CheckLoaded(0.0)))
            {
                return "timeout";
            }

            string error = request.GetError();
            return string.IsNullOrEmpty(error) ? null : error;
        }

        // PORTED_RVA: 0x5368e94
        private static SocketRequest BuildRequest(string requestId, Dictionary<string, string> parameters)
        {
            return FactoryManager.Factory.Build<SocketRequest>(
                requestId,
                new object[] { "", requestId, parameters, null, null, 0f });
        }

        // PORTED_RVA: 0x536906c
        // PORTED_RVA: 0x536dbb0
        private static async IAwaiter<bool> WaitUntil(Func<bool> condition)
        {
            float deadline = Time.realtimeSinceStartup + StepTimeoutSeconds;
            while (!condition())
            {
                if (Time.realtimeSinceStartup > deadline)
                {
                    return false;
                }

                await AsyncExtensions.WaitForFrames(1);
            }

            return true;
        }

        // PORTED_RVA: 0x5369138
        private static IEither<string, AccountPreview> Fail(string reason)
        {
            CrashlyticsManager.LogCustom("[peek] Peek failed: " + reason);
            return new Left<string, AccountPreview>(reason);
        }

        // PORTED_RVA: 0x53689d8
        private static IEither<string, AccountPreview> FailReported(string reason)
        {
            CrashlyticsManager.LogCustom("[peek] Peek gave up: " + reason);
            CrashlyticsManager.LogException(new FirstCustomException("[AccountPeek] Peek gave up", new StackTrace().ToString()));
            return Fail(reason);
        }

        // PORTED_RVA: 0x668d108
        private static IEither<string, AccountPreview> Fail<T>(string stage, ProtocolError<T> error)
        {
            string reason = error is ProtocolError<T>.Rejected rejected
                ? (rejected.Error?.ToString() ?? "unknown_rejection")
                : AuthReasons.Common(error);
            CrashlyticsManager.LogCustom("[peek] Peek failed at " + stage + ": " + AuthReasons.Detail(error));
            return new Left<string, AccountPreview>(stage + ": " + reason);
        }
    }
}
