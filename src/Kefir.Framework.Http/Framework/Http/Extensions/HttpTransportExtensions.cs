// PORTED_CLASS: Framework.Http.Extensions.HttpTransportExtensions
using System;
using System.Collections.Specialized;
using System.Net.Http;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;
using Framework.Async.Awaiter;
using Framework.Core.Either;
using Framework.Http.HttpTransport;

namespace Framework.Http.Extensions
{
    public static class HttpTransportExtensions
    {
        private static readonly (string, string)[] _jsonHeaders;

        // PORTED_RVA: 0x88b3bfc
        static HttpTransportExtensions()
        {
            _jsonHeaders = new (string, string)[] { ("Content-Type", "application/json") };
        }

        // PORTED_RVA: 0x88b1850
        public static IAwaiter<IEither<string, HttpResponse>> Send(this IHttpTransport transport, HttpMethod method, string url, string path, (string, string)[] query)
        {
            return transport.Send(method, CreateUri(url, path, query));
        }

        // PORTED_RVA: 0x66dd920
        public static IAwaiter<IEither<string, HttpResponse>> Send<TBody>(this IHttpTransport transport, HttpMethod method, string url, string path, (string, string)[] query, TBody body, JsonTypeInfo<TBody> bodyTypeInfo)
        {
            return transport.Send(method, CreateUri(url, path, query), _jsonHeaders, JsonSerializer.SerializeToUtf8Bytes(body, bodyTypeInfo));
        }

        // PORTED_RVA: 0x88b3a90
        private static Uri CreateUri(string url, string path, (string, string)[] query)
        {
            return AppendQuery(new UriBuilder(url) { Path = path }, query);
        }

        // PORTED_RVA: 0x88b3b3c
        private static Uri AppendQuery(UriBuilder builder, (string, string)[] query)
        {
            NameValueCollection nameValueCollection = System.Web.HttpUtility.ParseQueryString(builder.Query);
            for (int i = 0; i < query.Length; i++)
            {
                (string name, string value) = query[i];
                nameValueCollection.Add(name, value);
            }
            builder.Query = nameValueCollection.ToString();
            return builder.Uri;
        }
    }
}
