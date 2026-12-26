// PORTED_CLASS: Framework.Http.Context.GuestContext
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
    [JsonSerializable(typeof(GuestResponse))]
    [JsonSerializable(typeof(GuestError))]
    [JsonSourceGenerationOptions]
    public class GuestContext : JsonSerializerContext, IJsonTypeInfoResolver
    {
        private JsonTypeInfo<GuestError> _GuestError;
        private JsonTypeInfo<GuestError.DatabaseMessage> _DatabaseMessage;
        private JsonTypeInfo<GuestResponse> _GuestResponse;
        private static readonly JsonSerializerOptions s_defaultOptions;
        private static readonly JsonEncodedText PropName_message;
        private static readonly JsonEncodedText PropName_auth_token;
        private static readonly JsonEncodedText PropName_new_user;

        // PORTED_RVA: 0x88b1a34
        public JsonTypeInfo<GuestError> GuestError => _GuestError ??= (JsonTypeInfo<GuestError>)Options.GetTypeInfo(typeof(GuestError));

        // PORTED_RVA: 0x88c902c
        public JsonTypeInfo<GuestError.DatabaseMessage> DatabaseMessage => _DatabaseMessage ??= (JsonTypeInfo<GuestError.DatabaseMessage>)Options.GetTypeInfo(typeof(GuestError.DatabaseMessage));

        // PORTED_RVA: 0x88b194c
        public JsonTypeInfo<GuestResponse> GuestResponse => _GuestResponse ??= (JsonTypeInfo<GuestResponse>)Options.GetTypeInfo(typeof(GuestResponse));

        // PORTED_RVA: 0x88ca5a8
        public static GuestContext Default { get; }

        // PORTED_RVA: 0x88ca600
        protected override JsonSerializerOptions GeneratedSerializerOptions { get; } = s_defaultOptions;

        // PORTED_RVA: 0x88cab00
        static GuestContext()
        {
            s_defaultOptions = new JsonSerializerOptions
            {
                AllowOutOfOrderMetadataProperties = true,
            };
            Default = new GuestContext(new JsonSerializerOptions(s_defaultOptions));
            PropName_message = JsonEncodedText.Encode("message");
            PropName_auth_token = JsonEncodedText.Encode("auth_token");
            PropName_new_user = JsonEncodedText.Encode("new_user");
        }

        // PORTED_RVA: 0x88ca608
        public GuestContext(JsonSerializerOptions options) : base(options)
        {
        }

        // PORTED_RVA: 0x88c82e8
        private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<bool>(options, out JsonTypeInfo<bool> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c83c0
        private JsonTypeInfo<GuestError> Create_GuestError(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GuestError>(options, out JsonTypeInfo<GuestError> jsonTypeInfo))
            {
                JsonObjectInfoValues<GuestError> objectInfo = new JsonObjectInfoValues<GuestError>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = null,
                    PropertyMetadataInitializer = _ => GuestErrorPropInit(options),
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

        // PORTED_RVA: 0x88c861c
        private static JsonPropertyInfo[] GuestErrorPropInit(JsonSerializerOptions options)
        {
            return Array.Empty<JsonPropertyInfo>();
        }

        // PORTED_RVA: 0x88c8660
        private JsonTypeInfo<GuestError.Database> Create_Database(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GuestError.Database>(options, out JsonTypeInfo<GuestError.Database> jsonTypeInfo))
            {
                JsonObjectInfoValues<GuestError.Database> objectInfo = new JsonObjectInfoValues<GuestError.Database>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GuestError.Database((GuestError.DatabaseMessage)args[0]),
                    PropertyMetadataInitializer = _ => DatabasePropInit(options),
                    ConstructorParameterMetadataInitializer = DatabaseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GuestError.Database).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(GuestError.DatabaseMessage) }, null),
                    SerializeHandler = DatabaseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c8a80
        private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<GuestError.DatabaseMessage> info0 = new JsonPropertyInfoValues<GuestError.DatabaseMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GuestError.Database),
                Converter = null,
                Getter = obj => ((GuestError.Database)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(GuestError.Database).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(GuestError.DatabaseMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88c8f18
        private void DatabaseSerializeHandler(Utf8JsonWriter writer, GuestError.Database value)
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

        // PORTED_RVA: 0x88c9114
        private static JsonParameterInfoValues[] DatabaseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(GuestError.DatabaseMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88c9248
        private JsonTypeInfo<GuestError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GuestError.DatabaseMessage>(options, out JsonTypeInfo<GuestError.DatabaseMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(GuestError.DatabaseMessage), new JsonStringEnumConverter<GuestError.DatabaseMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<GuestError.DatabaseMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c9574
        private JsonTypeInfo<GuestResponse> Create_GuestResponse(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GuestResponse>(options, out JsonTypeInfo<GuestResponse> jsonTypeInfo))
            {
                JsonObjectInfoValues<GuestResponse> objectInfo = new JsonObjectInfoValues<GuestResponse>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GuestResponse((string)args[0], (bool)args[1]),
                    PropertyMetadataInitializer = _ => GuestResponsePropInit(options),
                    ConstructorParameterMetadataInitializer = GuestResponseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GuestResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(string), typeof(bool) }, null),
                    SerializeHandler = GuestResponseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c9994
        private static JsonPropertyInfo[] GuestResponsePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[2];
            JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GuestResponse),
                Converter = null,
                Getter = obj => ((GuestResponse)obj).AuthToken,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "AuthToken",
                JsonPropertyName = "auth_token",
                AttributeProviderFactory = () => typeof(GuestResponse).GetProperty("AuthToken", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            properties[0].IsGetNullable = false;
            properties[0].IsSetNullable = false;

            JsonPropertyInfoValues<bool> info1 = new JsonPropertyInfoValues<bool>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GuestResponse),
                Converter = null,
                Getter = obj => ((GuestResponse)obj).NewUser,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "NewUser",
                JsonPropertyName = "new_user",
                AttributeProviderFactory = () => typeof(GuestResponse).GetProperty("NewUser", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null),
            };
            properties[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
            properties[1].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88ca248
        private void GuestResponseSerializeHandler(Utf8JsonWriter writer, GuestResponse value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_auth_token, value.AuthToken);
            writer.WriteBoolean(PropName_new_user, value.NewUser);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88ca30c
        private static JsonParameterInfoValues[] GuestResponseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "AuthToken",
                    ParameterType = typeof(string),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
                new JsonParameterInfoValues
                {
                    Name = "NewUser",
                    ParameterType = typeof(bool),
                    Position = 1,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88ca4d0
        private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<string>(options, out JsonTypeInfo<string> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x66d372c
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

        // PORTED_RVA: 0x88ca688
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

        // PORTED_RVA: 0x88c93cc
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

        // PORTED_RVA: 0x88ca860
        public override JsonTypeInfo GetTypeInfo(Type type)
        {
            Options.TryGetTypeInfo(type, out JsonTypeInfo result);
            return result;
        }

        // PORTED_RVA: 0x88ca8a0
        JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (type == typeof(bool)) return Create_Boolean(options);
            if (type == typeof(GuestError)) return Create_GuestError(options);
            if (type == typeof(GuestError.Database)) return Create_Database(options);
            if (type == typeof(GuestError.DatabaseMessage)) return Create_DatabaseMessage(options);
            if (type == typeof(GuestResponse)) return Create_GuestResponse(options);
            if (type == typeof(string)) return Create_String(options);
            return null;
        }
    }
}
