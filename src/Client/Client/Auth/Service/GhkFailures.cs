// PORTED_CLASS: Client.Auth.Service.GhkFailures
using Framework.Http.Dto.Error;
using Framework.Http.Protocol;

namespace Client.Auth.Service
{
    public static class GhkFailures
    {
        // PORTED_RVA: 0x538421c
        public static AuthFailure Of(ProtocolError<GuestError> error)
        {
            if (error is ProtocolError<GuestError>.Rejected rejected)
            {
                if (rejected.Error is GuestError.Database database)
                {
                    if (database.Message == GuestError.DatabaseMessage.Pool)
                        return Transport("database.pool");
                    if (database.Message == GuestError.DatabaseMessage.Other)
                        return Transport("database.other");
                }
                return Transport(AuthReasons.UnknownRejection);
            }
            return Common(error);
        }

        // PORTED_RVA: 0x5385ba4
        public static AuthFailure Of(ProtocolError<LoginError> error)
        {
            if (error is ProtocolError<LoginError>.Rejected rejected)
            {
                if (rejected.Error is LoginError.Database database)
                {
                    if (database.Message == LoginError.DatabaseMessage.Pool)
                        return Transport("database.pool");
                    if (database.Message == LoginError.DatabaseMessage.Other)
                        return Transport("database.other");
                    return Rejected(AuthReasons.UnknownRejection);
                }
                if (rejected.Error is LoginError.Authorization authorization)
                {
                    if (authorization.Message == LoginError.AuthorizationMessage.ValidationFailed)
                        return Rejected(AuthReasons.ValidationFailed);
                    if (authorization.Message == LoginError.AuthorizationMessage.RemoteRequestFailed)
                        return Transport("authorization.remote_request_failed");
                }
                return Rejected(AuthReasons.UnknownRejection);
            }
            return Common(error);
        }

        // PORTED_RVA: 0x5386778
        public static AuthFailure Of(ProtocolError<LegacyError> error)
        {
            if (error is ProtocolError<LegacyError>.Rejected rejected)
            {
                if (rejected.Error is LegacyError.Database database)
                {
                    if (database.Message == LegacyError.DatabaseMessage.Pool)
                        return Transport("database.pool");
                    if (database.Message == LegacyError.DatabaseMessage.Other)
                        return Transport("database.other");
                    return Rejected(AuthReasons.UnknownRejection);
                }
                if (rejected.Error is LegacyError.LegacyAuth legacyAuth)
                {
                    if (legacyAuth.Message == LegacyError.LegacyAuthMessage.InvalidToken)
                        return Rejected(AuthReasons.LegacyInvalidToken);
                    if (legacyAuth.Message == LegacyError.LegacyAuthMessage.Disabled)
                        return Rejected("legacy_auth.disabled");
                    return Rejected(AuthReasons.UnknownRejection);
                }
                if (rejected.Error is LegacyError.RepeatedMigration migration)
                {
                    if (migration.Account == LegacyError.MigratedAccount.Guest)
                        return Rejected("repeated_migration.guest");
                    if (migration.Account == LegacyError.MigratedAccount.Linked)
                        return Rejected(AuthReasons.RepeatedMigrationLinked);
                    if (migration.Account == LegacyError.MigratedAccount.Deactivated)
                        return Rejected(AuthReasons.RepeatedMigrationDeactivated);
                }
                return Rejected(AuthReasons.UnknownRejection);
            }
            return Common(error);
        }

        // PORTED_RVA: 0x5387078
        public static AuthFailure Of(ProtocolError<GameError> error)
        {
            if (error is ProtocolError<GameError>.Rejected rejected)
            {
                if (rejected.Error is GameError.Database database)
                {
                    if (database.Message == GameError.DatabaseMessage.UserNotFound)
                        return Rejected(AuthReasons.UserNotFound);
                    if (database.Message == GameError.DatabaseMessage.Pool)
                        return Transport("database.pool");
                    if (database.Message == GameError.DatabaseMessage.Other)
                        return Transport("database.other");
                    return Rejected(AuthReasons.UnknownRejection);
                }
                if (rejected.Error is GameError.GameServer gameServer)
                {
                    if (gameServer.Message == GameError.GameServerMessage.AuthorizationFailed)
                        return Transport(AuthReasons.GameServerAuthorizationFailed);
                    return Rejected(AuthReasons.UnknownRejection);
                }
                if (rejected.Error is GameError.Deactivated)
                    return Rejected(AuthReasons.Deactivated);
                return Rejected(AuthReasons.UnknownRejection);
            }
            return Common(error);
        }

        // PORTED_RVA: 0x5384f80
        public static AuthFailure Of(ProtocolError<LinkError> error)
        {
            if (error is ProtocolError<LinkError>.Rejected rejected)
            {
                if (rejected.Error is LinkError.Database database)
                {
                    if (database.Message == LinkError.DatabaseMessage.UserNotFound)
                        return Rejected(AuthReasons.UserNotFound);
                    if (database.Message == LinkError.DatabaseMessage.Conflict)
                        return Rejected(AuthReasons.LinkConflict);
                    if (database.Message == LinkError.DatabaseMessage.Pool)
                        return Transport("database.pool");
                    if (database.Message == LinkError.DatabaseMessage.Other)
                        return Transport("database.other");
                    return Rejected(AuthReasons.UnknownRejection);
                }
                if (rejected.Error is LinkError.Authorization authorization)
                {
                    if (authorization.Message == LinkError.AuthorizationMessage.ValidationFailed)
                        return Rejected(AuthReasons.ValidationFailed);
                    if (authorization.Message == LinkError.AuthorizationMessage.RemoteRequestFailed)
                        return Transport("authorization.remote_request_failed");
                }
                return Rejected(AuthReasons.UnknownRejection);
            }
            return Common(error);
        }

        // PORTED_RVA: 0x5383124
        public static AuthFailure Of(ProtocolError<GetLinkError> error)
        {
            if (error is ProtocolError<GetLinkError>.Rejected rejected)
            {
                if (rejected.Error is GetLinkError.Database database)
                {
                    if (database.Message == GetLinkError.DatabaseMessage.UserNotFound)
                        return Rejected(AuthReasons.UserNotFound);
                    if (database.Message == GetLinkError.DatabaseMessage.Pool)
                        return Transport("database.pool");
                    if (database.Message == GetLinkError.DatabaseMessage.Other)
                        return Transport("database.other");
                }
                return Rejected(AuthReasons.UnknownRejection);
            }
            return Common(error);
        }

        // PORTED_RVA: 0x5382808
        public static AuthFailure Of(ProtocolError<ForwardTokenError> error)
        {
            if (error is ProtocolError<ForwardTokenError>.Rejected rejected)
            {
                if (rejected.Error is ForwardTokenError.Database database)
                {
                    if (database.Message == ForwardTokenError.DatabaseMessage.UserNotFound)
                        return Rejected(AuthReasons.UserNotFound);
                    if (database.Message == ForwardTokenError.DatabaseMessage.Pool)
                        return Transport("database.pool");
                    if (database.Message == ForwardTokenError.DatabaseMessage.Other)
                        return Transport("database.other");
                    return Rejected(AuthReasons.UnknownRejection);
                }
                if (rejected.Error is ForwardTokenError.Token token)
                {
                    if (token.Message == ForwardTokenError.TokenMessage.GenerationDisabled)
                        return Rejected("token.generation_disabled");
                    if (token.Message == ForwardTokenError.TokenMessage.GenerationFailed)
                        return Rejected("token.generation_failed");
                }
                return Rejected(AuthReasons.UnknownRejection);
            }
            return Common(error);
        }

        // PORTED_RVA: 0x53886f4
        public static AuthFailure Of(ProtocolError<OpsTokenError> error)
        {
            if (error is ProtocolError<OpsTokenError>.Rejected rejected)
            {
                if (rejected.Error is OpsTokenError.Database database)
                {
                    if (database.Message == OpsTokenError.DatabaseMessage.UserNotFound)
                        return Rejected(AuthReasons.UserNotFound);
                    if (database.Message == OpsTokenError.DatabaseMessage.Pool)
                        return Transport("database.pool");
                    if (database.Message == OpsTokenError.DatabaseMessage.Other)
                        return Transport("database.other");
                    return Rejected(AuthReasons.UnknownRejection);
                }
                if (rejected.Error is OpsTokenError.Token token)
                {
                    if (token.Message == OpsTokenError.TokenMessage.GenerationDisabled)
                        return Rejected("token.generation_disabled");
                    if (token.Message == OpsTokenError.TokenMessage.GenerationFailed)
                        return Rejected("token.generation_failed");
                }
                return Rejected(AuthReasons.UnknownRejection);
            }
            return Common(error);
        }

        // PORTED_RVA: 0x538888c
        public static string OutcomeName(this AuthFailure failure)
        {
            return failure.Transport ? "Transport" : "Rejected";
        }

        // PORTED_RVA: 0x5388618
        private static AuthFailure Transport(string reason)
        {
            return new AuthFailure(reason, true);
        }

        // PORTED_RVA: 0x5388688
        private static AuthFailure Rejected(string reason)
        {
            return new AuthFailure(reason, false);
        }

        // PORTED_RVA: 0x66d0ba0
        private static AuthFailure Common<T>(ProtocolError<T> error)
        {
            if (error is ProtocolError<T>.UnexpectedStatus unexpected && unexpected.StatusCode == 400)
                return Rejected(AuthReasons.Common(error));
            return Transport(AuthReasons.Common(error));
        }
    }
}
