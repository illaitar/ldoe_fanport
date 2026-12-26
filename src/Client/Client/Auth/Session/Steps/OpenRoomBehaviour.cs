// PORTED_CLASS: Client.Auth.Session.Steps.OpenRoomBehaviour
using System;
using Assets.Core.Manager;
using Assets.Core.Manager.BtlConnectManager;
using Client.Auth.Service;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.Dto.Response;
using Models.Unit;

namespace Client.Auth.Session.Steps
{
    public sealed class OpenRoomBehaviour : SessionStepBehaviour<IEither<RoomFailure, GameResponse>>
    {
        private readonly IAuthenticationController _authController;
        private readonly IBtlConnection _btlConnection;
        private readonly GameSession _session;

        // PORTED_RVA: 0x537a6cc
        public OpenRoomBehaviour(IAuthenticationController authController, IBtlConnection btlConnection, GameSession session)
        {
            _authController = authController;
            _btlConnection = btlConnection;
            _session = session;
        }

        // PORTED_RVA: 0x537e968
        protected override IAwaiter<IEither<RoomFailure, GameResponse>> StartRequest(SessionContext context)
        {
            return _authController.OpenRoom(context.Token);
        }

        // PORTED_RVA: 0x537ea1c
        protected override SessionStepStatus OnResult(SessionContext context, IEither<RoomFailure, GameResponse> room)
        {
            if (room.IsLeft)
            {
                RoomFailure failure = room.AsLeft;
                context.RoomFailure = failure;
                CrashlyticsManager.LogCustom(string.Format("[auth] Room failed reason={0} token_rejected={1}", failure.Reason, failure.TokenRejected));
                if (failure.TokenRejected)
                    return SessionStepStatus.FailedRecoverable;
                context.Closure = new SessionClosure(failure.Reason, false);
                return SessionStepStatus.FailedTerminal;
            }

            context.RoomFailure = null;
            GameResponse response = room.AsRight;
            _session.SetUid(response.Uid);
            CrashlyticsManager.LogCustom(string.Format("[auth] Room received uid={0} host={1}:{2}", response.Uid, response.Host, response.Port));

            IEither<string, Unit> connect = _btlConnection.Connect(response.Uid, response.Host, response.Port, response.Token);
            if (connect.IsLeft)
            {
                CrashlyticsManager.LogCustom("[auth] Btl connect refused reason=" + connect.AsLeft);
                context.Closure = new SessionClosure(connect.AsLeft, false);
                return SessionStepStatus.FailedTerminal;
            }
            return SessionStepStatus.Succeeded;
        }

        // PORTED_RVA: 0x537ef78
        protected override SessionStepStatus OnException(SessionContext context, Exception exception)
        {
            CrashlyticsManager.LogCustom("[auth] Room exception " + exception.GetType().Name);
            context.Closure = new SessionClosure("open_room_exception", false);
            return SessionStepStatus.FailedTerminal;
        }
    }
}
