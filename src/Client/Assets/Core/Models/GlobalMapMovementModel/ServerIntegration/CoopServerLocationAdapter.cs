// PORTED_CLASS: Assets.Core.Models.GlobalMapMovementModel.ServerIntegration.CoopServerLocationAdapter
using System;
using Assets.Core.Any;
using Assets.Core.Extensions;
using Assets.Core.Manager;
using Client.Helpers;
using Framework.Legacy.Core.Awaiter;
using Framework.Legacy.Core.Either;
using Framework.Legacy.Core.Value;
using Models.Message.Ratings;
using Models.Unit;

namespace Assets.Core.Models.GlobalMapMovementModel.ServerIntegration
{
    public class CoopServerLocationAdapter : IServerLocationAdapter
    {
        private readonly string _mapLocationId;
        private readonly int _maxAttempts;

        // PORTED_RVA: 0x5dd16e0
        public CoopServerLocationAdapter(string mapLocationId, int maxAttempts = 15)
        {
            _mapLocationId = mapLocationId;
            _maxAttempts = maxAttempts;
        }

        // PORTED_RVA: 0x5dd171c
        public async IAwaiter<IEither<string, Unit>> EnterLocation(RequestManager requestManager)
        {
            if (requestManager?.BtlConnection?.UdpHost?.UdpUserWrapper == null)
            {
                return new Right<string, Unit>(Unit.unit);
            }

            int attempt = 0;
            while (true)
            {
                string version = Guid.NewGuid().ToString();
                var message = new ClientToUserStartRecoveryTimerForCoopScoreMessage(_mapLocationId, version);
                IEither<IValue, IValue> result = await CoopSyncHelper.SendMessage(requestManager, message, CoopSyncHelper.MessageTarget.User);
                if (result.IsRight)
                {
                    return new Right<string, Unit>(Unit.unit);
                }

                string error = result.AsLeft.AsString();
                if (attempt >= _maxAttempts)
                {
                    return new Left<string, Unit>(error);
                }

                int backoffIndex = Math.Min(attempt, Consts.ExponentialBackoff.Length - 1);
                int delayMs = Consts.EnterLocationBackoff[backoffIndex];
                attempt++;
                await AsyncExtensions.WaitForDelay(TimeSpan.FromMilliseconds(delayMs));
            }
        }
    }
}
