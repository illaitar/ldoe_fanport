// PORTED_CLASS: Client.Auth.Storage.UidAuth.GpgsCloudUidAuthStore
using System;
using System.Diagnostics;
using System.Threading;
using Assets.Core.Exceptions;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Decoder;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Encoder;
using Framework.Legacy.Core.Value;
using GooglePlayGames;
using GooglePlayGames.BasicApi;
using GooglePlayGames.BasicApi.SavedGame;
using Models.Extensions;
using CoreUnit = Framework.Core.Unit.Unit;
using CoreEither = Framework.Core.Either;

namespace Client.Auth.Storage.UidAuth
{
    public class GpgsCloudUidAuthStore : IUidAuthStore
    {
        private const string _logTag = "[KeyStore] [GpgsCloudUidAuthStore]";
        private const string _fileName = "uid_auth";
        private const string _skippedNotAuthenticated = "skipped_not_authenticated";
        private const string _deleteIssuedUnconfirmed = "delete_issued_unconfirmed";
        private readonly SemaphoreSlim _semaphore = new SemaphoreSlim(1, 1);
        private readonly TimeSpan _timeout = TimeSpan.FromSeconds(15.0);
        private readonly TimeSpan _authWaitPollInterval = TimeSpan.FromSeconds(5.0);
        private readonly TimeSpan _authWaitTimeout = TimeSpan.FromSeconds(120.0);
        private readonly bool _waitForAuthentication;
        private readonly IUidAuthCloudAnalytics _analytics;

        // PORTED_RVA: 0x535f638
        public GpgsCloudUidAuthStore(IUidAuthCloudAnalytics analytics = default, bool waitForAuthentication = false)
        {
            _analytics = analytics ?? EmptyUidAuthAnalytics.Instance;
            _waitForAuthentication = waitForAuthentication;
        }

        // PORTED_RVA: 0x535f744
        public async IAwaiter<IValue> GetUidAuth()
        {
            if (!await WaitForAuthentication())
            {
                _analytics.TrackCloudGetOutcome(_skippedNotAuthenticated);
                return null;
            }

            await _semaphore.WaitAsync();
            try
            {
                return await GetUidAuthInternal();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // PORTED_RVA: 0x535f810
        public async IAwaiter<IEither<IValue, IValue>> SaveUidAuth(IValue data)
        {
            if (!await WaitForAuthentication())
            {
                _analytics.TrackCloudSaveOutcome(_skippedNotAuthenticated);
                return new Right<IValue, IValue>(new StringValue(_skippedNotAuthenticated));
            }

            await _semaphore.WaitAsync();
            try
            {
                return await SaveUidAuthInternal(data);
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // PORTED_RVA: 0x535f8f8
        public async IAwaiter<IEither<IValue, IValue>> DeleteUidAuth()
        {
            if (!await WaitForAuthentication())
            {
                _analytics.TrackCloudDeleteOutcome(_skippedNotAuthenticated);
                return new Right<IValue, IValue>(new StringValue(_skippedNotAuthenticated));
            }

            await _semaphore.WaitAsync();
            try
            {
                return await DeleteUidAuthInternal();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        // PORTED_RVA: 0x535f9c4
        private async IAwaiter<IValue> GetUidAuthInternal()
        {
            CoreEither.IEither<CoreUnit, ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>> openEither = await CreateOpenSavedGameAwaiter().WithTimeout(_timeout);
            if (openEither.IsLeft)
            {
                _analytics.TrackCloudGetOutcome("open_timeout");
                return LogTimeoutReturnNull("Open (Get)");
            }

            (SavedGameRequestStatus openStatus, ISavedGameMetadata metadata) = openEither.AsRight;
            if (openStatus != SavedGameRequestStatus.Success || metadata == null)
            {
                _analytics.TrackCloudGetOutcome(FormatStatusOutcome("open_failed", openStatus));
                return null;
            }

            CoreEither.IEither<CoreUnit, ValueTuple<SavedGameRequestStatus, byte[]>> readEither = await CreateReadSavedGameBytesAwaiter(metadata).WithTimeout(_timeout);
            if (readEither.IsLeft)
            {
                _analytics.TrackCloudGetOutcome("read_timeout");
                return LogTimeoutReturnNull("Read");
            }

            (SavedGameRequestStatus readStatus, byte[] bytes) = readEither.AsRight;
            if (readStatus != SavedGameRequestStatus.Success)
            {
                _analytics.TrackCloudGetOutcome(FormatStatusOutcome("read_failed", readStatus));
                return null;
            }

            if (bytes == null || bytes.Length == 0)
            {
                _analytics.TrackCloudGetOutcome("empty");
                return NullValue.Instance;
            }

            try
            {
                if (new EtfDecoder().TryDecode(bytes, out IValue value))
                {
                    _analytics.TrackCloudGetOutcome("success");
                    return value;
                }

                _analytics.TrackCloudGetOutcome("decode_fail");
                DeleteCorruptedUidAuth(metadata);
                return null;
            }
            catch (Exception ex)
            {
                CrashlyticsManager.LogException(new FirstCustomException("[KeyStore] [GpgsCloudUidAuthStore] Corrupted snapshot bytes: " + ex.Message, new StackTrace().ToString()));
                _analytics.TrackCloudGetOutcome("decode_fail");
                DeleteCorruptedUidAuth(metadata);
                return null;
            }
        }

        // PORTED_RVA: 0x535fa90
        private async IAwaiter<IEither<IValue, IValue>> SaveUidAuthInternal(IValue data)
        {
            CoreEither.IEither<CoreUnit, ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>> openEither = await CreateOpenSavedGameAwaiter().WithTimeout(_timeout);
            if (openEither.IsLeft)
            {
                _analytics.TrackCloudSaveOutcome("open_timeout");
                return LogTimeoutReturnLeft("Open (Save)");
            }

            (SavedGameRequestStatus openStatus, ISavedGameMetadata metadata) = openEither.AsRight;
            if (openStatus != SavedGameRequestStatus.Success || metadata == null)
            {
                string message = string.Format("{0} Open (Save) failed: {1}", _logTag, openStatus);
                _analytics.TrackCloudSaveOutcome(FormatStatusOutcome("open_failed", openStatus));
                return new Left<IValue, IValue>(new StringValue(message));
            }

            byte[] encoded = new EtfEncoder().Encode(data);
            SavedGameMetadataUpdate update = new SavedGameMetadataUpdate.Builder().WithUpdatedDescription(_fileName).Build();
            CoreEither.IEither<CoreUnit, ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>> commitEither = await CreateCommitSavedGameAwaiter(metadata, update, encoded).WithTimeout(_timeout);
            if (commitEither.IsLeft)
            {
                _analytics.TrackCloudSaveOutcome("commit_timeout");
                return LogTimeoutReturnLeft("Commit");
            }

            (SavedGameRequestStatus commitStatus, _) = commitEither.AsRight;
            if (commitStatus == SavedGameRequestStatus.Success)
            {
                _analytics.TrackCloudSaveOutcome("success");
                return ValueExtensions.Consts.EmptyRight;
            }

            string commitMessage = string.Format("{0} Commit failed: {1}", _logTag, commitStatus);
            _analytics.TrackCloudSaveOutcome(FormatStatusOutcome("commit_failed", commitStatus));
            return new Left<IValue, IValue>(new StringValue(commitMessage));
        }

        // PORTED_RVA: 0x535fb78
        private async IAwaiter<IEither<IValue, IValue>> DeleteUidAuthInternal()
        {
            CoreEither.IEither<CoreUnit, ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>> openEither = await CreateOpenSavedGameAwaiter().WithTimeout(_timeout);
            if (openEither.IsLeft)
            {
                _analytics.TrackCloudDeleteOutcome("open_timeout");
                return LogTimeoutReturnLeft("Open (Delete)");
            }

            (SavedGameRequestStatus openStatus, ISavedGameMetadata metadata) = openEither.AsRight;
            if (openStatus == SavedGameRequestStatus.Success && metadata != null)
            {
                return DeleteUidAuth(metadata);
            }

            string message = string.Format("{0} Open (Delete) failed: {1}", _logTag, openStatus);
            _analytics.TrackCloudDeleteOutcome(FormatStatusOutcome("open_failed", openStatus));
            return new Left<IValue, IValue>(new StringValue(message));
        }

        // PORTED_RVA: 0x535fc40
        private void DeleteCorruptedUidAuth(ISavedGameMetadata metadata)
        {
            try
            {
                DeleteUidAuth(metadata);
            }
            catch (Exception)
            {
                _analytics.TrackCloudDeleteOutcome("exception");
            }
        }

        // PORTED_RVA: 0x535fd0c
        private IEither<IValue, IValue> DeleteUidAuth(ISavedGameMetadata metadata)
        {
            PlayGamesPlatform.Instance.SavedGame.Delete(metadata);
            _analytics.TrackCloudDeleteOutcome(_deleteIssuedUnconfirmed);
            return new Right<IValue, IValue>(new StringValue(_deleteIssuedUnconfirmed));
        }

        // PORTED_RVA: 0x535fee4
        private IValue LogTimeoutReturnNull(string operation)
        {
            string message = "[KeyStore] [GpgsCloudUidAuthStore] " + operation + " timed out";
            CrashlyticsManager.LogException(new FirstCustomException(message, new StackTrace().ToString()));
            return null;
        }

        // PORTED_RVA: 0x5360008
        private IEither<IValue, IValue> LogTimeoutReturnLeft(string operation)
        {
            string message = "[KeyStore] [GpgsCloudUidAuthStore] " + operation + " timed out";
            CrashlyticsManager.LogException(new FirstCustomException(message, new StackTrace().ToString()));
            return ValueExtensions.Consts.Timeout;
        }

        // PORTED_RVA: 0x5360158
        private static string FormatStatusOutcome(string outcome, SavedGameRequestStatus status)
        {
            return outcome + "_" + status.ToString().ToLowerInvariant();
        }

        // PORTED_RVA: 0x5360200
        private static IAwaiter<ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>> CreateOpenSavedGameAwaiter()
        {
            Awaiter<ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>> awaiter = new Awaiter<ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>>();
            PlayGamesPlatform.Instance.SavedGame.OpenWithAutomaticConflictResolution(
                _fileName,
                DataSource.ReadCacheOrNetwork,
                ConflictResolutionStrategy.UseMostRecentlySaved,
                (status, metadata) => awaiter.Complete(new ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>(status, metadata)));
            return awaiter;
        }

        // PORTED_RVA: 0x53603b4
        private static IAwaiter<ValueTuple<SavedGameRequestStatus, byte[]>> CreateReadSavedGameBytesAwaiter(ISavedGameMetadata metadata)
        {
            Awaiter<ValueTuple<SavedGameRequestStatus, byte[]>> awaiter = new Awaiter<ValueTuple<SavedGameRequestStatus, byte[]>>();
            PlayGamesPlatform.Instance.SavedGame.ReadBinaryData(
                metadata,
                (status, data) => awaiter.Complete(new ValueTuple<SavedGameRequestStatus, byte[]>(status, data)));
            return awaiter;
        }

        // PORTED_RVA: 0x5360550
        private static IAwaiter<ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>> CreateCommitSavedGameAwaiter(ISavedGameMetadata metadata, SavedGameMetadataUpdate update, byte[] data)
        {
            Awaiter<ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>> awaiter = new Awaiter<ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>>();
            PlayGamesPlatform.Instance.SavedGame.CommitUpdate(
                metadata,
                update,
                data,
                (status, committedMetadata) => awaiter.Complete(new ValueTuple<SavedGameRequestStatus, ISavedGameMetadata>(status, committedMetadata)));
            return awaiter;
        }

        // PORTED_RVA: 0x5360734
        private static bool IsAuthenticated()
        {
            return PlayGamesPlatform.Instance != null && PlayGamesPlatform.Instance.IsAuthenticated();
        }

        // PORTED_RVA: 0x5360768
        private async IAwaiter<bool> WaitForAuthentication()
        {
            if (IsAuthenticated())
            {
                return true;
            }

            if (!_waitForAuthentication)
            {
                return false;
            }

            DateTime deadline = DateTime.UtcNow + _authWaitTimeout;
            while (DateTime.UtcNow < deadline)
            {
                await AsyncExtensions.WaitForDelay(_authWaitPollInterval);
                if (IsAuthenticated())
                {
                    return true;
                }
            }

            return false;
        }
    }
}
