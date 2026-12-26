// PORTED_CLASS: Framework.Http.Context.LegacyContext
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
    [JsonSerializable(typeof(LegacyResponse))]
    [JsonSerializable(typeof(LegacyError))]
    [JsonSourceGenerationOptions]
    public class LegacyContext : JsonSerializerContext, IJsonTypeInfoResolver
    {
        private JsonTypeInfo<LegacyError> _LegacyError;
        private JsonTypeInfo<LegacyError.DatabaseMessage> _DatabaseMessage;
        private JsonTypeInfo<LegacyError.LegacyAuthMessage> _LegacyAuthMessage;
        private JsonTypeInfo<LegacyError.MigratedAccount> _MigratedAccount;
        private JsonTypeInfo<LegacyResponse> _LegacyResponse;
        private static readonly JsonSerializerOptions s_defaultOptions;
        private static readonly JsonEncodedText PropName_message;
        private static readonly JsonEncodedText PropName_account;
        private static readonly JsonEncodedText PropName_auth_token;

        // PORTED_RVA: 0x88b33b4
        public JsonTypeInfo<LegacyError> LegacyError => _LegacyError ??= (JsonTypeInfo<LegacyError>)Options.GetTypeInfo(typeof(LegacyError));

        // PORTED_RVA: 0x88cc444
        public JsonTypeInfo<LegacyError.DatabaseMessage> DatabaseMessage => _DatabaseMessage ??= (JsonTypeInfo<LegacyError.DatabaseMessage>)Options.GetTypeInfo(typeof(LegacyError.DatabaseMessage));

        // PORTED_RVA: 0x88cd350
        public JsonTypeInfo<LegacyError.LegacyAuthMessage> LegacyAuthMessage => _LegacyAuthMessage ??= (JsonTypeInfo<LegacyError.LegacyAuthMessage>)Options.GetTypeInfo(typeof(LegacyError.LegacyAuthMessage));

        // PORTED_RVA: 0x88cd6f0
        public JsonTypeInfo<LegacyError.MigratedAccount> MigratedAccount => _MigratedAccount ??= (JsonTypeInfo<LegacyError.MigratedAccount>)Options.GetTypeInfo(typeof(LegacyError.MigratedAccount));

        // PORTED_RVA: 0x88b32cc
        public JsonTypeInfo<LegacyResponse> LegacyResponse => _LegacyResponse ??= (JsonTypeInfo<LegacyResponse>)Options.GetTypeInfo(typeof(LegacyResponse));

        // PORTED_RVA: 0x88cefdc
        public static LegacyContext Default { get; }

        // PORTED_RVA: 0x88cf034
        protected override JsonSerializerOptions GeneratedSerializerOptions { get; } = s_defaultOptions;

        // PORTED_RVA: 0x88cf668
        static LegacyContext()
        {
            s_defaultOptions = new JsonSerializerOptions
            {
                AllowOutOfOrderMetadataProperties = true,
            };
            Default = new LegacyContext(new JsonSerializerOptions(s_defaultOptions));
            PropName_message = JsonEncodedText.Encode("message");
            PropName_account = JsonEncodedText.Encode("account");
            PropName_auth_token = JsonEncodedText.Encode("auth_token");
        }

        // PORTED_RVA: 0x88cf03c
        public LegacyContext(JsonSerializerOptions options) : base(options)
        {
        }

        // PORTED_RVA: 0x88cb7e8
        private JsonTypeInfo<LegacyError> Create_LegacyError(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LegacyError>(options, out JsonTypeInfo<LegacyError> jsonTypeInfo))
            {
                JsonObjectInfoValues<LegacyError> objectInfo = new JsonObjectInfoValues<LegacyError>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = null,
                    PropertyMetadataInitializer = _ => LegacyErrorPropInit(options),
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

        // PORTED_RVA: 0x88cba3c
        private static JsonPropertyInfo[] LegacyErrorPropInit(JsonSerializerOptions options)
        {
            return Array.Empty<JsonPropertyInfo>();
        }

        // PORTED_RVA: 0x88cba80
        private JsonTypeInfo<LegacyError.Database> Create_Database(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LegacyError.Database>(options, out JsonTypeInfo<LegacyError.Database> jsonTypeInfo))
            {
                JsonObjectInfoValues<LegacyError.Database> objectInfo = new JsonObjectInfoValues<LegacyError.Database>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LegacyError.Database((LegacyError.DatabaseMessage)args[0]),
                    PropertyMetadataInitializer = _ => DatabasePropInit(options),
                    ConstructorParameterMetadataInitializer = DatabaseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LegacyError.Database).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(LegacyError.DatabaseMessage) }, null),
                    SerializeHandler = DatabaseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88cbe98
        private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<LegacyError.DatabaseMessage> info0 = new JsonPropertyInfoValues<LegacyError.DatabaseMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(LegacyError.Database),
                Converter = null,
                Getter = obj => ((LegacyError.Database)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(LegacyError.Database).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(LegacyError.DatabaseMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88cc330
        private void DatabaseSerializeHandler(Utf8JsonWriter writer, LegacyError.Database value)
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

        // PORTED_RVA: 0x88cc52c
        private static JsonParameterInfoValues[] DatabaseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(LegacyError.DatabaseMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88cc660
        private JsonTypeInfo<LegacyError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LegacyError.DatabaseMessage>(options, out JsonTypeInfo<LegacyError.DatabaseMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(LegacyError.DatabaseMessage), new JsonStringEnumConverter<LegacyError.DatabaseMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LegacyError.DatabaseMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88cc98c
        private JsonTypeInfo<LegacyError.LegacyAuth> Create_LegacyAuth(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LegacyError.LegacyAuth>(options, out JsonTypeInfo<LegacyError.LegacyAuth> jsonTypeInfo))
            {
                JsonObjectInfoValues<LegacyError.LegacyAuth> objectInfo = new JsonObjectInfoValues<LegacyError.LegacyAuth>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LegacyError.LegacyAuth((LegacyError.LegacyAuthMessage)args[0]),
                    PropertyMetadataInitializer = _ => LegacyAuthPropInit(options),
                    ConstructorParameterMetadataInitializer = LegacyAuthCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LegacyError.LegacyAuth).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(LegacyError.LegacyAuthMessage) }, null),
                    SerializeHandler = LegacyAuthSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88ccda4
        private static JsonPropertyInfo[] LegacyAuthPropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<LegacyError.LegacyAuthMessage> info0 = new JsonPropertyInfoValues<LegacyError.LegacyAuthMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(LegacyError.LegacyAuth),
                Converter = null,
                Getter = obj => ((LegacyError.LegacyAuth)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(LegacyError.LegacyAuth).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(LegacyError.LegacyAuthMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88cd23c
        private void LegacyAuthSerializeHandler(Utf8JsonWriter writer, LegacyError.LegacyAuth value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WritePropertyName(PropName_message);
            JsonSerializer.Serialize(writer, value.Message, LegacyAuthMessage);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88cd438
        private static JsonParameterInfoValues[] LegacyAuthCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(LegacyError.LegacyAuthMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88cd56c
        private JsonTypeInfo<LegacyError.LegacyAuthMessage> Create_LegacyAuthMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LegacyError.LegacyAuthMessage>(options, out JsonTypeInfo<LegacyError.LegacyAuthMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(LegacyError.LegacyAuthMessage), new JsonStringEnumConverter<LegacyError.LegacyAuthMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LegacyError.LegacyAuthMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88cd7d8
        private JsonTypeInfo<LegacyError.MigratedAccount> Create_MigratedAccount(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LegacyError.MigratedAccount>(options, out JsonTypeInfo<LegacyError.MigratedAccount> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(LegacyError.MigratedAccount), new JsonStringEnumConverter<LegacyError.MigratedAccount>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LegacyError.MigratedAccount>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88cd95c
        private JsonTypeInfo<LegacyError.RepeatedMigration> Create_RepeatedMigration(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LegacyError.RepeatedMigration>(options, out JsonTypeInfo<LegacyError.RepeatedMigration> jsonTypeInfo))
            {
                JsonObjectInfoValues<LegacyError.RepeatedMigration> objectInfo = new JsonObjectInfoValues<LegacyError.RepeatedMigration>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LegacyError.RepeatedMigration((LegacyError.MigratedAccount)args[0]),
                    PropertyMetadataInitializer = _ => RepeatedMigrationPropInit(options),
                    ConstructorParameterMetadataInitializer = RepeatedMigrationCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LegacyError.RepeatedMigration).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(LegacyError.MigratedAccount) }, null),
                    SerializeHandler = RepeatedMigrationSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88cdd74
        private static JsonPropertyInfo[] RepeatedMigrationPropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<LegacyError.MigratedAccount> info0 = new JsonPropertyInfoValues<LegacyError.MigratedAccount>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(LegacyError.RepeatedMigration),
                Converter = null,
                Getter = obj => ((LegacyError.RepeatedMigration)obj).Account,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Account",
                JsonPropertyName = "account",
                AttributeProviderFactory = () => typeof(LegacyError.RepeatedMigration).GetProperty("Account", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(LegacyError.MigratedAccount), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88ce20c
        private void RepeatedMigrationSerializeHandler(Utf8JsonWriter writer, LegacyError.RepeatedMigration value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WritePropertyName(PropName_account);
            JsonSerializer.Serialize(writer, value.Account, MigratedAccount);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88ce320
        private static JsonParameterInfoValues[] RepeatedMigrationCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Account",
                    ParameterType = typeof(LegacyError.MigratedAccount),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88ce454
        private JsonTypeInfo<LegacyResponse> Create_LegacyResponse(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LegacyResponse>(options, out JsonTypeInfo<LegacyResponse> jsonTypeInfo))
            {
                JsonObjectInfoValues<LegacyResponse> objectInfo = new JsonObjectInfoValues<LegacyResponse>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LegacyResponse((string)args[0]),
                    PropertyMetadataInitializer = _ => LegacyResponsePropInit(options),
                    ConstructorParameterMetadataInitializer = LegacyResponseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LegacyResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(string) }, null),
                    SerializeHandler = LegacyResponseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88ce86c
        private static JsonPropertyInfo[] LegacyResponsePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(LegacyResponse),
                Converter = null,
                Getter = obj => ((LegacyResponse)obj).AuthToken,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "AuthToken",
                JsonPropertyName = "auth_token",
                AttributeProviderFactory = () => typeof(LegacyResponse).GetProperty("AuthToken", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            properties[0].IsGetNullable = false;
            properties[0].IsSetNullable = false;
            return properties;
        }

        // PORTED_RVA: 0x88ced3c
        private void LegacyResponseSerializeHandler(Utf8JsonWriter writer, LegacyResponse value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_auth_token, value.AuthToken);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88cede4
        private static JsonParameterInfoValues[] LegacyResponseCtorParamInit()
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
            };
        }

        // PORTED_RVA: 0x88cef04
        private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<string>(options, out JsonTypeInfo<string> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x671c230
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

        // PORTED_RVA: 0x88cf0bc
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

        // PORTED_RVA: 0x88cc7e4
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

        // PORTED_RVA: 0x88cf294
        public override JsonTypeInfo GetTypeInfo(Type type)
        {
            Options.TryGetTypeInfo(type, out JsonTypeInfo result);
            return result;
        }

        // PORTED_RVA: 0x88cf2d4
        JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (type == typeof(LegacyError)) return Create_LegacyError(options);
            if (type == typeof(LegacyError.Database)) return Create_Database(options);
            if (type == typeof(LegacyError.DatabaseMessage)) return Create_DatabaseMessage(options);
            if (type == typeof(LegacyError.LegacyAuth)) return Create_LegacyAuth(options);
            if (type == typeof(LegacyError.LegacyAuthMessage)) return Create_LegacyAuthMessage(options);
            if (type == typeof(LegacyError.MigratedAccount)) return Create_MigratedAccount(options);
            if (type == typeof(LegacyError.RepeatedMigration)) return Create_RepeatedMigration(options);
            if (type == typeof(LegacyResponse)) return Create_LegacyResponse(options);
            if (type == typeof(string)) return Create_String(options);
            return null;
        }
    }
}
