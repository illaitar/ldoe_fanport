// PORTED_CLASS: Framework.Http.Context.GetLinkContext
using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Response;

namespace Framework.Http.Context
{
    [GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
    [JsonSerializable(typeof(LinkResponse))]
    [JsonSerializable(typeof(GetLinkError))]
    [JsonSourceGenerationOptions]
    public class GetLinkContext : JsonSerializerContext, IJsonTypeInfoResolver
    {
        private JsonTypeInfo<GetLinkError> _GetLinkError;
        private JsonTypeInfo<GetLinkError.DatabaseMessage> _DatabaseMessage;
        private JsonTypeInfo<LinkResponse> _LinkResponse;
        private static readonly JsonSerializerOptions s_defaultOptions;
        private static readonly JsonEncodedText PropName_message;
        private static readonly JsonEncodedText PropName_kefir_id;

        // PORTED_RVA: 0x88b2574
        public JsonTypeInfo<GetLinkError> GetLinkError => _GetLinkError ??= (JsonTypeInfo<GetLinkError>)Options.GetTypeInfo(typeof(GetLinkError));

        // PORTED_RVA: 0x88c62d8
        public JsonTypeInfo<GetLinkError.DatabaseMessage> DatabaseMessage => _DatabaseMessage ??= (JsonTypeInfo<GetLinkError.DatabaseMessage>)Options.GetTypeInfo(typeof(GetLinkError.DatabaseMessage));

        // PORTED_RVA: 0x88b248c
        public JsonTypeInfo<LinkResponse> LinkResponse => _LinkResponse ??= (JsonTypeInfo<LinkResponse>)Options.GetTypeInfo(typeof(LinkResponse));

        // PORTED_RVA: 0x88c73b0
        public static GetLinkContext Default { get; }

        // PORTED_RVA: 0x88c7408
        protected override JsonSerializerOptions GeneratedSerializerOptions { get; } = s_defaultOptions;

        // PORTED_RVA: 0x88c78bc
        static GetLinkContext()
        {
            s_defaultOptions = new JsonSerializerOptions
            {
                AllowOutOfOrderMetadataProperties = true,
            };
            Default = new GetLinkContext(new JsonSerializerOptions(s_defaultOptions));
            PropName_message = JsonEncodedText.Encode("message");
            PropName_kefir_id = JsonEncodedText.Encode("kefir_id");
        }

        // PORTED_RVA: 0x88c7410
        public GetLinkContext(JsonSerializerOptions options) : base(options)
        {
        }

        // PORTED_RVA: 0x88c566c
        private JsonTypeInfo<GetLinkError> Create_GetLinkError(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GetLinkError>(options, out JsonTypeInfo<GetLinkError> jsonTypeInfo))
            {
                JsonObjectInfoValues<GetLinkError> objectInfo = new JsonObjectInfoValues<GetLinkError>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = null,
                    PropertyMetadataInitializer = _ => GetLinkErrorPropInit(options),
                    ConstructorParameterMetadataInitializer = null,
                    ConstructorAttributeProviderFactory = null,
                    SerializeHandler = null,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c58c8
        private static JsonPropertyInfo[] GetLinkErrorPropInit(JsonSerializerOptions options)
        {
            return Array.Empty<JsonPropertyInfo>();
        }

        // PORTED_RVA: 0x88c590c
        private JsonTypeInfo<GetLinkError.Database> Create_Database(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GetLinkError.Database>(options, out JsonTypeInfo<GetLinkError.Database> jsonTypeInfo))
            {
                JsonObjectInfoValues<GetLinkError.Database> objectInfo = new JsonObjectInfoValues<GetLinkError.Database>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GetLinkError.Database((GetLinkError.DatabaseMessage)args[0]),
                    PropertyMetadataInitializer = _ => DatabasePropInit(options),
                    ConstructorParameterMetadataInitializer = DatabaseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GetLinkError.Database).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(GetLinkError.DatabaseMessage) }, null),
                    SerializeHandler = DatabaseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c5d2c
        private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<GetLinkError.DatabaseMessage> info0 = new JsonPropertyInfoValues<GetLinkError.DatabaseMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GetLinkError.Database),
                Converter = null,
                Getter = obj => ((GetLinkError.Database)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(GetLinkError.Database).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(GetLinkError.DatabaseMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88c61c4
        private void DatabaseSerializeHandler(Utf8JsonWriter writer, GetLinkError.Database value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WritePropertyName(PropName_message);
            JsonSerializer.Serialize(writer, value.Message, DatabaseMessage);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88c63c0
        private static JsonParameterInfoValues[] DatabaseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(GetLinkError.DatabaseMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88c64f4
        private JsonTypeInfo<GetLinkError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GetLinkError.DatabaseMessage>(options, out JsonTypeInfo<GetLinkError.DatabaseMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(GetLinkError.DatabaseMessage), new JsonStringEnumConverter<GetLinkError.DatabaseMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<GetLinkError.DatabaseMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c6820
        private JsonTypeInfo<LinkResponse> Create_LinkResponse(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LinkResponse>(options, out JsonTypeInfo<LinkResponse> jsonTypeInfo))
            {
                JsonObjectInfoValues<LinkResponse> objectInfo = new JsonObjectInfoValues<LinkResponse>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LinkResponse((string)args[0]),
                    PropertyMetadataInitializer = _ => LinkResponsePropInit(options),
                    ConstructorParameterMetadataInitializer = LinkResponseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LinkResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(string) }, null),
                    SerializeHandler = LinkResponseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c6c40
        private static JsonPropertyInfo[] LinkResponsePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(LinkResponse),
                Converter = null,
                Getter = obj => ((LinkResponse)obj).KefirId,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "KefirId",
                JsonPropertyName = "kefir_id",
                AttributeProviderFactory = () => typeof(LinkResponse).GetProperty("KefirId", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            properties[0].IsGetNullable = false;
            properties[0].IsSetNullable = false;
            return properties;
        }

        // PORTED_RVA: 0x88c7110
        private void LinkResponseSerializeHandler(Utf8JsonWriter writer, LinkResponse value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_kefir_id, value.KefirId);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88c71b8
        private static JsonParameterInfoValues[] LinkResponseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "KefirId",
                    ParameterType = typeof(string),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88c72d8
        private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<string>(options, out JsonTypeInfo<string> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x66d029c
        private static bool TryGetTypeInfoForRuntimeCustomConverter<TJsonMetadataType>(JsonSerializerOptions options, out JsonTypeInfo<TJsonMetadataType> jsonTypeInfo)
        {
            JsonConverter converter = GetRuntimeConverterForType(typeof(TJsonMetadataType), options);
            if (converter != null)
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<TJsonMetadataType>(options, converter);
                return true;
            }
            jsonTypeInfo = null;
            return false;
        }

        // PORTED_RVA: 0x88c7490
        private static JsonConverter GetRuntimeConverterForType(Type type, JsonSerializerOptions options)
        {
            for (int i = 0; i < options.Converters.Count; i++)
            {
                JsonConverter converter = options.Converters[i];
                if (converter != null && converter.CanConvert(type))
                {
                    return ExpandConverter(type, converter, options, validateCanConvert: false);
                }
            }
            return null;
        }

        // PORTED_RVA: 0x88c6678
        private static JsonConverter ExpandConverter(Type type, JsonConverter converter, JsonSerializerOptions options, bool validateCanConvert = true)
        {
            if (validateCanConvert && !converter.CanConvert(type))
            {
                throw new InvalidOperationException(string.Format("The converter '{0}' is not compatible with the type '{1}'.", converter.GetType(), type));
            }
            if (converter is JsonConverterFactory factory)
            {
                converter = factory.CreateConverter(type, options);
                if (converter == null || converter is JsonConverterFactory)
                {
                    throw new InvalidOperationException(string.Format("The converter '{0}' cannot return null or a JsonConverterFactory instance.", factory.GetType()));
                }
            }
            return converter;
        }

        // PORTED_RVA: 0x88c7668
        public override JsonTypeInfo GetTypeInfo(Type type)
        {
            Options.TryGetTypeInfo(type, out JsonTypeInfo result);
            return result;
        }

        // PORTED_RVA: 0x88c76a8
        JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (type == typeof(GetLinkError)) return Create_GetLinkError(options);
            if (type == typeof(GetLinkError.Database)) return Create_Database(options);
            if (type == typeof(GetLinkError.DatabaseMessage)) return Create_DatabaseMessage(options);
            if (type == typeof(LinkResponse)) return Create_LinkResponse(options);
            if (type == typeof(string)) return Create_String(options);
            return null;
        }
    }
}
