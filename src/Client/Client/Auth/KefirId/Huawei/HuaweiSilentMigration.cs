// PORTED_CLASS: Client.Auth.KefirId.Huawei.HuaweiSilentMigration
using System;
using System.Diagnostics;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Client.Auth.Session;
using Client.Manager.BigQuery;
using Framework.Async.Awaiter;
using Framework.Core.Unit;

namespace Client.Auth.KefirId.Huawei
{
    public sealed class HuaweiSilentMigration
    {
        private enum RejectionOutcome
        {
            BindingConflict = 0,
            MigrationDone = 1,
            AccountNotFound = 2,
            Unauthorized = 3,
            MissingJwt = 4,
            Unrecognized = 5,
        }

        private readonly IHuaweiSignInSdk _sdk;
        private readonly IHuaweiTokenClient _tokenClient;
        private readonly IGameSessionManager _gameSessionManager;
        private readonly IHuaweiMigrationMarkers _markers;
        private readonly ICrashlyticsLogger _crashlytics;
        private readonly IBigQueryLogger _bigQueryLogger;
        private const int MaxLoggedBodyLength = 200;
        private const string BindingConflictSlug = "HUAWEI_BINDING_CONFLICT";
        private const string AppMigratedSlug = "HUAWEI_APP_MIGRATED";
        private const string ForwardTokenAccountNotFoundSlug = "FORWARD_TOKEN_ACCOUNT_NOT_FOUND";

        // PORTED_RVA: 0x539a24c
        public HuaweiSilentMigration(
            IHuaweiSignInSdk sdk,
            IHuaweiTokenClient tokenClient,
            IGameSessionManager gameSessionManager,
            IHuaweiMigrationMarkers markers,
            ICrashlyticsLogger crashlytics,
            IBigQueryLogger bigQueryLogger)
        {
            _sdk = sdk;
            _tokenClient = tokenClient;
            _gameSessionManager = gameSessionManager;
            _markers = markers;
            _crashlytics = crashlytics;
            _bigQueryLogger = bigQueryLogger;
        }

        // PORTED_RVA: 0x539a2f0
        // PORTED_RVA: 0x539cbe0
        // PORTED_RVA: 0x539d054
        public async IAwaiter<Unit> Run()
        {
            try
            {
                await Migrate();
            }
            catch (Exception ex)
            {
                LogException(
                    "silent_migration_unexpected",
                    string.Format("[HUAWEI_MIGRATION] Unexpected exception {0}, skip migration\n{1}", ex.Message, ex),
                    ex);
            }
            return Unit.unit;
        }

        // PORTED_RVA: 0x539a3b8
        // PORTED_RVA: 0x539b448
        // PORTED_RVA: 0x539c434
        private async IAwaiter<Unit> Migrate()
        {
            var silentSignInResult = await _sdk.SilentSignIn();
            if (silentSignInResult.IsLeft)
            {
                ReportSignInFailure(silentSignInResult.AsLeft);
                return Unit.unit;
            }

            HuaweiCredential credential = silentSignInResult.AsRight;
            if (string.IsNullOrEmpty(credential.UnionId))
            {
                LogError(
                    "empty_union_id",
                    1,
                    string.Empty,
                    "[HUAWEI_MIGRATION] Silent sign-in succeeded with empty union id, skip migration");
                return Unit.unit;
            }

            if (_markers.IsMigrated(credential.UnionId))
            {
                LogDebug("[HUAWEI_MIGRATION] Already migrated, skip migration");
                return Unit.unit;
            }

            if (!_gameSessionManager.CurrentSession.IsActive)
            {
                LogError(
                    "session_not_active",
                    1,
                    string.Empty,
                    "[HUAWEI_MIGRATION] Session is not active, skip migration");
                return Unit.unit;
            }

            var loginResult = await _tokenClient.LoginHuaweiSdk(credential);
            if (!loginResult.IsRight)
            {
                SignInFailure failure = loginResult.AsLeft;
                if (failure is SignInFailure.Rejected rejected)
                {
                    RejectionOutcome outcome = Classify(rejected);
                    if (outcome == RejectionOutcome.BindingConflict ||
                        outcome == RejectionOutcome.MigrationDone ||
                        outcome == RejectionOutcome.AccountNotFound)
                    {
                        _markers.MarkMigrated(credential.UnionId);
                    }
                    ReportRejection(outcome, rejected);
                }
                else
                {
                    ReportRequestFailure(failure);
                }
                return Unit.unit;
            }

            _markers.MarkMigrated(credential.UnionId);
            string sub = JwtClaims.TryGetSubject(loginResult.AsRight, out string subject) ? subject : string.Empty;
            LogInfo("migration_success", 1, sub, "[HUAWEI_MIGRATION] Migration successful, sub=" + sub);
            await NotifyKefirIdMismatch(sub);
            return Unit.unit;
        }

        // PORTED_RVA: 0x539a484
        private void ReportRequestFailure(SignInFailure failure)
        {
            string message = string.Format(
                "[HUAWEI_MIGRATION] Request failed (transport, 5xx or GHK forward token), error={0}, a retry on next launch is implied; skip migration",
                failure);
            if (failure is SignInFailure.NetworkError netErr && netErr.StatusCode.HasValue)
            {
                LogError("kefir_id_backend_error", netErr.StatusCode.Value, netErr.Message.Truncate(MaxLoggedBodyLength), message);
                return;
            }
            LogError("token_client_request_fail", 1, DescribeRequestFailure(failure).Truncate(MaxLoggedBodyLength), message);
        }

        // PORTED_RVA: 0x539a7f8
        private static string DescribeRequestFailure(SignInFailure failure)
        {
            switch (failure)
            {
                case SignInFailure.NetworkError ne:
                    return ne.Message;
                case SignInFailure.SdkError se:
                    return se.Message;
                case SignInFailure.NotSupported ns:
                    return ns.Message;
                case SignInFailure.InvalidRedirect ir:
                    return ir.Message;
                default:
                    return string.Empty;
            }
        }

        // PORTED_RVA: 0x539a8c8
        private void ReportSignInFailure(HuaweiSignInFailure failure)
        {
            if (IsTolerable(failure))
            {
                LogError(
                    "sdk_tolerable_error",
                    failure.ErrorCode,
                    failure.Message.Truncate(MaxLoggedBodyLength),
                    string.Format("[HUAWEI_MIGRATION] SilentSignIn tolerable error {0}, message {1}, kind {2}, skip migration", failure.ErrorCode, failure.Message, failure.Kind));
            }
            else
            {
                LogError(
                    "sdk_error",
                    failure.ErrorCode,
                    failure.Message.Truncate(MaxLoggedBodyLength),
                    string.Format("[HUAWEI_MIGRATION] SilentSignIn error {0}, message {1}, kind {2}, skip migration", failure.ErrorCode, failure.Message, failure.Kind));
            }
        }

        // PORTED_RVA: 0x539aac4
        private static bool IsTolerable(HuaweiSignInFailure failure)
        {
            return failure.Kind == HuaweiSignInFailureKind.Cancelled ||
                   failure.Kind == HuaweiSignInFailureKind.Network ||
                   failure.ErrorCode.ToHuaweiAccountResponseCode().IsAccountStateError();
        }

        // PORTED_RVA: 0x539aaec
        private static RejectionOutcome Classify(SignInFailure.Rejected rejected)
        {
            KefirIdError.TryParse(rejected, out KefirIdError error);
            if (rejected.StatusCode == 409 || HasSlug(rejected, error, BindingConflictSlug))
                return RejectionOutcome.BindingConflict;
            if (error?.KefirIdCode == KefirIdError.UserDoesNotExist || HasSlug(rejected, error, AppMigratedSlug))
                return RejectionOutcome.MigrationDone;
            if (HasSlug(rejected, error, ForwardTokenAccountNotFoundSlug))
                return RejectionOutcome.AccountNotFound;
            if (rejected.StatusCode == 200)
                return RejectionOutcome.MissingJwt;
            if (rejected.StatusCode == 401)
                return RejectionOutcome.Unauthorized;
            return RejectionOutcome.Unrecognized;
        }

        // PORTED_RVA: 0x539ac64
        private static bool HasSlug(SignInFailure.Rejected rejected, KefirIdError error, string slug)
        {
            string haystack = error != null ? error.Slug : (rejected.Message ?? string.Empty);
            return haystack.IndexOf(slug, StringComparison.Ordinal) >= 0;
        }

        // PORTED_RVA: 0x539acd0
        private void ReportRejection(RejectionOutcome outcome, SignInFailure.Rejected rejected)
        {
            string body = rejected.Message.Truncate(MaxLoggedBodyLength);
            string details = string.Format("status={0}, body={1}", rejected.StatusCode, body);
            switch (outcome)
            {
                case RejectionOutcome.BindingConflict:
                    LogError("binding_conflict", rejected.StatusCode, body, "[HUAWEI_MIGRATION] Binding conflict, " + details + ", skip migration");
                    break;
                case RejectionOutcome.MigrationDone:
                    LogInfo("implied_migration_done", rejected.StatusCode, body, "[HUAWEI_MIGRATION] Response implied migration done, " + details + ", skip migration");
                    break;
                case RejectionOutcome.AccountNotFound:
                    LogError("forward_token_account_not_found", rejected.StatusCode, body, "[HUAWEI_MIGRATION] Forward token account not found, " + details + ", skip migration");
                    break;
                case RejectionOutcome.Unauthorized:
                    LogError("unauthorized", rejected.StatusCode, body, "[HUAWEI_MIGRATION] Kefir ID rejected credentials, " + details + ", skip migration");
                    break;
                case RejectionOutcome.MissingJwt:
                    LogError("missing_jwt", rejected.StatusCode, body, "[HUAWEI_MIGRATION] Kefir ID responded without jwt, " + details + ", skip migration");
                    break;
                default:
                    LogError("unrecognized_response", rejected.StatusCode, body, "[HUAWEI_MIGRATION] Unrecognized Kefir ID response, " + details + ", skip migration");
                    break;
            }
        }

        // PORTED_RVA: 0x539b07c
        // PORTED_RVA: 0x539c48c
        // PORTED_RVA: 0x539cb88
        private async IAwaiter<Unit> NotifyKefirIdMismatch(string sub)
        {
            if (string.IsNullOrEmpty(sub))
                return Unit.unit;

            var linkedResult = await _gameSessionManager.GetLinkedKefirId();
            if (linkedResult.IsLeft)
                return Unit.unit;

            if (!string.IsNullOrEmpty(linkedResult.AsRight) && linkedResult.AsRight != sub)
            {
                LogError(
                    "kefir_id_mismatch",
                    1,
                    linkedResult.AsRight + "_" + sub,
                    "[HUAWEI_MIGRATION] Linked kefir id " + linkedResult.AsRight + " mismatch with returned jwt sub " + sub);
            }
            return Unit.unit;
        }

        // PORTED_RVA: 0x539b164
        private void LogDebug(string message)
        {
            _crashlytics.Log(message);
        }

        // PORTED_RVA: 0x539af68
        private void LogInfo(string label, int value, string subLabel, string message)
        {
            LogDebug(message);
            _bigQueryLogger.Log(HuaweiMigrationBqConsts.Category, "info", label, value, subLabel, null);
        }

        // PORTED_RVA: 0x539a5c8
        private void LogError(string label, int value, string subLabel, string message)
        {
            _crashlytics.LogException(new FirstCustomException("HuaweiMigration_" + label, message, new StackTrace().ToString()));
            _bigQueryLogger.Log(HuaweiMigrationBqConsts.Category, "error", label, value, subLabel, null);
        }

        // PORTED_RVA: 0x539b20c
        private void LogException(string label, string message, Exception exception)
        {
            string stackTrace = exception.StackTrace ?? new StackTrace().ToString();
            _crashlytics.LogException(new FirstCustomException("HuaweiMigration_" + label, message, stackTrace));
            _bigQueryLogger.LogException(HuaweiMigrationBqConsts.Category, "error", label, exception);
        }
    }
}
