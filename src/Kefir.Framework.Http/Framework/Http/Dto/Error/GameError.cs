// PORTED_CLASS: Framework.Http.Dto.Error.GameError
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Framework.Http.Dto.Error
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "kind")]
    [JsonDerivedType(typeof(GameServer), "game_server")]
    [JsonDerivedType(typeof(Database), "database")]
    [JsonDerivedType(typeof(Deactivated), "deactivated")]
    public abstract class GameError : IEquatable<GameError>
    {
        public sealed class GameServer : GameError, IEquatable<GameServer>
        {
            // PORTED_RVA: 0x88b6f5c
            protected override Type EqualityContract => typeof(GameServer);

            // PORTED_RVA: 0x88b6fbc
            // PORTED_RVA: 0x88b6fc4
            [JsonPropertyName("message")]
            [JsonRequired]
            public GameServerMessage Message { get; set; }

            // PORTED_RVA: 0x88b6f4c
            public GameServer(GameServerMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88b6fcc
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("GameServer");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x88b70b4
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("Message = ");
                builder.Append(Message.ToString());
                return true;
            }

            // PORTED_RVA: 0x88b716c
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<GameServerMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88b71e8
            public override bool Equals(object obj)
            {
                return Equals(obj as GameServer);
            }

            // PORTED_RVA: 0x88b72e4
            public sealed override bool Equals(GameError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88b724c
            public bool Equals(GameServer other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<GameServerMessage>.Default.Equals(Message, other.Message);
                    }
                    return false;
                }
                return true;
            }
        }

        public sealed class Database : GameError, IEquatable<Database>
        {
            // PORTED_RVA: 0x88b7300
            protected override Type EqualityContract => typeof(Database);

            // PORTED_RVA: 0x88b7360
            // PORTED_RVA: 0x88b7368
            [JsonPropertyName("message")]
            [JsonRequired]
            public DatabaseMessage Message { get; set; }

            // PORTED_RVA: 0x88b72f0
            public Database(DatabaseMessage Message)
            {
                this.Message = Message;
            }

            // PORTED_RVA: 0x88b7370
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("Database");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x88b7458
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("Message = ");
                builder.Append(Message.ToString());
                return true;
            }

            // PORTED_RVA: 0x88b7510
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<DatabaseMessage>.Default.GetHashCode(Message);
            }

            // PORTED_RVA: 0x88b758c
            public override bool Equals(object obj)
            {
                return Equals(obj as Database);
            }

            // PORTED_RVA: 0x88b7688
            public sealed override bool Equals(GameError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88b75f0
            public bool Equals(Database other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<DatabaseMessage>.Default.Equals(Message, other.Message);
                    }
                    return false;
                }
                return true;
            }
        }

        public sealed class Deactivated : GameError, IEquatable<Deactivated>
        {
            // PORTED_RVA: 0x88b76a4
            protected override Type EqualityContract => typeof(Deactivated);

            // PORTED_RVA: 0x88b7704
            // PORTED_RVA: 0x88b770c
            [JsonPropertyName("reason")]
            [JsonRequired]
            public int Reason { get; set; }

            // PORTED_RVA: 0x88b7694
            public Deactivated(int Reason)
            {
                this.Reason = Reason;
            }

            // PORTED_RVA: 0x88b7714
            public override string ToString()
            {
                StringBuilder stringBuilder = new StringBuilder();
                stringBuilder.Append("Deactivated");
                stringBuilder.Append(" { ");
                if (PrintMembers(stringBuilder))
                {
                    stringBuilder.Append(' ');
                }
                stringBuilder.Append('}');
                return stringBuilder.ToString();
            }

            // PORTED_RVA: 0x88b77fc
            protected override bool PrintMembers(StringBuilder builder)
            {
                if (base.PrintMembers(builder))
                {
                    builder.Append(", ");
                }
                builder.Append("Reason = ");
                builder.Append(Reason.ToString());
                return true;
            }

            // PORTED_RVA: 0x88b7898
            public override int GetHashCode()
            {
                return base.GetHashCode() * -1521134295 + EqualityComparer<int>.Default.GetHashCode(Reason);
            }

            // PORTED_RVA: 0x88b7914
            public override bool Equals(object obj)
            {
                return Equals(obj as Deactivated);
            }

            // PORTED_RVA: 0x88b7a10
            public sealed override bool Equals(GameError other)
            {
                return Equals((object)other);
            }

            // PORTED_RVA: 0x88b7978
            public bool Equals(Deactivated other)
            {
                if ((object)this != other)
                {
                    if (base.Equals(other))
                    {
                        return EqualityComparer<int>.Default.Equals(Reason, other.Reason);
                    }
                    return false;
                }
                return true;
            }
        }

        [JsonConverter(typeof(JsonStringEnumConverter<GameServerMessage>))]
        public enum GameServerMessage
        {
            AuthorizationFailed = 0,
        }

        [JsonConverter(typeof(JsonStringEnumConverter<DatabaseMessage>))]
        public enum DatabaseMessage
        {
            UserNotFound = 0,
            Pool = 1,
            Other = 2,
        }

        // PORTED_RVA: 0x88b6c70
        protected virtual Type EqualityContract => typeof(GameError);

        // PORTED_RVA: 0x88b6cd0
        public override string ToString()
        {
            StringBuilder stringBuilder = new StringBuilder();
            stringBuilder.Append("GameError");
            stringBuilder.Append(" { ");
            if (PrintMembers(stringBuilder))
            {
                stringBuilder.Append(' ');
            }
            stringBuilder.Append('}');
            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x88b6db8
        protected virtual bool PrintMembers(StringBuilder builder)
        {
            return false;
        }

        // PORTED_RVA: 0x88b6dc0
        public override int GetHashCode()
        {
            return EqualityComparer<Type>.Default.GetHashCode(EqualityContract);
        }

        // PORTED_RVA: 0x88b6e34
        public override bool Equals(object obj)
        {
            return Equals(obj as GameError);
        }

        // PORTED_RVA: 0x88b6ebc
        public virtual bool Equals(GameError other)
        {
            if ((object)this != other)
            {
                if ((object)other != null)
                {
                    return EqualityContract == other.EqualityContract;
                }
                return false;
            }
            return true;
        }

        // PORTED_RVA: 0x88b6f44
        protected GameError()
        {
        }
    }
}
