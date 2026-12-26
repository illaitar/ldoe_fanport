// PORTED_CLASS: Framework.Http.Context.ForwardTokenContext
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
    [JsonSerializable(typeof(ForwardTokenResponse))]
    [JsonSerializable(typeof(ForwardTokenError))]
    [JsonSourceGenerationOptions]
    public class ForwardTokenContext : JsonSerializerContext, IJsonTypeInfoResolver
    {
        private JsonTypeInfo<ForwardTokenError> _ForwardTokenError;
        private JsonTypeInfo<ForwardTokenError.DatabaseMessage> _DatabaseMessage;
        private JsonTypeInfo<ForwardTokenError.TokenMessage> _TokenMessage;
        private JsonTypeInfo<ForwardTokenResponse> _ForwardTokenResponse;
        private static readonly JsonSerializerOptions s_defaultOptions;
        private static readonly JsonEncodedText PropName_message;
        private static readonly JsonEncodedText PropName_token;

        // PORTED_RVA: 0x88b2c54
        public JsonTypeInfo<ForwardTokenError> ForwardTokenError => _ForwardTokenError ??= (JsonTypeInfo<ForwardTokenError>)Options.GetTypeInfo(typeof(ForwardTokenError));

        // PORTED_RVA: 0x88bbfbc
        public JsonTypeInfo<ForwardTokenError.DatabaseMessage> DatabaseMessage => _DatabaseMessage ??= (JsonTypeInfo<ForwardTokenError.DatabaseMessage>)Options.GetTypeInfo(typeof(ForwardTokenError.DatabaseMessage));

        // PORTED_RVA: 0x88bced0
        public JsonTypeInfo<ForwardTokenError.TokenMessage> TokenMessage => _TokenMessage ??= (JsonTypeInfo<ForwardTokenError.TokenMessage>)Options.GetTypeInfo(typeof(ForwardTokenError.TokenMessage));

        // PORTED_RVA: 0x88b2b6c
        public JsonTypeInfo<ForwardTokenResponse> ForwardTokenResponse => _ForwardTokenResponse ??= (JsonTypeInfo<ForwardTokenResponse>)Options.GetTypeInfo(typeof(ForwardTokenResponse));

        // PORTED_RVA: 0x88bde00
        public static ForwardTokenContext Default { get; }

        // PORTED_RVA: 0x88bde58
        protected override JsonSerializerOptions GeneratedSerializerOptions { get; } = s_defaultOptions;

        // PORTED_RVA: 0x88be3cc
        static ForwardTokenContext()
        {
            s_defaultOptions = new JsonSerializerOptions
            {
                AllowOutOfOrderMetadataProperties = true,
            };
            Default = new ForwardTokenContext(new JsonSerializerOptions(s_defaultOptions));
            PropName_message = JsonEncodedText.Encode("message");
            PropName_token = JsonEncodedText.Encode("token");
        }

        // PORTED_RVA: 0x88bde60
        public ForwardTokenContext(JsonSerializerOptions options) : base(options)
        {
        }

        // PORTED_RVA: 0x88bb350
        private JsonTypeInfo<ForwardTokenError> Create_ForwardTokenError(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<ForwardTokenError>(options, out JsonTypeInfo<ForwardTokenError> jsonTypeInfo))
            {
                JsonObjectInfoValues<ForwardTokenError> objectInfo = new JsonObjectInfoValues<ForwardTokenError>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = null,
                    PropertyMetadataInitializer = _ => ForwardTokenErrorPropInit(options),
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

        // PORTED_RVA: 0x88bb5ac
        private static JsonPropertyInfo[] ForwardTokenErrorPropInit(JsonSerializerOptions options)
        {
            return Array.Empty<JsonPropertyInfo>();
        }

        // PORTED_RVA: 0x88bb5f0
        private JsonTypeInfo<ForwardTokenError.Database> Create_Database(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<ForwardTokenError.Database>(options, out JsonTypeInfo<ForwardTokenError.Database> jsonTypeInfo))
            {
                JsonObjectInfoValues<ForwardTokenError.Database> objectInfo = new JsonObjectInfoValues<ForwardTokenError.Database>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new ForwardTokenError.Database((ForwardTokenError.DatabaseMessage)args[0]),
                    PropertyMetadataInitializer = _ => DatabasePropInit(options),
                    ConstructorParameterMetadataInitializer = DatabaseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(ForwardTokenError.Database).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(ForwardTokenError.DatabaseMessage) }, null),
                    SerializeHandler = DatabaseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88bba10
        private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<ForwardTokenError.DatabaseMessage> info0 = new JsonPropertyInfoValues<ForwardTokenError.DatabaseMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(ForwardTokenError.Database),
                Converter = null,
                Getter = obj => ((ForwardTokenError.Database)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(ForwardTokenError.Database).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(ForwardTokenError.DatabaseMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88bbea8
        private void DatabaseSerializeHandler(Utf8JsonWriter writer, ForwardTokenError.Database value)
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

        // PORTED_RVA: 0x88bc0a4
        private static JsonParameterInfoValues[] DatabaseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(ForwardTokenError.DatabaseMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88bc1d8
        private JsonTypeInfo<ForwardTokenError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<ForwardTokenError.DatabaseMessage>(options, out JsonTypeInfo<ForwardTokenError.DatabaseMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(ForwardTokenError.DatabaseMessage), new JsonStringEnumConverter<ForwardTokenError.DatabaseMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ForwardTokenError.DatabaseMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88bc504
        private JsonTypeInfo<ForwardTokenError.Token> Create_Token(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<ForwardTokenError.Token>(options, out JsonTypeInfo<ForwardTokenError.Token> jsonTypeInfo))
            {
                JsonObjectInfoValues<ForwardTokenError.Token> objectInfo = new JsonObjectInfoValues<ForwardTokenError.Token>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new ForwardTokenError.Token((ForwardTokenError.TokenMessage)args[0]),
                    PropertyMetadataInitializer = _ => TokenPropInit(options),
                    ConstructorParameterMetadataInitializer = TokenCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(ForwardTokenError.Token).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(ForwardTokenError.TokenMessage) }, null),
                    SerializeHandler = TokenSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88bc924
        private static JsonPropertyInfo[] TokenPropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<ForwardTokenError.TokenMessage> info0 = new JsonPropertyInfoValues<ForwardTokenError.TokenMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(ForwardTokenError.Token),
                Converter = null,
                Getter = obj => ((ForwardTokenError.Token)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(ForwardTokenError.Token).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(ForwardTokenError.TokenMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88bcdbc
        private void TokenSerializeHandler(Utf8JsonWriter writer, ForwardTokenError.Token value)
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

        // PORTED_RVA: 0x88bcfb8
        private static JsonParameterInfoValues[] TokenCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(ForwardTokenError.TokenMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88bd0ec
        private JsonTypeInfo<ForwardTokenError.TokenMessage> Create_TokenMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<ForwardTokenError.TokenMessage>(options, out JsonTypeInfo<ForwardTokenError.TokenMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(ForwardTokenError.TokenMessage), new JsonStringEnumConverter<ForwardTokenError.TokenMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ForwardTokenError.TokenMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88bd270
        private JsonTypeInfo<ForwardTokenResponse> Create_ForwardTokenResponse(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<ForwardTokenResponse>(options, out JsonTypeInfo<ForwardTokenResponse> jsonTypeInfo))
            {
                JsonObjectInfoValues<ForwardTokenResponse> objectInfo = new JsonObjectInfoValues<ForwardTokenResponse>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new ForwardTokenResponse((string)args[0]),
                    PropertyMetadataInitializer = _ => ForwardTokenResponsePropInit(options),
                    ConstructorParameterMetadataInitializer = ForwardTokenResponseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(ForwardTokenResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(string) }, null),
                    SerializeHandler = ForwardTokenResponseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88bd690
        private static JsonPropertyInfo[] ForwardTokenResponsePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(ForwardTokenResponse),
                Converter = null,
                Getter = obj => ((ForwardTokenResponse)obj).Token,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Token",
                JsonPropertyName = "token",
                AttributeProviderFactory = () => typeof(ForwardTokenResponse).GetProperty("Token", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            properties[0].IsGetNullable = false;
            properties[0].IsSetNullable = false;
            return properties;
        }

        // PORTED_RVA: 0x88bdb60
        private void ForwardTokenResponseSerializeHandler(Utf8JsonWriter writer, ForwardTokenResponse value)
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

        // PORTED_RVA: 0x88bdc08
        private static JsonParameterInfoValues[] ForwardTokenResponseCtorParamInit()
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

        // PORTED_RVA: 0x88bdd28
        private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<string>(options, out JsonTypeInfo<string> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x66cab60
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

        // PORTED_RVA: 0x88bdee0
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

        // PORTED_RVA: 0x88bc35c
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

        // PORTED_RVA: 0x88be0b8
        public override JsonTypeInfo GetTypeInfo(Type type)
        {
            Options.TryGetTypeInfo(type, out JsonTypeInfo result);
            return result;
        }

        // PORTED_RVA: 0x88be0f8
        JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (type == typeof(ForwardTokenError)) return Create_ForwardTokenError(options);
            if (type == typeof(ForwardTokenError.Database)) return Create_Database(options);
            if (type == typeof(ForwardTokenError.DatabaseMessage)) return Create_DatabaseMessage(options);
            if (type == typeof(ForwardTokenError.Token)) return Create_Token(options);
            if (type == typeof(ForwardTokenError.TokenMessage)) return Create_TokenMessage(options);
            if (type == typeof(ForwardTokenResponse)) return Create_ForwardTokenResponse(options);
            if (type == typeof(string)) return Create_String(options);
            return null;
        }
    }
}
