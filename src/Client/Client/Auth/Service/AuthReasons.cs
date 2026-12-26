// PORTED_CLASS: Client.Auth.Service.AuthReasons
using Framework.Http.Protocol;

namespace Client.Auth.Service
{
    public static class AuthReasons
    {
        public const string SignInRequired = "sign_in_required";
        public const string SignInRequiredAlreadyBound = "sign_in_required_already_bound";
        public const string SignInRequiredBanned = "sign_in_required_banned";
        public const string UserNotFound = "database.user_not_found";
        public const string LinkConflict = "database.conflict";
        public const string RepeatedMigrationLinked = "repeated_migration.linked";
        public const string RepeatedMigrationDeactivated = "repeated_migration.deactivated";
        public const string Deactivated = "deactivated";
        public const string TokenStoreUnavailable = "token_store_unavailable";
        public const string OpsDisabled = "ops_disabled";
        public const string UnknownRejection = "unknown_rejection";
        public const string MalformedBody = "malformed_body";
        public const string GameServerAuthorizationFailed = "game_server.authorization_failed";
        public const string ValidationFailed = "authorization.validation_failed";
        public const string LegacyInvalidToken = "legacy_auth.invalid_token";
        private const int DetailContentLimit = 200;

        // PORTED_RVA: 0x537f68c
        public static bool IsUnexpected(string rejection)
        {
            return rejection == UnknownRejection
                || rejection == MalformedBody
                || rejection == GameServerAuthorizationFailed
                || rejection == ValidationFailed
                || rejection == LegacyInvalidToken;
        }

        // PORTED_RVA: 0x537e87c
        public static string SignInRequiredFor(string rejection)
        {
            if (rejection == RepeatedMigrationLinked)
                return SignInRequiredAlreadyBound;
            if (rejection == RepeatedMigrationDeactivated || rejection == Deactivated)
                return SignInRequiredBanned;
            return SignInRequired;
        }

        // PORTED_RVA: 0x6572650
        public static string Common<T>(ProtocolError<T> error)
        {
            if (error is ProtocolError<T>.NoResponse noResponse)
                return noResponse.Message;
            if (error is ProtocolError<T>.UnexpectedStatus unexpected)
                return string.Format("http_{0}", unexpected.StatusCode);
            if (error is ProtocolError<T>.InvalidFormat)
                return MalformedBody;
            return "unknown_protocol_error";
        }

        // PORTED_RVA: 0x65728d0
        public static string Detail<T>(ProtocolError<T> error)
        {
            if (error is ProtocolError<T>.Rejected rejected)
                return rejected.Error?.ToString() ?? UnknownRejection;
            if (error is ProtocolError<T>.InvalidFormat invalid)
                return string.Format("{0} http_{1} {2}", MalformedBody, invalid.StatusCode, Content(invalid.StatusCode, invalid.Content));
            if (error is ProtocolError<T>.UnexpectedStatus unexpected)
                return string.Format("http_{0} {1}", unexpected.StatusCode, Content(unexpected.StatusCode, unexpected.Content));
            return Common(error);
        }

        // PORTED_RVA: 0x537f788
        private static string Content(int statusCode, string content)
        {
            if (statusCode >= 200 && statusCode < 300)
                return string.Format("length={0}", content != null ? content.Length : 0);
            if (string.IsNullOrEmpty(content))
                return "content=<empty>";
            if (content.Length <= DetailContentLimit)
                return "content=" + content;
            return "content=" + content.Substring(0, DetailContentLimit) + "…";
        }
    }
}
