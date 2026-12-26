// PORTED_CLASS: Framework.Http.Context.GameContext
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
    [JsonSerializable(typeof(GameResponse))]
    [JsonSerializable(typeof(GameError))]
    [JsonSourceGenerationOptions]
    public class GameContext : JsonSerializerContext, IJsonTypeInfoResolver
    {
        private JsonTypeInfo<GameError> _GameError;
        private JsonTypeInfo<GameError.DatabaseMessage> _DatabaseMessage;
        private JsonTypeInfo<GameError.GameServerMessage> _GameServerMessage;
        private JsonTypeInfo<GameResponse> _GameResponse;
        private static readonly JsonSerializerOptions s_defaultOptions;
        private static readonly JsonEncodedText PropName_message;
        private static readonly JsonEncodedText PropName_reason;
        private static readonly JsonEncodedText PropName_uid;
        private static readonly JsonEncodedText PropName_token;
        private static readonly JsonEncodedText PropName_host;
        private static readonly JsonEncodedText PropName_port;

        // PORTED_RVA: 0x88b2138
        public JsonTypeInfo<GameError> GameError => _GameError ??= (JsonTypeInfo<GameError>)Options.GetTypeInfo(typeof(GameError));

        // PORTED_RVA: 0x88bfe78
        public JsonTypeInfo<GameError.DatabaseMessage> DatabaseMessage => _DatabaseMessage ??= (JsonTypeInfo<GameError.DatabaseMessage>)Options.GetTypeInfo(typeof(GameError.DatabaseMessage));

        // PORTED_RVA: 0x88c180c
        public JsonTypeInfo<GameError.GameServerMessage> GameServerMessage => _GameServerMessage ??= (JsonTypeInfo<GameError.GameServerMessage>)Options.GetTypeInfo(typeof(GameError.GameServerMessage));

        // PORTED_RVA: 0x88b2050
        public JsonTypeInfo<GameResponse> GameResponse => _GameResponse ??= (JsonTypeInfo<GameResponse>)Options.GetTypeInfo(typeof(GameResponse));

        // PORTED_RVA: 0x88c3560
        public static GameContext Default { get; }

        // PORTED_RVA: 0x88c35b8
        protected override JsonSerializerOptions GeneratedSerializerOptions { get; } = s_defaultOptions;

        // PORTED_RVA: 0x88c3c24
        static GameContext()
        {
            s_defaultOptions = new JsonSerializerOptions
            {
                AllowOutOfOrderMetadataProperties = true,
            };
            Default = new GameContext(new JsonSerializerOptions(s_defaultOptions));
            PropName_message = JsonEncodedText.Encode("message");
            PropName_reason = JsonEncodedText.Encode("reason");
            PropName_uid = JsonEncodedText.Encode("uid");
            PropName_token = JsonEncodedText.Encode("token");
            PropName_host = JsonEncodedText.Encode("host");
            PropName_port = JsonEncodedText.Encode("port");
        }

        // PORTED_RVA: 0x88c35c0
        public GameContext(JsonSerializerOptions options) : base(options)
        {
        }

        // PORTED_RVA: 0x88bf20c
        private JsonTypeInfo<GameError> Create_GameError(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameError>(options, out JsonTypeInfo<GameError> jsonTypeInfo))
            {
                JsonObjectInfoValues<GameError> objectInfo = new JsonObjectInfoValues<GameError>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = null,
                    PropertyMetadataInitializer = _ => GameErrorPropInit(options),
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

        // PORTED_RVA: 0x88bf468
        private static JsonPropertyInfo[] GameErrorPropInit(JsonSerializerOptions options)
        {
            return Array.Empty<JsonPropertyInfo>();
        }

        // PORTED_RVA: 0x88bf4ac
        private JsonTypeInfo<GameError.Database> Create_Database(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameError.Database>(options, out JsonTypeInfo<GameError.Database> jsonTypeInfo))
            {
                JsonObjectInfoValues<GameError.Database> objectInfo = new JsonObjectInfoValues<GameError.Database>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GameError.Database((GameError.DatabaseMessage)args[0]),
                    PropertyMetadataInitializer = _ => DatabasePropInit(options),
                    ConstructorParameterMetadataInitializer = DatabaseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GameError.Database).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(GameError.DatabaseMessage) }, null),
                    SerializeHandler = DatabaseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88bf8cc
        private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<GameError.DatabaseMessage> info0 = new JsonPropertyInfoValues<GameError.DatabaseMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GameError.Database),
                Converter = null,
                Getter = obj => ((GameError.Database)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(GameError.Database).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(GameError.DatabaseMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88bfd64
        private void DatabaseSerializeHandler(Utf8JsonWriter writer, GameError.Database value)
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

        // PORTED_RVA: 0x88bff60
        private static JsonParameterInfoValues[] DatabaseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(GameError.DatabaseMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88c0094
        private JsonTypeInfo<GameError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameError.DatabaseMessage>(options, out JsonTypeInfo<GameError.DatabaseMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(GameError.DatabaseMessage), new JsonStringEnumConverter<GameError.DatabaseMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<GameError.DatabaseMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c03c0
        private JsonTypeInfo<GameError.Deactivated> Create_Deactivated(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameError.Deactivated>(options, out JsonTypeInfo<GameError.Deactivated> jsonTypeInfo))
            {
                JsonObjectInfoValues<GameError.Deactivated> objectInfo = new JsonObjectInfoValues<GameError.Deactivated>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GameError.Deactivated((int)args[0]),
                    PropertyMetadataInitializer = _ => DeactivatedPropInit(options),
                    ConstructorParameterMetadataInitializer = DeactivatedCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GameError.Deactivated).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(int) }, null),
                    SerializeHandler = DeactivatedSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c07e0
        private static JsonPropertyInfo[] DeactivatedPropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<int> info0 = new JsonPropertyInfoValues<int>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GameError.Deactivated),
                Converter = null,
                Getter = obj => ((GameError.Deactivated)obj).Reason,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Reason",
                JsonPropertyName = "reason",
                AttributeProviderFactory = () => typeof(GameError.Deactivated).GetProperty("Reason", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(int), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88c0c78
        private void DeactivatedSerializeHandler(Utf8JsonWriter writer, GameError.Deactivated value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteNumber(PropName_reason, value.Reason);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88c0d20
        private static JsonParameterInfoValues[] DeactivatedCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Reason",
                    ParameterType = typeof(int),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88c0e40
        private JsonTypeInfo<GameError.GameServer> Create_GameServer(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameError.GameServer>(options, out JsonTypeInfo<GameError.GameServer> jsonTypeInfo))
            {
                JsonObjectInfoValues<GameError.GameServer> objectInfo = new JsonObjectInfoValues<GameError.GameServer>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GameError.GameServer((GameError.GameServerMessage)args[0]),
                    PropertyMetadataInitializer = _ => GameServerPropInit(options),
                    ConstructorParameterMetadataInitializer = GameServerCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GameError.GameServer).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(GameError.GameServerMessage) }, null),
                    SerializeHandler = GameServerSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c1260
        private static JsonPropertyInfo[] GameServerPropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<GameError.GameServerMessage> info0 = new JsonPropertyInfoValues<GameError.GameServerMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GameError.GameServer),
                Converter = null,
                Getter = obj => ((GameError.GameServer)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(GameError.GameServer).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(GameError.GameServerMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88c16f8
        private void GameServerSerializeHandler(Utf8JsonWriter writer, GameError.GameServer value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WritePropertyName(PropName_message);
            JsonSerializer.Serialize(writer, value.Message, GameServerMessage);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88c18f4
        private static JsonParameterInfoValues[] GameServerCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(GameError.GameServerMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88c1a28
        private JsonTypeInfo<GameError.GameServerMessage> Create_GameServerMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameError.GameServerMessage>(options, out JsonTypeInfo<GameError.GameServerMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(GameError.GameServerMessage), new JsonStringEnumConverter<GameError.GameServerMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<GameError.GameServerMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c1bac
        private JsonTypeInfo<GameResponse> Create_GameResponse(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameResponse>(options, out JsonTypeInfo<GameResponse> jsonTypeInfo))
            {
                JsonObjectInfoValues<GameResponse> objectInfo = new JsonObjectInfoValues<GameResponse>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GameResponse((string)args[0], (string)args[1], (string)args[2], (ushort)args[3]),
                    PropertyMetadataInitializer = _ => GameResponsePropInit(options),
                    ConstructorParameterMetadataInitializer = GameResponseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GameResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(string), typeof(string), typeof(string), typeof(ushort) }, null),
                    SerializeHandler = GameResponseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c1fcc
        private static JsonPropertyInfo[] GameResponsePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[4];
            JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GameResponse),
                Converter = null,
                Getter = obj => ((GameResponse)obj).Uid,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Uid",
                JsonPropertyName = "uid",
                AttributeProviderFactory = () => typeof(GameResponse).GetProperty("Uid", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            properties[0].IsGetNullable = false;
            properties[0].IsSetNullable = false;

            JsonPropertyInfoValues<string> info1 = new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GameResponse),
                Converter = null,
                Getter = obj => ((GameResponse)obj).Token,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Token",
                JsonPropertyName = "token",
                AttributeProviderFactory = () => typeof(GameResponse).GetProperty("Token", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null),
            };
            properties[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
            properties[1].IsRequired = true;
            properties[1].IsGetNullable = false;
            properties[1].IsSetNullable = false;

            JsonPropertyInfoValues<string> info2 = new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GameResponse),
                Converter = null,
                Getter = obj => ((GameResponse)obj).Host,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Host",
                JsonPropertyName = "host",
                AttributeProviderFactory = () => typeof(GameResponse).GetProperty("Host", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null),
            };
            properties[2] = JsonMetadataServices.CreatePropertyInfo(options, info2);
            properties[2].IsRequired = true;
            properties[2].IsGetNullable = false;
            properties[2].IsSetNullable = false;

            JsonPropertyInfoValues<ushort> info3 = new JsonPropertyInfoValues<ushort>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(GameResponse),
                Converter = null,
                Getter = obj => ((GameResponse)obj).Port,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Port",
                JsonPropertyName = "port",
                AttributeProviderFactory = () => typeof(GameResponse).GetProperty("Port", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(ushort), Array.Empty<Type>(), null),
            };
            properties[3] = JsonMetadataServices.CreatePropertyInfo(options, info3);
            properties[3].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88c2ee0
        private void GameResponseSerializeHandler(Utf8JsonWriter writer, GameResponse value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_uid, value.Uid);
            writer.WriteString(PropName_token, value.Token);
            writer.WriteString(PropName_host, value.Host);
            writer.WriteNumber(PropName_port, value.Port);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x88c2fdc
        private static JsonParameterInfoValues[] GameResponseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Uid",
                    ParameterType = typeof(string),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
                new JsonParameterInfoValues
                {
                    Name = "Token",
                    ParameterType = typeof(string),
                    Position = 1,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
                new JsonParameterInfoValues
                {
                    Name = "Host",
                    ParameterType = typeof(string),
                    Position = 2,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
                new JsonParameterInfoValues
                {
                    Name = "Port",
                    ParameterType = typeof(ushort),
                    Position = 3,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88c32d8
        private JsonTypeInfo<int> Create_Int32(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<int>(options, out JsonTypeInfo<int> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<int>(options, JsonMetadataServices.Int32Converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c33b0
        private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<string>(options, out JsonTypeInfo<string> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88c3488
        private JsonTypeInfo<ushort> Create_UInt16(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<ushort>(options, out JsonTypeInfo<ushort> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<ushort>(options, JsonMetadataServices.UInt16Converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x66ccac4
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

        // PORTED_RVA: 0x88c3640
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

        // PORTED_RVA: 0x88c0218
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

        // PORTED_RVA: 0x88c3818
        public override JsonTypeInfo GetTypeInfo(Type type)
        {
            Options.TryGetTypeInfo(type, out JsonTypeInfo result);
            return result;
        }

        // PORTED_RVA: 0x88c3858
        JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (type == typeof(GameError)) return Create_GameError(options);
            if (type == typeof(GameError.Database)) return Create_Database(options);
            if (type == typeof(GameError.DatabaseMessage)) return Create_DatabaseMessage(options);
            if (type == typeof(GameError.Deactivated)) return Create_Deactivated(options);
            if (type == typeof(GameError.GameServer)) return Create_GameServer(options);
            if (type == typeof(GameError.GameServerMessage)) return Create_GameServerMessage(options);
            if (type == typeof(GameResponse)) return Create_GameResponse(options);
            if (type == typeof(int)) return Create_Int32(options);
            if (type == typeof(string)) return Create_String(options);
            if (type == typeof(ushort)) return Create_UInt16(options);
            return null;
        }
    }
}
