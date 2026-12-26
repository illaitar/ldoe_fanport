// PORTED_CLASS: Framework.Http.Context.LoginContext
using System;
using System.CodeDom.Compiler;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using Framework.Http.Dto.Error;
using Framework.Http.Dto.Request;
using Framework.Http.Dto.Response;

namespace Framework.Http.Context
{
    [GeneratedCode("System.Text.Json.SourceGeneration", "10.0.14.27113")]
    [JsonSerializable(typeof(Credentials))]
    [JsonSerializable(typeof(LoginResponse))]
    [JsonSerializable(typeof(LoginError))]
    [JsonSourceGenerationOptions]
    public class LoginContext : JsonSerializerContext, IJsonTypeInfoResolver
    {
        private JsonTypeInfo<LoginError> _LoginError;
        private JsonTypeInfo<LoginError.AuthorizationMessage> _AuthorizationMessage;
        private JsonTypeInfo<LoginError.DatabaseMessage> _DatabaseMessage;
        private JsonTypeInfo<Credentials> _Credentials;
        private JsonTypeInfo<LoginResponse> _LoginResponse;
        private static readonly JsonSerializerOptions s_defaultOptions;
        private static readonly JsonEncodedText PropName_message;
        private static readonly JsonEncodedText PropName_jwt;
        private static readonly JsonEncodedText PropName_auth_token;
        private static readonly JsonEncodedText PropName_new_user;

        // PORTED_RVA: 0x88d4a9c
        public JsonTypeInfo<LoginError> LoginError => _LoginError ??= (JsonTypeInfo<LoginError>)Options.GetTypeInfo(typeof(LoginError));

        // PORTED_RVA: 0x88d57f0
        public JsonTypeInfo<LoginError.AuthorizationMessage> AuthorizationMessage => _AuthorizationMessage ??= (JsonTypeInfo<LoginError.AuthorizationMessage>)Options.GetTypeInfo(typeof(LoginError.AuthorizationMessage));

        // PORTED_RVA: 0x88d6704
        public JsonTypeInfo<LoginError.DatabaseMessage> DatabaseMessage => _DatabaseMessage ??= (JsonTypeInfo<LoginError.DatabaseMessage>)Options.GetTypeInfo(typeof(LoginError.DatabaseMessage));

        // PORTED_RVA: 0x88d6aa4
        public JsonTypeInfo<Credentials> Credentials => _Credentials ??= (JsonTypeInfo<Credentials>)Options.GetTypeInfo(typeof(Credentials));

        // PORTED_RVA: 0x88d7644
        public JsonTypeInfo<LoginResponse> LoginResponse => _LoginResponse ??= (JsonTypeInfo<LoginResponse>)Options.GetTypeInfo(typeof(LoginResponse));

        // PORTED_RVA: 0x88d8760
        public static LoginContext Default { get; }

        // PORTED_RVA: 0x88d87b8
        protected override JsonSerializerOptions GeneratedSerializerOptions { get; } = s_defaultOptions;

        // PORTED_RVA: 0x88d8dd8
        static LoginContext()
        {
            s_defaultOptions = new JsonSerializerOptions
            {
                AllowOutOfOrderMetadataProperties = true,
            };
            Default = new LoginContext(new JsonSerializerOptions(s_defaultOptions));
            PropName_message = JsonEncodedText.Encode("message");
            PropName_jwt = JsonEncodedText.Encode("jwt");
            PropName_auth_token = JsonEncodedText.Encode("auth_token");
            PropName_new_user = JsonEncodedText.Encode("new_user");
        }

        // PORTED_RVA: 0x88d87c0
        public LoginContext(JsonSerializerOptions options) : base(options)
        {
        }

        // PORTED_RVA: 0x88d49c4
        private JsonTypeInfo<bool> Create_Boolean(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<bool>(options, out JsonTypeInfo<bool> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<bool>(options, JsonMetadataServices.BooleanConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d4b84
        private JsonTypeInfo<LoginError> Create_LoginError(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LoginError>(options, out JsonTypeInfo<LoginError> jsonTypeInfo))
            {
                JsonObjectInfoValues<LoginError> objectInfo = new JsonObjectInfoValues<LoginError>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = null,
                    PropertyMetadataInitializer = _ => LoginErrorPropInit(options),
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

        // PORTED_RVA: 0x88d4de0
        private static JsonPropertyInfo[] LoginErrorPropInit(JsonSerializerOptions options)
        {
            return Array.Empty<JsonPropertyInfo>();
        }

        // PORTED_RVA: 0x88d4e24
        private JsonTypeInfo<LoginError.Authorization> Create_Authorization(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LoginError.Authorization>(options, out JsonTypeInfo<LoginError.Authorization> jsonTypeInfo))
            {
                JsonObjectInfoValues<LoginError.Authorization> objectInfo = new JsonObjectInfoValues<LoginError.Authorization>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LoginError.Authorization((LoginError.AuthorizationMessage)args[0]),
                    PropertyMetadataInitializer = _ => AuthorizationPropInit(options),
                    ConstructorParameterMetadataInitializer = AuthorizationCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LoginError.Authorization).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(LoginError.AuthorizationMessage) }, null),
                    SerializeHandler = AuthorizationSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d5244
        private static JsonPropertyInfo[] AuthorizationPropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<LoginError.AuthorizationMessage> info0 = new JsonPropertyInfoValues<LoginError.AuthorizationMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(LoginError.Authorization),
                Converter = null,
                Getter = obj => ((LoginError.Authorization)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(LoginError.Authorization).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(LoginError.AuthorizationMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88d56dc
        private void AuthorizationSerializeHandler(Utf8JsonWriter writer, LoginError.Authorization value)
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

        // PORTED_RVA: 0x88d58d8
        private static JsonParameterInfoValues[] AuthorizationCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(LoginError.AuthorizationMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88d5a0c
        private JsonTypeInfo<LoginError.AuthorizationMessage> Create_AuthorizationMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LoginError.AuthorizationMessage>(options, out JsonTypeInfo<LoginError.AuthorizationMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(LoginError.AuthorizationMessage), new JsonStringEnumConverter<LoginError.AuthorizationMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LoginError.AuthorizationMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d5d38
        private JsonTypeInfo<LoginError.Database> Create_Database(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LoginError.Database>(options, out JsonTypeInfo<LoginError.Database> jsonTypeInfo))
            {
                JsonObjectInfoValues<LoginError.Database> objectInfo = new JsonObjectInfoValues<LoginError.Database>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LoginError.Database((LoginError.DatabaseMessage)args[0]),
                    PropertyMetadataInitializer = _ => DatabasePropInit(options),
                    ConstructorParameterMetadataInitializer = DatabaseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LoginError.Database).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(LoginError.DatabaseMessage) }, null),
                    SerializeHandler = DatabaseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d6158
        private static JsonPropertyInfo[] DatabasePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[1];
            JsonPropertyInfoValues<LoginError.DatabaseMessage> info0 = new JsonPropertyInfoValues<LoginError.DatabaseMessage>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(LoginError.Database),
                Converter = null,
                Getter = obj => ((LoginError.Database)obj).Message,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "Message",
                JsonPropertyName = "message",
                AttributeProviderFactory = () => typeof(LoginError.Database).GetProperty("Message", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(LoginError.DatabaseMessage), Array.Empty<Type>(), null),
            };
            properties[0] = JsonMetadataServices.CreatePropertyInfo(options, info0);
            properties[0].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88d65f0
        private void DatabaseSerializeHandler(Utf8JsonWriter writer, LoginError.Database value)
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

        // PORTED_RVA: 0x88d67ec
        private static JsonParameterInfoValues[] DatabaseCtorParamInit()
        {
            return new JsonParameterInfoValues[]
            {
                new JsonParameterInfoValues
                {
                    Name = "Message",
                    ParameterType = typeof(LoginError.DatabaseMessage),
                    Position = 0,
                    HasDefaultValue = false,
                    DefaultValue = null,
                    IsNullable = false,
                },
            };
        }

        // PORTED_RVA: 0x88d6920
        private JsonTypeInfo<LoginError.DatabaseMessage> Create_DatabaseMessage(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LoginError.DatabaseMessage>(options, out JsonTypeInfo<LoginError.DatabaseMessage> jsonTypeInfo))
            {
                JsonConverter converter = ExpandConverter(typeof(LoginError.DatabaseMessage), new JsonStringEnumConverter<LoginError.DatabaseMessage>(), options);
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<LoginError.DatabaseMessage>(options, converter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d6b8c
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

        // PORTED_RVA: 0x88d6fac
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

        // PORTED_RVA: 0x88d747c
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

        // PORTED_RVA: 0x88d7524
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

        // PORTED_RVA: 0x88d772c
        private JsonTypeInfo<LoginResponse> Create_LoginResponse(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<LoginResponse>(options, out JsonTypeInfo<LoginResponse> jsonTypeInfo))
            {
                JsonObjectInfoValues<LoginResponse> objectInfo = new JsonObjectInfoValues<LoginResponse>
                {
                    ObjectCreator = null,
                    ObjectWithParameterizedConstructorCreator = args => new LoginResponse((string)args[0], (bool)args[1]),
                    PropertyMetadataInitializer = _ => LoginResponsePropInit(options),
                    ConstructorParameterMetadataInitializer = LoginResponseCtorParamInit,
                    ConstructorAttributeProviderFactory = () => typeof(LoginResponse).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, new Type[] { typeof(string), typeof(bool) }, null),
                    SerializeHandler = LoginResponseSerializeHandler,
                };
                jsonTypeInfo = JsonMetadataServices.CreateObjectInfo(options, objectInfo);
                jsonTypeInfo.NumberHandling = JsonNumberHandling.Strict;
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x88d7b4c
        private static JsonPropertyInfo[] LoginResponsePropInit(JsonSerializerOptions options)
        {
            JsonPropertyInfo[] properties = new JsonPropertyInfo[2];
            JsonPropertyInfoValues<string> info0 = new JsonPropertyInfoValues<string>
            {
                IsProperty = true,
                IsPublic = true,
                IsVirtual = false,
                DeclaringType = typeof(LoginResponse),
                Converter = null,
                Getter = obj => ((LoginResponse)obj).AuthToken,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "AuthToken",
                JsonPropertyName = "auth_token",
                AttributeProviderFactory = () => typeof(LoginResponse).GetProperty("AuthToken", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(string), Array.Empty<Type>(), null),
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
                DeclaringType = typeof(LoginResponse),
                Converter = null,
                Getter = obj => ((LoginResponse)obj).NewUser,
                Setter = (obj, value) => throw new InvalidOperationException("Setting init-only properties is not supported in source generation mode."),
                IgnoreCondition = null,
                HasJsonInclude = false,
                IsExtensionData = false,
                NumberHandling = null,
                PropertyName = "NewUser",
                JsonPropertyName = "new_user",
                AttributeProviderFactory = () => typeof(LoginResponse).GetProperty("NewUser", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, null, typeof(bool), Array.Empty<Type>(), null),
            };
            properties[1] = JsonMetadataServices.CreatePropertyInfo(options, info1);
            properties[1].IsRequired = true;
            return properties;
        }

        // PORTED_RVA: 0x88d8400
        private void LoginResponseSerializeHandler(Utf8JsonWriter writer, LoginResponse value)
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

        // PORTED_RVA: 0x88d84c4
        private static JsonParameterInfoValues[] LoginResponseCtorParamInit()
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

        // PORTED_RVA: 0x88d8688
        private JsonTypeInfo<string> Create_String(JsonSerializerOptions options)
        {
            if (!TryGetTypeInfoForRuntimeCustomConverter<string>(options, out JsonTypeInfo<string> jsonTypeInfo))
            {
                jsonTypeInfo = JsonMetadataServices.CreateValueInfo<string>(options, JsonMetadataServices.StringConverter);
            }
            jsonTypeInfo.OriginatingResolver = this;
            return jsonTypeInfo;
        }

        // PORTED_RVA: 0x672ffe0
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

        // PORTED_RVA: 0x88d8840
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

        // PORTED_RVA: 0x88d5b90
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

        // PORTED_RVA: 0x88d8a18
        public override JsonTypeInfo GetTypeInfo(Type type)
        {
            Options.TryGetTypeInfo(type, out JsonTypeInfo result);
            return result;
        }

        // PORTED_RVA: 0x88d8a58
        JsonTypeInfo IJsonTypeInfoResolver.GetTypeInfo(Type type, JsonSerializerOptions options)
        {
            if (type == typeof(bool)) return Create_Boolean(options);
            if (type == typeof(LoginError)) return Create_LoginError(options);
            if (type == typeof(LoginError.Authorization)) return Create_Authorization(options);
            if (type == typeof(LoginError.AuthorizationMessage)) return Create_AuthorizationMessage(options);
            if (type == typeof(LoginError.Database)) return Create_Database(options);
            if (type == typeof(LoginError.DatabaseMessage)) return Create_DatabaseMessage(options);
            if (type == typeof(Credentials)) return Create_Credentials(options);
            if (type == typeof(LoginResponse)) return Create_LoginResponse(options);
            if (type == typeof(string)) return Create_String(options);
            return null;
        }
    }
}
