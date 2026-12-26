// PORTED_CLASS: Framework.Http.Context.LinkContext
using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request;

namespace Framework.Http.Context
{
    [GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
    [JsonSerializable(typeof(Credentials))]
    [JsonSerializable(typeof(LinkError))]
    [JsonSourceGenerationOptions]
    public class LinkContext : JsonSerializerContext, IJsonTypeInfoResolver
    {
        private JsonTypeInfo<LinkError> _LinkError;
        private JsonTypeInfo<LinkError.AuthorizationMessage> _AuthorizationMessage;
        private JsonTypeInfo<LinkError.DatabaseMessage> _DatabaseMessage;
        private JsonTypeInfo<Credentials> _Credentials;
        private static readonly JsonSerializerOptions s_defaultOptions;
        private static readonly JsonEncodedText PropName_message;
        private static readonly JsonEncodedText PropName_jwt;

        // PORTED_RVA: 0x88d094c
        public JsonTypeInfo<LinkError> LinkError => _LinkError ??= (JsonTypeInfo<LinkError>)Options.GetTypeInfo(typeof(LinkError));

        // PORTED_RVA: 0x88d16a0
        public JsonTypeInfo<LinkError.AuthorizationMessage> AuthorizationMessage => _AuthorizationMessage ??= (JsonTypeInfo<LinkError.AuthorizationMessage>)Options.GetTypeInfo(typeof(LinkError.AuthorizationMessage));

        // PORTED_RVA: 0x88d25b4
        public JsonTypeInfo<LinkError.DatabaseMessage> DatabaseMessage => _DatabaseMessage ??= (JsonTypeInfo<LinkError.DatabaseMessage>)Options.GetTypeInfo(typeof(LinkError.DatabaseMessage));

        // PORTED_RVA: 0x88d2954
        public JsonTypeInfo<Credentials> Credentials => _Credentials ??= (JsonTypeInfo<Credentials>)Options.GetTypeInfo(typeof(Credentials));

        // PORTED_RVA: 0x88d35cc
        public static LinkContext Default { get; }

        // PORTED_RVA: 0x88d3624
        protected override JsonSerializerOptions GeneratedSerializerOptions { get; } = s_defaultOptions;

        // PORTED_RVA: 0x88d3b98
        static LinkContext()
        {
            s_defaultOptions = new JsonSerializerOptions
            {
                AllowOutOfOrderMetadataProperties = true,
            };
            Default = new LinkContext(new JsonSerializerOptions(s_defaultOptions));
            PropName_message = JsonEncodedText.Encode("message");
            PropName_jwt = JsonEncodedText.Encode("jwt");
        }

        // PORTED_RVA: 0x88d362c
        public LinkContext(JsonSerializerOptions options) : base(options)
        {
        }

        // PORTED_RVA: 0x88d0a34
        private JsonTypeInfo<LinkError> Create_LinkError(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LinkError>(options, out JsonTypeInfo<LinkError> jsonTypeInfo))
            {
                JsonObjectInfoValues<LinkError> objectInfo = new JsonObjectInfoValues<LinkError>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = null,
                    PropertyMetadataInitializer = _ => LinkErrorPropInit(options),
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

        // PORTED_RVA: 0x88d0c90
        private static JsonPropertyInfo[] LinkErrorPropInit(JsonSerializerOptions options)
        {
            return Array.Empty<JsonPropertyInfo>();
        }

        // PORTED_RVA: 0x88d0cd4
        private JsonTypeInfo<LinkError.Authorization> Create_Authorization(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LinkError.Authorization>(options, out JsonTypeInfo<LinkError.Authorization> jsonTypeInfo))
            {
                JsonObjectInfoValues<LinkError.Authorization> objectInfo = new JsonObjectInfoValues<LinkError.Authorization>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LinkError.Authorization((LinkError.AuthorizationMessage)args[0]),
                    PropertyMetadataInitializer = _ => AuthorizationPropInit(options),
                    ConstructorParameterMetadataInitializer = AuthorizationCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LinkError.Authorization).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(LinkError.AuthorizationMessage) }, null),
                    SerializeHandler = AuthorizationSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d10f4
        private static JsonPropertyInfo[] AuthorizationPropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<LinkError.AuthorizationMessage> info0 = new JsonPropertyInfoValues<LinkError.AuthorizationMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(LinkError.Authorization),
                Converter = null,
                Getter = obj => ((LinkError.Authorization)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(LinkError.Authorization).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(LinkError.AuthorizationMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88d158c
        private void AuthorizationSerializeHandler(Utf8JsonWriter writer, LinkError.Authorization value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WritePropertyName(PropName_message);
            JsonSerializer.Serialize(writer, value.Message, AuthorizationMessage);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88d1788
        private static JsonParameterInfoValues[] AuthorizationCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(LinkError.AuthorizationMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88d18bc
        private JsonTypeInfo<LinkError.AuthorizationMessage> Create_AuthorizationMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LinkError.AuthorizationMessage>(options, out JsonTypeInfo<LinkError.AuthorizationMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(LinkError.AuthorizationMessage), new JsonStringEnumConverter<LinkError.AuthorizationMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LinkError.AuthorizationMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d1be8
        private JsonTypeInfo<LinkError.Database> Create_Database(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LinkError.Database>(options, out JsonTypeInfo<LinkError.Database> jsonTypeInfo))
            {
                JsonObjectInfoValues<LinkError.Database> objectInfo = new JsonObjectInfoValues<LinkError.Database>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LinkError.Database((LinkError.DatabaseMessage)args[0]),
                    PropertyMetadataInitializer = _ => DatabasePropInit(options),
                    ConstructorParameterMetadataInitializer = DatabaseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LinkError.Database).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(LinkError.DatabaseMessage) }, null),
                    SerializeHandler = DatabaseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d2008
        private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<LinkError.DatabaseMessage> info0 = new JsonPropertyInfoValues<LinkError.DatabaseMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(LinkError.Database),
                Converter = null,
                Getter = obj => ((LinkError.Database)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(LinkError.Database).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(LinkError.DatabaseMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88d24a0
        private void DatabaseSerializeHandler(Utf8JsonWriter writer, LinkError.Database value)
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

        // PORTED_RVA: 0x88d269c
        private static JsonParameterInfoValues[] DatabaseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(LinkError.DatabaseMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88d27d0
        private JsonTypeInfo<LinkError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LinkError.DatabaseMessage>(options, out JsonTypeInfo<LinkError.DatabaseMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(LinkError.DatabaseMessage), new JsonStringEnumConverter<LinkError.DatabaseMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LinkError.DatabaseMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d2a3c
        private JsonTypeInfo<Credentials> Create_Credentials(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<Credentials>(options, out JsonTypeInfo<Credentials> jsonTypeInfo))
            {
                JsonObjectInfoValues<Credentials> objectInfo = new JsonObjectInfoValues<Credentials>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new Credentials((string)args[0]),
                    PropertyMetadataInitializer = _ => CredentialsPropInit(options),
                    ConstructorParameterMetadataInitializer = CredentialsCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(Credentials).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(string) }, null),
                    SerializeHandler = CredentialsSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d2e5c
        private static JsonPropertyInfo[] CredentialsPropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(Credentials),
                Converter = null,
                Getter = obj => ((Credentials)obj).Jwt,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Jwt",
                JsonPropertyName = "jwt",
                AttributeProviderFactory = () => typeof(Credentials).GetProperty("Jwt", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            properties[0].IsGetNullable = false;
            properties[0].IsSetNullable = false;
            return properties;
        }

        // PORTED_RVA: 0x88d332c
        private void CredentialsSerializeHandler(Utf8JsonWriter writer, Credentials value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_jwt, value.Jwt);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88d33d4
        private static JsonParameterInfoValues[] CredentialsCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Jwt",
                    ParameterType = typeof(string),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88d34f4
        private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<string>(options, out JsonTypeInfo<string> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x672bbd0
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

        // PORTED_RVA: 0x88d36ac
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

        // PORTED_RVA: 0x88d1a40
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

        // PORTED_RVA: 0x88d3884
        public override JsonTypeInfo GetTypeInfo(Type type)
        {
            Options.TryGetTypeInfo(type, out JsonTypeInfo result);
            return result;
        }

        // PORTED_RVA: 0x88d38c4
        JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (type == typeof(LinkError)) return Create_LinkError(options);
            if (type == typeof(LinkError.Authorization)) return Create_Authorization(options);
            if (type == typeof(LinkError.AuthorizationMessage)) return Create_AuthorizationMessage(options);
            if (type == typeof(LinkError.Database)) return Create_Database(options);
            if (type == typeof(LinkError.DatabaseMessage)) return Create_DatabaseMessage(options);
            if (type == typeof(Credentials)) return Create_Credentials(options);
            if (type == typeof(string)) return Create_String(options);
            return null;
        }
    }
}
