// PORTED_CLASS: Framework.Http.Extensions.AwaiterExtensions
using System;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Core.Unit;
using Framework.Http.HttpTransport;
using Framework.Http.Protocol;

namespace Framework.Http.Extensions
{
    public static class AwaiterExtensions
    {
        // PORTED_RVA: 0x65aed70
        // PORTED_RVA: 0x7523bf0
        // PORTED_RVA: 0x7524390
        public static async IAwaiter<IEither<ProtocolError<TError>, TResponse>> Await<TError, TResponse>(this IAwaiter<IEither<string, HttpResponse>> awaiter, JsonTypeInfo<TResponse> responseTypeInfo, JsonTypeInfo<TError> errorTypeInfo, int errorStatusCode) where TError : class
        {
            IEither<string, HttpResponse> either = await awaiter;
            if (either.IsLeft)
            {
                return new Left<ProtocolError<TError>, TResponse>(new ProtocolError<TError>.NoResponse(either.AsLeft));
            }
            HttpResponse response = either.AsRight;
            if (response.StatusCode == 200)
            {
                if (TryDeserialize(response.Data, responseTypeInfo, out TResponse result))
                {
                    return new Right<ProtocolError<TError>, TResponse>(result);
                }
                return new Left<ProtocolError<TError>, TResponse>(new ProtocolError<TError>.InvalidFormat(200, GetString(response.Data)));
            }
            return new Left<ProtocolError<TError>, TResponse>(MapError(response.StatusCode, response.Data, errorTypeInfo, errorStatusCode));
        }

        // PORTED_RVA: 0x65aef4c
        // PORTED_RVA: 0x7524f5c
        // PORTED_RVA: 0x7525604
        public static async IAwaiter<IEither<ProtocolError<TError>, Unit>> AwaitUnit<TError>(this IAwaiter<IEither<string, HttpResponse>> awaiter, JsonTypeInfo<TError> errorTypeInfo, int errorStatusCode) where TError : class
        {
            IEither<string, HttpResponse> either = await awaiter;
            if (either.IsLeft)
            {
                return new Left<ProtocolError<TError>, Unit>(new ProtocolError<TError>.NoResponse(either.AsLeft));
            }
            HttpResponse response = either.AsRight;
            if (response.StatusCode == 204)
            {
                return new Right<ProtocolError<TError>, Unit>(Unit.unit);
            }
            return new Left<ProtocolError<TError>, Unit>(MapError(response.StatusCode, response.Data, errorTypeInfo, errorStatusCode));
        }

        // PORTED_RVA: 0x88b3a60
        private static string GetString(byte[] data)
        {
            return Encoding.UTF8.GetString(data);
        }

        // PORTED_RVA: 0x65af010
        private static ProtocolError<TError> MapError<TError>(int statusCode, byte[] data, JsonTypeInfo<TError> errorTypeInfo, int errorStatusCode) where TError : class
        {
            if (statusCode != errorStatusCode)
            {
                return new ProtocolError<TError>.UnexpectedStatus(statusCode, GetString(data));
            }
            if (TryDeserialize(data, errorTypeInfo, out TError result))
            {
                return new ProtocolError<TError>.Rejected(result);
            }
            return new ProtocolError<TError>.InvalidFormat(statusCode, GetString(data));
        }

        // PORTED_RVA: 0x65af160
        private static bool TryDeserialize<T>(byte[] data, JsonTypeInfo<T> jsonTypeInfo, out T result)
        {
            try
            {
                result = JsonSerializer.Deserialize(data, jsonTypeInfo);
                return true;
            }
            catch (JsonException)
            {
                result = default;
                return false;
            }
            catch (NotSupportedException)
            {
                result = default;
                return false;
            }
        }
    }
}
