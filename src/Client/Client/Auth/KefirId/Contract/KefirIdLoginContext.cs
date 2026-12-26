// PORTED_CLASS: Client.Auth.KefirId.Contract.KefirIdLoginContext
using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;

namespace Client.Auth.KefirId.Contract
{
    [GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
    [JsonSerializable(typeof(AppleSdkCredentials))]
    [JsonSerializable(typeof(GameCenterCredentials))]
    [JsonSerializable(typeof(GameCenterLegacyCredentials))]
    [JsonSerializable(typeof(GameCenterLegacyPacket))]
    [JsonSerializable(typeof(GameCenterTeamPacket))]
    [JsonSerializable(typeof(GoogleSdkCredentials))]
    [JsonSerializable(typeof(GooglePlayCredentials))]
    [JsonSerializable(typeof(HuaweiSdkCredentials))]
    [JsonSerializable(typeof(HuaweiSdkMigrationCredentials))]
    [JsonSerializable(typeof(LoginFlow))]
    [JsonSerializable(typeof(IdTokenFlow))]
    [JsonSourceGenerationOptions]
    public class KefirIdLoginContext : JsonSerializerContext, IJsonTypeInfoResolver
    {
        private JsonTypeInfo<AppleSdkCredentials> _AppleSdkCredentials;
        private JsonTypeInfo<GameCenterCredentials> _GameCenterCredentials;
        private JsonTypeInfo<GameCenterLegacyCredentials> _GameCenterLegacyCredentials;
        private JsonTypeInfo<GameCenterLegacyPacket> _GameCenterLegacyPacket;
        private JsonTypeInfo<GameCenterTeamPacket> _GameCenterTeamPacket;
        private JsonTypeInfo<GooglePlayCredentials> _GooglePlayCredentials;
        private JsonTypeInfo<GoogleSdkCredentials> _GoogleSdkCredentials;
        private JsonTypeInfo<HuaweiSdkCredentials> _HuaweiSdkCredentials;
        private JsonTypeInfo<HuaweiSdkMigrationCredentials> _HuaweiSdkMigrationCredentials;
        private JsonTypeInfo<IdTokenFlow> _IdTokenFlow;
        private JsonTypeInfo<LoginFlow> _LoginFlow;
        private JsonTypeInfo<long> _Int64;
        private JsonTypeInfo<string> _String;

        private static readonly JsonSerializerOptions s_defaultOptions;
        private const BindingFlags InstanceMemberBindingFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

        private static readonly JsonEncodedText PropName_id_token;
        private static readonly JsonEncodedText PropName_flow;
        private static readonly JsonEncodedText PropName_nickname;
        private static readonly JsonEncodedText PropName_uid;
        private static readonly JsonEncodedText PropName_public_key_url;
        private static readonly JsonEncodedText PropName_salt;
        private static readonly JsonEncodedText PropName_signature;
        private static readonly JsonEncodedText PropName_timestamp;
        private static readonly JsonEncodedText PropName_legacy;
        private static readonly JsonEncodedText PropName_team;
        private static readonly JsonEncodedText PropName_access_token;
        private static readonly JsonEncodedText PropName_forward_token;
        private static readonly JsonEncodedText PropName_client_id;
        private static readonly JsonEncodedText PropName_IdToken;

        // PORTED_RVA: 0x5393584
        public JsonTypeInfo<AppleSdkCredentials> AppleSdkCredentials => _AppleSdkCredentials ??= (JsonTypeInfo<AppleSdkCredentials>)Options.GetTypeInfo(typeof(AppleSdkCredentials));

        // PORTED_RVA: 0x5393754
        public JsonTypeInfo<GameCenterCredentials> GameCenterCredentials => _GameCenterCredentials ??= (JsonTypeInfo<GameCenterCredentials>)Options.GetTypeInfo(typeof(GameCenterCredentials));

        // PORTED_RVA: 0x5393924
        public JsonTypeInfo<GameCenterLegacyCredentials> GameCenterLegacyCredentials => _GameCenterLegacyCredentials ??= (JsonTypeInfo<GameCenterLegacyCredentials>)Options.GetTypeInfo(typeof(GameCenterLegacyCredentials));

        // PORTED_RVA: 0x53ac7d0
        public JsonTypeInfo<GameCenterLegacyPacket> GameCenterLegacyPacket => _GameCenterLegacyPacket ??= (JsonTypeInfo<GameCenterLegacyPacket>)Options.GetTypeInfo(typeof(GameCenterLegacyPacket));

        // PORTED_RVA: 0x53ae214
        public JsonTypeInfo<GameCenterTeamPacket> GameCenterTeamPacket => _GameCenterTeamPacket ??= (JsonTypeInfo<GameCenterTeamPacket>)Options.GetTypeInfo(typeof(GameCenterTeamPacket));

        // PORTED_RVA: 0x5393cc4
        public JsonTypeInfo<GooglePlayCredentials> GooglePlayCredentials => _GooglePlayCredentials ??= (JsonTypeInfo<GooglePlayCredentials>)Options.GetTypeInfo(typeof(GooglePlayCredentials));

        // PORTED_RVA: 0x5393af4
        public JsonTypeInfo<GoogleSdkCredentials> GoogleSdkCredentials => _GoogleSdkCredentials ??= (JsonTypeInfo<GoogleSdkCredentials>)Options.GetTypeInfo(typeof(GoogleSdkCredentials));

        // PORTED_RVA: 0x5393e94
        public JsonTypeInfo<HuaweiSdkCredentials> HuaweiSdkCredentials => _HuaweiSdkCredentials ??= (JsonTypeInfo<HuaweiSdkCredentials>)Options.GetTypeInfo(typeof(HuaweiSdkCredentials));

        // PORTED_RVA: 0x5394064
        public JsonTypeInfo<HuaweiSdkMigrationCredentials> HuaweiSdkMigrationCredentials => _HuaweiSdkMigrationCredentials ??= (JsonTypeInfo<HuaweiSdkMigrationCredentials>)Options.GetTypeInfo(typeof(HuaweiSdkMigrationCredentials));

        // PORTED_RVA: 0x53b46c8
        public JsonTypeInfo<IdTokenFlow> IdTokenFlow => _IdTokenFlow ??= (JsonTypeInfo<IdTokenFlow>)Options.GetTypeInfo(typeof(IdTokenFlow));

        // PORTED_RVA: 0x53b5240
        public JsonTypeInfo<LoginFlow> LoginFlow => _LoginFlow ??= (JsonTypeInfo<LoginFlow>)Options.GetTypeInfo(typeof(LoginFlow));

        // PORTED_RVA: 0x53b5d08
        public JsonTypeInfo<long> Int64 => _Int64 ??= (JsonTypeInfo<long>)Options.GetTypeInfo(typeof(long));

        // PORTED_RVA: 0x53b5eb4
        public JsonTypeInfo<string> String => _String ??= (JsonTypeInfo<string>)Options.GetTypeInfo(typeof(string));

        // PORTED_RVA: 0x53b6060
        public static KefirIdLoginContext Default { get; }

        // PORTED_RVA: 0x53b60b8
        protected override JsonSerializerOptions GeneratedSerializerOptions { get; } = s_defaultOptions;

        // PORTED_RVA: 0x53b6a74
        static KefirIdLoginContext()
        {
            s_defaultOptions = new JsonSerializerOptions
            {
                AllowOutOfOrderMetadataProperties = true,
            };
            Default = new KefirIdLoginContext(new JsonSerializerOptions(s_defaultOptions));
            PropName_id_token = JsonEncodedText.Encode("id_token");
            PropName_flow = JsonEncodedText.Encode("flow");
            PropName_nickname = JsonEncodedText.Encode("nickname");
            PropName_uid = JsonEncodedText.Encode("uid");
            PropName_public_key_url = JsonEncodedText.Encode("public_key_url");
            PropName_salt = JsonEncodedText.Encode("salt");
            PropName_signature = JsonEncodedText.Encode("signature");
            PropName_timestamp = JsonEncodedText.Encode("timestamp");
            PropName_legacy = JsonEncodedText.Encode("legacy");
            PropName_team = JsonEncodedText.Encode("team");
            PropName_access_token = JsonEncodedText.Encode("access_token");
            PropName_forward_token = JsonEncodedText.Encode("forward_token");
            PropName_client_id = JsonEncodedText.Encode("client_id");
            PropName_IdToken = JsonEncodedText.Encode("IdToken");
        }

        // PORTED_RVA: 0x53b60c0
        public KefirIdLoginContext() : base(null)
        {
        }

        // PORTED_RVA: 0x53b6134
        public KefirIdLoginContext(JsonSerializerOptions options) : base(options)
        {
        }

        // PORTED_RVA: 0x53a7ad4
        private JsonTypeInfo<AppleSdkCredentials> Create_AppleSdkCredentials(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<AppleSdkCredentials>(options, out JsonTypeInfo<AppleSdkCredentials> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<AppleSdkCredentials>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new AppleSdkCredentials((string)args[0]),
                    PropertyMetadataInitializer = _ => AppleSdkCredentialsPropInit(options),
                    ConstructorParameterMetadataInitializer = AppleSdkCredentialsCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(AppleSdkCredentials).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(string) }, null),
                    SerializeHandler = AppleSdkCredentialsSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53a7eec
        private static JsonPropertyInfo[] AppleSdkCredentialsPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[3];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(AppleSdkCredentials),
                Converter = null,
                Getter = obj => ((AppleSdkCredentials)obj).IdToken,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "IdToken",
                JsonPropertyName = "id_token",
                AttributeProviderFactory = () => typeof(AppleSdkCredentials).GetProperty("IdToken", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            properties[1] = CreateFlowPropertyInfo(options);
            properties[2] = CreateNicknamePropertyInfo(options);
            return properties;
        }

        // PORTED_RVA: 0x53a8a24
        private void AppleSdkCredentialsSerializeHandler(Utf8JsonWriter writer, AppleSdkCredentials value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_id_token, value.IdToken);
            writer.WritePropertyName(PropName_flow);
            LoginFlowSerializeHandler(writer, value.Flow);
            writer.WriteString(PropName_nickname, value.Nickname);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53a8bd0
        private static JsonParameterInfoValues[] AppleSdkCredentialsCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "IdToken",
                    ParameterType = typeof(string),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x53a8cf4
        private JsonTypeInfo<GameCenterCredentials> Create_GameCenterCredentials(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameCenterCredentials>(options, out JsonTypeInfo<GameCenterCredentials> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<GameCenterCredentials>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GameCenterCredentials((string)args[0], (string)args[1], (string)args[2], (string)args[3], (long)args[4]),
                    PropertyMetadataInitializer = _ => GameCenterCredentialsPropInit(options),
                    ConstructorParameterMetadataInitializer = GameCenterCredentialsCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GameCenterCredentials).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(string), typeof(string), typeof(string), typeof(string), typeof(long) }, null),
                    SerializeHandler = GameCenterCredentialsSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53a910c
        private static JsonPropertyInfo[] GameCenterCredentialsPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[7];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterCredentials),
                Getter = obj => ((GameCenterCredentials)obj).Uid,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Uid", JsonPropertyName = "uid",
                AttributeProviderFactory = () => typeof(GameCenterCredentials).GetProperty("Uid", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            properties[1] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterCredentials),
                Getter = obj => ((GameCenterCredentials)obj).PublicKeyUrl,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "PublicKeyUrl", JsonPropertyName = "public_key_url",
                AttributeProviderFactory = () => typeof(GameCenterCredentials).GetProperty("PublicKeyUrl", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[1].IsRequired = true;
            properties[2] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterCredentials),
                Getter = obj => ((GameCenterCredentials)obj).Salt,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Salt", JsonPropertyName = "salt",
                AttributeProviderFactory = () => typeof(GameCenterCredentials).GetProperty("Salt", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[2].IsRequired = true;
            properties[3] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterCredentials),
                Getter = obj => ((GameCenterCredentials)obj).Signature,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Signature", JsonPropertyName = "signature",
                AttributeProviderFactory = () => typeof(GameCenterCredentials).GetProperty("Signature", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[3].IsRequired = true;
            properties[4] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<long>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterCredentials),
                Getter = obj => ((GameCenterCredentials)obj).Timestamp,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Timestamp", JsonPropertyName = "timestamp",
                AttributeProviderFactory = () => typeof(GameCenterCredentials).GetProperty("Timestamp", InstanceMemberBindingFlags, null, typeof(long), Array.Empty<Type>(), null),
            });
            properties[4].IsRequired = true;
            properties[5] = CreateFlowPropertyInfo(options);
            properties[6] = CreateNicknamePropertyInfo(options);
            return properties;
        }

        // PORTED_RVA: 0x53aa8f4
        private void GameCenterCredentialsSerializeHandler(Utf8JsonWriter writer, GameCenterCredentials value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_uid, value.Uid);
            writer.WriteString(PropName_public_key_url, value.PublicKeyUrl);
            writer.WriteString(PropName_salt, value.Salt);
            writer.WriteString(PropName_signature, value.Signature);
            writer.WriteNumber(PropName_timestamp, value.Timestamp);
            writer.WritePropertyName(PropName_flow);
            LoginFlowSerializeHandler(writer, value.Flow);
            writer.WriteString(PropName_nickname, value.Nickname);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53aaa60
        private static JsonParameterInfoValues[] GameCenterCredentialsCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues { Name = "Uid", ParameterType = typeof(string), Position = 0, IsNullable = false },
                new JsonParameterInfoValues { Name = "PublicKeyUrl", ParameterType = typeof(string), Position = 1, IsNullable = false },
                new JsonParameterInfoValues { Name = "Salt", ParameterType = typeof(string), Position = 2, IsNullable = false },
                new JsonParameterInfoValues { Name = "Signature", ParameterType = typeof(string), Position = 3, IsNullable = false },
                new JsonParameterInfoValues { Name = "Timestamp", ParameterType = typeof(long), Position = 4, IsNullable = false },
            };
        }

        // PORTED_RVA: 0x53aae0c
        private JsonTypeInfo<GameCenterLegacyCredentials> Create_GameCenterLegacyCredentials(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameCenterLegacyCredentials>(options, out JsonTypeInfo<GameCenterLegacyCredentials> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<GameCenterLegacyCredentials>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GameCenterLegacyCredentials((GameCenterLegacyPacket)args[0], (GameCenterTeamPacket)args[1]),
                    PropertyMetadataInitializer = _ => GameCenterLegacyCredentialsPropInit(options),
                    ConstructorParameterMetadataInitializer = GameCenterLegacyCredentialsCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GameCenterLegacyCredentials).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(GameCenterLegacyPacket), typeof(GameCenterTeamPacket) }, null),
                    SerializeHandler = GameCenterLegacyCredentialsSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53ab22c
        private static JsonPropertyInfo[] GameCenterLegacyCredentialsPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[4];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<GameCenterLegacyPacket>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterLegacyCredentials),
                Getter = obj => ((GameCenterLegacyCredentials)obj).Legacy,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Legacy", JsonPropertyName = "legacy",
                AttributeProviderFactory = () => typeof(GameCenterLegacyCredentials).GetProperty("Legacy", InstanceMemberBindingFlags, null, typeof(GameCenterLegacyPacket), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            properties[1] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<GameCenterTeamPacket>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterLegacyCredentials),
                Getter = obj => ((GameCenterLegacyCredentials)obj).Team,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyName = "Team", JsonPropertyName = "team",
                AttributeProviderFactory = () => typeof(GameCenterLegacyCredentials).GetProperty("Team", InstanceMemberBindingFlags, null, typeof(GameCenterTeamPacket), Array.Empty<Type>(), null),
            });
            properties[2] = CreateFlowPropertyInfo(options);
            properties[3] = CreateNicknamePropertyInfo(options);
            return properties;
        }

        // PORTED_RVA: 0x53ac264
        private void GameCenterLegacyCredentialsSerializeHandler(Utf8JsonWriter writer, GameCenterLegacyCredentials value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WritePropertyName(PropName_legacy);
            GameCenterLegacyPacketSerializeHandler(writer, value.Legacy);
            if (value.Team != null)
            {
                writer.WritePropertyName(PropName_team);
                GameCenterTeamPacketSerializeHandler(writer, value.Team);
            }
            writer.WritePropertyName(PropName_flow);
            LoginFlowSerializeHandler(writer, value.Flow);
            writer.WriteString(PropName_nickname, value.Nickname);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53ac5e4
        private static JsonParameterInfoValues[] GameCenterLegacyCredentialsCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues { Name = "Legacy", ParameterType = typeof(GameCenterLegacyPacket), Position = 0, IsNullable = false },
                new JsonParameterInfoValues { Name = "Team", ParameterType = typeof(GameCenterTeamPacket), Position = 1, IsNullable = true },
            };
        }

        // PORTED_RVA: 0x53ac8b8
        private JsonTypeInfo<GameCenterLegacyPacket> Create_GameCenterLegacyPacket(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameCenterLegacyPacket>(options, out JsonTypeInfo<GameCenterLegacyPacket> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<GameCenterLegacyPacket>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GameCenterLegacyPacket((string)args[0], (string)args[1], (string)args[2], (long)args[3], (string)args[4]),
                    PropertyMetadataInitializer = _ => GameCenterLegacyPacketPropInit(options),
                    ConstructorParameterMetadataInitializer = GameCenterLegacyPacketCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GameCenterLegacyPacket).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(string), typeof(string), typeof(string), typeof(long), typeof(string) }, null),
                    SerializeHandler = GameCenterLegacyPacketSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53accd8
        private static JsonPropertyInfo[] GameCenterLegacyPacketPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[5];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterLegacyPacket),
                Getter = obj => ((GameCenterLegacyPacket)obj).PlayerId,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "PlayerId", JsonPropertyName = "uid",
                AttributeProviderFactory = () => typeof(GameCenterLegacyPacket).GetProperty("PlayerId", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            properties[1] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterLegacyPacket),
                Getter = obj => ((GameCenterLegacyPacket)obj).Signature,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Signature", JsonPropertyName = "signature",
                AttributeProviderFactory = () => typeof(GameCenterLegacyPacket).GetProperty("Signature", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[1].IsRequired = true;
            properties[2] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterLegacyPacket),
                Getter = obj => ((GameCenterLegacyPacket)obj).Salt,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Salt", JsonPropertyName = "salt",
                AttributeProviderFactory = () => typeof(GameCenterLegacyPacket).GetProperty("Salt", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[2].IsRequired = true;
            properties[3] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<long>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterLegacyPacket),
                Getter = obj => ((GameCenterLegacyPacket)obj).Timestamp,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Timestamp", JsonPropertyName = "timestamp",
                AttributeProviderFactory = () => typeof(GameCenterLegacyPacket).GetProperty("Timestamp", InstanceMemberBindingFlags, null, typeof(long), Array.Empty<Type>(), null),
            });
            properties[3].IsRequired = true;
            properties[4] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterLegacyPacket),
                Getter = obj => ((GameCenterLegacyPacket)obj).PublicKeyUrl,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "PublicKeyUrl", JsonPropertyName = "public_key_url",
                AttributeProviderFactory = () => typeof(GameCenterLegacyPacket).GetProperty("PublicKeyUrl", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[4].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x53ac3b4
        private void GameCenterLegacyPacketSerializeHandler(Utf8JsonWriter writer, GameCenterLegacyPacket value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_uid, value.PlayerId);
            writer.WriteString(PropName_signature, value.Signature);
            writer.WriteString(PropName_salt, value.Salt);
            writer.WriteNumber(PropName_timestamp, value.Timestamp);
            writer.WriteString(PropName_public_key_url, value.PublicKeyUrl);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53ade68
        private static JsonParameterInfoValues[] GameCenterLegacyPacketCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues { Name = "PlayerId", ParameterType = typeof(string), Position = 0, IsNullable = false },
                new JsonParameterInfoValues { Name = "Signature", ParameterType = typeof(string), Position = 1, IsNullable = false },
                new JsonParameterInfoValues { Name = "Salt", ParameterType = typeof(string), Position = 2, IsNullable = false },
                new JsonParameterInfoValues { Name = "Timestamp", ParameterType = typeof(long), Position = 3, IsNullable = false },
                new JsonParameterInfoValues { Name = "PublicKeyUrl", ParameterType = typeof(string), Position = 4, IsNullable = false },
            };
        }

        // PORTED_RVA: 0x53ae2fc
        private JsonTypeInfo<GameCenterTeamPacket> Create_GameCenterTeamPacket(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GameCenterTeamPacket>(options, out JsonTypeInfo<GameCenterTeamPacket> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<GameCenterTeamPacket>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GameCenterTeamPacket((string)args[0], (string)args[1], (string)args[2], (long)args[3], (string)args[4]),
                    PropertyMetadataInitializer = _ => GameCenterTeamPacketPropInit(options),
                    ConstructorParameterMetadataInitializer = GameCenterTeamPacketCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GameCenterTeamPacket).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(string), typeof(string), typeof(string), typeof(long), typeof(string) }, null),
                    SerializeHandler = GameCenterTeamPacketSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53ae71c
        private static JsonPropertyInfo[] GameCenterTeamPacketPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[5];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterTeamPacket),
                Getter = obj => ((GameCenterTeamPacket)obj).TeamPlayerId,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "TeamPlayerId", JsonPropertyName = "uid",
                AttributeProviderFactory = () => typeof(GameCenterTeamPacket).GetProperty("TeamPlayerId", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            properties[1] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterTeamPacket),
                Getter = obj => ((GameCenterTeamPacket)obj).Signature,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Signature", JsonPropertyName = "signature",
                AttributeProviderFactory = () => typeof(GameCenterTeamPacket).GetProperty("Signature", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[1].IsRequired = true;
            properties[2] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterTeamPacket),
                Getter = obj => ((GameCenterTeamPacket)obj).Salt,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Salt", JsonPropertyName = "salt",
                AttributeProviderFactory = () => typeof(GameCenterTeamPacket).GetProperty("Salt", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[2].IsRequired = true;
            properties[3] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<long>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterTeamPacket),
                Getter = obj => ((GameCenterTeamPacket)obj).Timestamp,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "Timestamp", JsonPropertyName = "timestamp",
                AttributeProviderFactory = () => typeof(GameCenterTeamPacket).GetProperty("Timestamp", InstanceMemberBindingFlags, null, typeof(long), Array.Empty<Type>(), null),
            });
            properties[3].IsRequired = true;
            properties[4] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GameCenterTeamPacket),
                Getter = obj => ((GameCenterTeamPacket)obj).PublicKeyUrl,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "PublicKeyUrl", JsonPropertyName = "public_key_url",
                AttributeProviderFactory = () => typeof(GameCenterTeamPacket).GetProperty("PublicKeyUrl", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[4].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x53ac4cc
        private void GameCenterTeamPacketSerializeHandler(Utf8JsonWriter writer, GameCenterTeamPacket value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_uid, value.TeamPlayerId);
            writer.WriteString(PropName_signature, value.Signature);
            writer.WriteString(PropName_salt, value.Salt);
            writer.WriteNumber(PropName_timestamp, value.Timestamp);
            writer.WriteString(PropName_public_key_url, value.PublicKeyUrl);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53af8ac
        private static JsonParameterInfoValues[] GameCenterTeamPacketCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues { Name = "TeamPlayerId", ParameterType = typeof(string), Position = 0, IsNullable = false },
                new JsonParameterInfoValues { Name = "Signature", ParameterType = typeof(string), Position = 1, IsNullable = false },
                new JsonParameterInfoValues { Name = "Salt", ParameterType = typeof(string), Position = 2, IsNullable = false },
                new JsonParameterInfoValues { Name = "Timestamp", ParameterType = typeof(long), Position = 3, IsNullable = false },
                new JsonParameterInfoValues { Name = "PublicKeyUrl", ParameterType = typeof(string), Position = 4, IsNullable = false },
            };
        }

        // PORTED_RVA: 0x53afc58
        private JsonTypeInfo<GooglePlayCredentials> Create_GooglePlayCredentials(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GooglePlayCredentials>(options, out JsonTypeInfo<GooglePlayCredentials> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<GooglePlayCredentials>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GooglePlayCredentials((string)args[0]),
                    PropertyMetadataInitializer = _ => GooglePlayCredentialsPropInit(options),
                    ConstructorParameterMetadataInitializer = GooglePlayCredentialsCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GooglePlayCredentials).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(string) }, null),
                    SerializeHandler = GooglePlayCredentialsSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53b0078
        private static JsonPropertyInfo[] GooglePlayCredentialsPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[3];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GooglePlayCredentials),
                Getter = obj => ((GooglePlayCredentials)obj).AccessToken,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "AccessToken", JsonPropertyName = "access_token",
                AttributeProviderFactory = () => typeof(GooglePlayCredentials).GetProperty("AccessToken", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            properties[1] = CreateFlowPropertyInfo(options);
            properties[2] = CreateNicknamePropertyInfo(options);
            return properties;
        }

        // PORTED_RVA: 0x53b0bd4
        private void GooglePlayCredentialsSerializeHandler(Utf8JsonWriter writer, GooglePlayCredentials value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_access_token, value.AccessToken);
            writer.WritePropertyName(PropName_flow);
            LoginFlowSerializeHandler(writer, value.Flow);
            writer.WriteString(PropName_nickname, value.Nickname);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53b0cd0
        private static JsonParameterInfoValues[] GooglePlayCredentialsCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues { Name = "AccessToken", ParameterType = typeof(string), Position = 0, IsNullable = false },
            };
        }

        // PORTED_RVA: 0x53b0df4
        private JsonTypeInfo<GoogleSdkCredentials> Create_GoogleSdkCredentials(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<GoogleSdkCredentials>(options, out JsonTypeInfo<GoogleSdkCredentials> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<GoogleSdkCredentials>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new GoogleSdkCredentials((string)args[0]),
                    PropertyMetadataInitializer = _ => GoogleSdkCredentialsPropInit(options),
                    ConstructorParameterMetadataInitializer = GoogleSdkCredentialsCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(GoogleSdkCredentials).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(string) }, null),
                    SerializeHandler = GoogleSdkCredentialsSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53b1214
        private static JsonPropertyInfo[] GoogleSdkCredentialsPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[3];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(GoogleSdkCredentials),
                Getter = obj => ((GoogleSdkCredentials)obj).IdToken,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "IdToken", JsonPropertyName = "id_token",
                AttributeProviderFactory = () => typeof(GoogleSdkCredentials).GetProperty("IdToken", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            properties[1] = CreateFlowPropertyInfo(options);
            properties[2] = CreateNicknamePropertyInfo(options);
            return properties;
        }

        // PORTED_RVA: 0x53b1d70
        private void GoogleSdkCredentialsSerializeHandler(Utf8JsonWriter writer, GoogleSdkCredentials value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_id_token, value.IdToken);
            writer.WritePropertyName(PropName_flow);
            LoginFlowSerializeHandler(writer, value.Flow);
            writer.WriteString(PropName_nickname, value.Nickname);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53b1e6c
        private static JsonParameterInfoValues[] GoogleSdkCredentialsCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues { Name = "IdToken", ParameterType = typeof(string), Position = 0, IsNullable = false },
            };
        }

        // PORTED_RVA: 0x53b1f90
        private JsonTypeInfo<HuaweiSdkCredentials> Create_HuaweiSdkCredentials(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<HuaweiSdkCredentials>(options, out JsonTypeInfo<HuaweiSdkCredentials> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<HuaweiSdkCredentials>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new HuaweiSdkCredentials((string)args[0]),
                    PropertyMetadataInitializer = _ => HuaweiSdkCredentialsPropInit(options),
                    ConstructorParameterMetadataInitializer = HuaweiSdkCredentialsCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(HuaweiSdkCredentials).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(string) }, null),
                    SerializeHandler = HuaweiSdkCredentialsSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53b23b0
        private static JsonPropertyInfo[] HuaweiSdkCredentialsPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[3];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(HuaweiSdkCredentials),
                Getter = obj => ((HuaweiSdkCredentials)obj).IdToken,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "IdToken", JsonPropertyName = "id_token",
                AttributeProviderFactory = () => typeof(HuaweiSdkCredentials).GetProperty("IdToken", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            properties[1] = CreateFlowPropertyInfo(options);
            properties[2] = CreateNicknamePropertyInfo(options);
            return properties;
        }

        // PORTED_RVA: 0x53b2f0c
        private void HuaweiSdkCredentialsSerializeHandler(Utf8JsonWriter writer, HuaweiSdkCredentials value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_id_token, value.IdToken);
            writer.WritePropertyName(PropName_flow);
            LoginFlowSerializeHandler(writer, value.Flow);
            writer.WriteString(PropName_nickname, value.Nickname);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53b3008
        private static JsonParameterInfoValues[] HuaweiSdkCredentialsCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues { Name = "IdToken", ParameterType = typeof(string), Position = 0, IsNullable = false },
            };
        }

        // PORTED_RVA: 0x53b312c
        private JsonTypeInfo<HuaweiSdkMigrationCredentials> Create_HuaweiSdkMigrationCredentials(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<HuaweiSdkMigrationCredentials>(options, out JsonTypeInfo<HuaweiSdkMigrationCredentials> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<HuaweiSdkMigrationCredentials>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new HuaweiSdkMigrationCredentials((string)args[0], (string)args[1]),
                    PropertyMetadataInitializer = _ => HuaweiSdkMigrationCredentialsPropInit(options),
                    ConstructorParameterMetadataInitializer = HuaweiSdkMigrationCredentialsCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(HuaweiSdkMigrationCredentials).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(string), typeof(string) }, null),
                    SerializeHandler = HuaweiSdkMigrationCredentialsSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53b354c
        private static JsonPropertyInfo[] HuaweiSdkMigrationCredentialsPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[4];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(HuaweiSdkMigrationCredentials),
                Getter = obj => ((HuaweiSdkMigrationCredentials)obj).IdToken,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "IdToken", JsonPropertyName = "id_token",
                AttributeProviderFactory = () => typeof(HuaweiSdkMigrationCredentials).GetProperty("IdToken", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            properties[1] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(HuaweiSdkMigrationCredentials),
                Getter = obj => ((HuaweiSdkMigrationCredentials)obj).ForwardToken,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
                PropertyName = "ForwardToken", JsonPropertyName = "forward_token",
                AttributeProviderFactory = () => typeof(HuaweiSdkMigrationCredentials).GetProperty("ForwardToken", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[2] = CreateFlowPropertyInfo(options);
            properties[3] = CreateNicknamePropertyInfo(options);
            return properties;
        }

        // PORTED_RVA: 0x53b43c0
        private void HuaweiSdkMigrationCredentialsSerializeHandler(Utf8JsonWriter writer, HuaweiSdkMigrationCredentials value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_id_token, value.IdToken);
            if (value.ForwardToken != null)
            {
                writer.WriteString(PropName_forward_token, value.ForwardToken);
            }
            writer.WritePropertyName(PropName_flow);
            LoginFlowSerializeHandler(writer, value.Flow);
            writer.WriteString(PropName_nickname, value.Nickname);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53b4500
        private static JsonParameterInfoValues[] HuaweiSdkMigrationCredentialsCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues { Name = "IdToken", ParameterType = typeof(string), Position = 0, IsNullable = false },
                new JsonParameterInfoValues { Name = "ForwardToken", ParameterType = typeof(string), Position = 1, IsNullable = true },
            };
        }

        // PORTED_RVA: 0x53b47b0
        private JsonTypeInfo<IdTokenFlow> Create_IdTokenFlow(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<IdTokenFlow>(options, out JsonTypeInfo<IdTokenFlow> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<IdTokenFlow>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new IdTokenFlow((string)args[0]),
                    PropertyMetadataInitializer = _ => IdTokenFlowPropInit(options),
                    ConstructorParameterMetadataInitializer = IdTokenFlowCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(IdTokenFlow).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(string) }, null),
                    SerializeHandler = IdTokenFlowSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53b4bd0
        private static JsonPropertyInfo[] IdTokenFlowPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[1];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(IdTokenFlow),
                Getter = obj => ((IdTokenFlow)obj).ClientId,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "ClientId", JsonPropertyName = "client_id",
                AttributeProviderFactory = () => typeof(IdTokenFlow).GetProperty("ClientId", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x53b5074
        private void IdTokenFlowSerializeHandler(Utf8JsonWriter writer, IdTokenFlow value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WriteString(PropName_client_id, value.ClientId);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53b511c
        private static JsonParameterInfoValues[] IdTokenFlowCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues { Name = "ClientId", ParameterType = typeof(string), Position = 0, IsNullable = false },
            };
        }

        // PORTED_RVA: 0x53b5328
        private JsonTypeInfo<LoginFlow> Create_LoginFlow(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LoginFlow>(options, out JsonTypeInfo<LoginFlow> jsonTypeInfo))
            {
                var objectInfo = new JsonObjectInfoValues<LoginFlow>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LoginFlow((IdTokenFlow)args[0]),
                    PropertyMetadataInitializer = _ => LoginFlowPropInit(options),
                    ConstructorParameterMetadataInitializer = LoginFlowCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LoginFlow).GetConstructor(InstanceMemberBindingFlags, null, new Type[] { typeof(IdTokenFlow) }, null),
                    SerializeHandler = LoginFlowSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53b5748
        private static JsonPropertyInfo[] LoginFlowPropInit(JsonSerializerOptions options)
        {
            var properties = new JsonPropertyInfo[1];
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<IdTokenFlow>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(LoginFlow),
                Getter = obj => ((LoginFlow)obj).IdToken,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                PropertyName = "IdToken", JsonPropertyName = "IdToken",
                AttributeProviderFactory = () => typeof(LoginFlow).GetProperty("IdToken", InstanceMemberBindingFlags, null, typeof(IdTokenFlow), Array.Empty<Type>(), null),
            });
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x53a8b20
        private void LoginFlowSerializeHandler(Utf8JsonWriter writer, LoginFlow value)
        {
            if (value == null)
            {
                writer.WriteNullValue();
                return;
            }
            writer.WriteStartObject();
            writer.WritePropertyName(PropName_IdToken);
            IdTokenFlowSerializeHandler(writer, value.IdToken);
            writer.WriteEndObject();
        }

        // PORTED_RVA: 0x53b5bd0
        private static JsonParameterInfoValues[] LoginFlowCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues { Name = "IdToken", ParameterType = typeof(IdTokenFlow), Position = 0, IsNullable = false },
            };
        }

        // PORTED_RVA: 0x53b5ddc
        private JsonTypeInfo<long> Create_Int64(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<long>(options, out JsonTypeInfo<long> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<long>(options, JsonMetadataServices.Int64Converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x53b5f88
        private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<string>(options, out JsonTypeInfo<string> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        private static JsonPropertyInfo CreateFlowPropertyInfo(JsonSerializerOptions options)
        {
            return JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<LoginFlow>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(KefirIdCredentials),
                Getter = obj => ((KefirIdCredentials)obj).Flow,
                Setter = (obj, value) => ((KefirIdCredentials)obj).Flow = value,
                PropertyName = "Flow", JsonPropertyName = "flow",
                AttributeProviderFactory = () => typeof(KefirIdCredentials).GetProperty("Flow", InstanceMemberBindingFlags, null, typeof(LoginFlow), Array.Empty<Type>(), null),
            });
        }

        private static JsonPropertyInfo CreateNicknamePropertyInfo(JsonSerializerOptions options)
        {
            return JsonMetadataServices.CreatePropertyInfo(options, new JsonPropertyInfoValues<string>
            {
                IsProperty = true, IsPublic = true, IsVirtual = false, DeclaringType = typeof(KefirIdCredentials),
                Getter = obj => ((KefirIdCredentials)obj).Nickname,
                Setter = (obj, value) => ((KefirIdCredentials)obj).Nickname = value,
                PropertyName = "Nickname", JsonPropertyName = "nickname",
                AttributeProviderFactory = () => typeof(KefirIdCredentials).GetProperty("Nickname", InstanceMemberBindingFlags, null, typeof(string), Array.Empty<Type>(), null),
            });
        }

        // PORTED_RVA: 0x6718ba0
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

        // PORTED_RVA: 0x53b61b4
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

        // PORTED_RVA: 0x53b638c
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

        // PORTED_RVA: 0x53b6534
        public override JsonTypeInfo GetTypeInfo(Type type)
        {
            Options.TryGetTypeInfo(type, out JsonTypeInfo result);
            return result;
        }

        // PORTED_RVA: 0x53b6574
        JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (type == typeof(AppleSdkCredentials)) return Create_AppleSdkCredentials(options);
            if (type == typeof(GameCenterCredentials)) return Create_GameCenterCredentials(options);
            if (type == typeof(GameCenterLegacyCredentials)) return Create_GameCenterLegacyCredentials(options);
            if (type == typeof(GameCenterLegacyPacket)) return Create_GameCenterLegacyPacket(options);
            if (type == typeof(GameCenterTeamPacket)) return Create_GameCenterTeamPacket(options);
            if (type == typeof(GooglePlayCredentials)) return Create_GooglePlayCredentials(options);
            if (type == typeof(GoogleSdkCredentials)) return Create_GoogleSdkCredentials(options);
            if (type == typeof(HuaweiSdkCredentials)) return Create_HuaweiSdkCredentials(options);
            if (type == typeof(HuaweiSdkMigrationCredentials)) return Create_HuaweiSdkMigrationCredentials(options);
            if (type == typeof(IdTokenFlow)) return Create_IdTokenFlow(options);
            if (type == typeof(LoginFlow)) return Create_LoginFlow(options);
            if (type == typeof(long)) return Create_Int64(options);
            if (type == typeof(string)) return Create_String(options);
            return null;
        }
    }
}
