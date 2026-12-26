// PORTED_CLASS: Framework.Http.Context.OpsTokenContext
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
    [JsonSerializable(typeof(OpsTokenResponse))]
    [JsonSerializable(typeof(OpsTokenError))]
    [JsonSourceGenerationOptions]
    public class OpsTokenContext : JsonSerializerContext, IJsonTypeInfoResolver
    {
        private JsonTypeInfo<OpsTokenError> _OpsTokenError;
        private JsonTypeInfo<OpsTokenError.DatabaseMessage> _DatabaseMessage;
        private JsonTypeInfo<OpsTokenError.TokenMessage> _TokenMessage;
        private JsonTypeInfo<OpsTokenResponse> _OpsTokenResponse;
        private static readonly JsonSerializerOptions s_defaultOptions;
        private static readonly JsonEncodedText PropName_message;
        private static readonly JsonEncodedText PropName_token;

        // PORTED_RVA: 0x88da2e0
        public JsonTypeInfo<OpsTokenError> OpsTokenError => _OpsTokenError ??= (JsonTypeInfo<OpsTokenError>)Options.GetTypeInfo(typeof(OpsTokenError));

        // PORTED_RVA: 0x88db034
        public JsonTypeInfo<OpsTokenError.DatabaseMessage> DatabaseMessage => _DatabaseMessage ??= (JsonTypeInfo<OpsTokenError.DatabaseMessage>)Options.GetTypeInfo(typeof(OpsTokenError.DatabaseMessage));

        // PORTED_RVA: 0x88dbf48
        public JsonTypeInfo<OpsTokenError.TokenMessage> TokenMessage => _TokenMessage ??= (JsonTypeInfo<OpsTokenError.TokenMessage>)Options.GetTypeInfo(typeof(OpsTokenError.TokenMessage));

        // PORTED_RVA: 0x88dc2e8
        public JsonTypeInfo<OpsTokenResponse> OpsTokenResponse => _OpsTokenResponse ??= (JsonTypeInfo<OpsTokenResponse>)Options.GetTypeInfo(typeof(OpsTokenResponse));

        // PORTED_RVA: 0x88dcf60
        public static OpsTokenContext Default { get; }

        // PORTED_RVA: 0x88dcfb8
        protected override JsonSerializerOptions GeneratedSerializerOptions { get; } = s_defaultOptions;

        // PORTED_RVA: 0x88dd52c
        static OpsTokenContext()
        {
            s_defaultOptions = new JsonSerializerOptions
            {
                AllowOutOfOrderMetadataProperties = true,
            };
            Default = new OpsTokenContext(new JsonSerializerOptions(s_defaultOptions));
            PropName_message = JsonEncodedText.Encode("message");
            PropName_token = JsonEncodedText.Encode("token");
        }

        // PORTED_RVA: 0x88dcfc0
        public OpsTokenContext(JsonSerializerOptions options) : base(options)
        {
        }

        // PORTED_RVA: 0x88da3c8
        private JsonTypeInfo<OpsTokenError> Create_OpsTokenError(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<OpsTokenError>(options, out JsonTypeInfo<OpsTokenError> jsonTypeInfo))
            {
                JsonObjectInfoValues<OpsTokenError> objectInfo = new JsonObjectInfoValues<OpsTokenError>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = null,
                    PropertyMetadataInitializer = _ => OpsTokenErrorPropInit(options),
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

        // PORTED_RVA: 0x88da624
        private static JsonPropertyInfo[] OpsTokenErrorPropInit(JsonSerializerOptions options)
        {
            return Array.Empty<JsonPropertyInfo>();
        }

        // PORTED_RVA: 0x88da668
        private JsonTypeInfo<OpsTokenError.Database> Create_Database(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<OpsTokenError.Database>(options, out JsonTypeInfo<OpsTokenError.Database> jsonTypeInfo))
            {
                JsonObjectInfoValues<OpsTokenError.Database> objectInfo = new JsonObjectInfoValues<OpsTokenError.Database>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new OpsTokenError.Database((OpsTokenError.DatabaseMessage)args[0]),
                    PropertyMetadataInitializer = _ => DatabasePropInit(options),
                    ConstructorParameterMetadataInitializer = DatabaseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(OpsTokenError.Database).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(OpsTokenError.DatabaseMessage) }, null),
                    SerializeHandler = DatabaseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88daa88
        private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<OpsTokenError.DatabaseMessage> info0 = new JsonPropertyInfoValues<OpsTokenError.DatabaseMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(OpsTokenError.Database),
                Converter = null,
                Getter = obj => ((OpsTokenError.Database)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(OpsTokenError.Database).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(OpsTokenError.DatabaseMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88daf20
        private void DatabaseSerializeHandler(Utf8JsonWriter writer, OpsTokenError.Database value)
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

        // PORTED_RVA: 0x88db11c
        private static JsonParameterInfoValues[] DatabaseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(OpsTokenError.DatabaseMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88db250
        private JsonTypeInfo<OpsTokenError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<OpsTokenError.DatabaseMessage>(options, out JsonTypeInfo<OpsTokenError.DatabaseMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(OpsTokenError.DatabaseMessage), new JsonStringEnumConverter<OpsTokenError.DatabaseMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<OpsTokenError.DatabaseMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88db57c
        private JsonTypeInfo<OpsTokenError.Token> Create_Token(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<OpsTokenError.Token>(options, out JsonTypeInfo<OpsTokenError.Token> jsonTypeInfo))
            {
                JsonObjectInfoValues<OpsTokenError.Token> objectInfo = new JsonObjectInfoValues<OpsTokenError.Token>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new OpsTokenError.Token((OpsTokenError.TokenMessage)args[0]),
                    PropertyMetadataInitializer = _ => TokenPropInit(options),
                    ConstructorParameterMetadataInitializer = TokenCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(OpsTokenError.Token).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(OpsTokenError.TokenMessage) }, null),
                    SerializeHandler = TokenSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88db99c
        private static JsonPropertyInfo[] TokenPropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<OpsTokenError.TokenMessage> info0 = new JsonPropertyInfoValues<OpsTokenError.TokenMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(OpsTokenError.Token),
                Converter = null,
                Getter = obj => ((OpsTokenError.Token)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(OpsTokenError.Token).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(OpsTokenError.TokenMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88dbe34
        private void TokenSerializeHandler(Utf8JsonWriter writer, OpsTokenError.Token value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WritePropertyName(PropName_message);
            JsonSerializer.Serialize(writer, value.Message, TokenMessage);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88dc030
        private static JsonParameterInfoValues[] TokenCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(OpsTokenError.TokenMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88dc164
        private JsonTypeInfo<OpsTokenError.TokenMessage> Create_TokenMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<OpsTokenError.TokenMessage>(options, out JsonTypeInfo<OpsTokenError.TokenMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(OpsTokenError.TokenMessage), new JsonStringEnumConverter<OpsTokenError.TokenMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<OpsTokenError.TokenMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88dc3d0
        private JsonTypeInfo<OpsTokenResponse> Create_OpsTokenResponse(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<OpsTokenResponse>(options, out JsonTypeInfo<OpsTokenResponse> jsonTypeInfo))
            {
                JsonObjectInfoValues<OpsTokenResponse> objectInfo = new JsonObjectInfoValues<OpsTokenResponse>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new OpsTokenResponse((string)args[0]),
                    PropertyMetadataInitializer = _ => OpsTokenResponsePropInit(options),
                    ConstructorParameterMetadataInitializer = OpsTokenResponseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(OpsTokenResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(string) }, null),
                    SerializeHandler = OpsTokenResponseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88dc7f0
        private static JsonPropertyInfo[] OpsTokenResponsePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(OpsTokenResponse),
                Converter = null,
                Getter = obj => ((OpsTokenResponse)obj).Token,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Token",
                JsonPropertyName = "token",
                AttributeProviderFactory = () => typeof(OpsTokenResponse).GetProperty("Token", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            properties[0].IsGetNullable = false;
            properties[0].IsSetNullable = false;
            return properties;
        }

        // PORTED_RVA: 0x88dccc0
        private void OpsTokenResponseSerializeHandler(Utf8JsonWriter writer, OpsTokenResponse value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_token, value.Token);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88dcd68
        private static JsonParameterInfoValues[] OpsTokenResponseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Token",
                    ParameterType = typeof(string),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88dce88
        private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<string>(options, out JsonTypeInfo<string> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x67582c8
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

        // PORTED_RVA: 0x88dd040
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

        // PORTED_RVA: 0x88db3d4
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

        // PORTED_RVA: 0x88dd218
        public override JsonTypeInfo GetTypeInfo(Type type)
        {
            Options.TryGetTypeInfo(type, out JsonTypeInfo result);
            return result;
        }

        // PORTED_RVA: 0x88dd258
        JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (type == typeof(OpsTokenError)) return Create_OpsTokenError(options);
            if (type == typeof(OpsTokenError.Database)) return Create_Database(options);
            if (type == typeof(OpsTokenError.DatabaseMessage)) return Create_DatabaseMessage(options);
            if (type == typeof(OpsTokenError.Token)) return Create_Token(options);
            if (type == typeof(OpsTokenError.TokenMessage)) return Create_TokenMessage(options);
            if (type == typeof(OpsTokenResponse)) return Create_OpsTokenResponse(options);
            if (type == typeof(string)) return Create_String(options);
            return null;
        }
    }
}
