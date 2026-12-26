using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Assets.Core.Manager.ConnectionInitializers
{
    public sealed class HuaweiMigrationSettings : IEquatable<HuaweiMigrationSettings>
    {
        private Type EqualityContract => typeof(HuaweiMigrationSettings);

        public bool HuaweiSilentMigration { get; set; }
        public bool UseHuaweiSdkMigrationEndpoint { get; set; }

        public HuaweiMigrationSettings(bool HuaweiSilentMigration, bool UseHuaweiSdkMigrationEndpoint)
        {
            this.HuaweiSilentMigration = HuaweiSilentMigration;
            this.UseHuaweiSdkMigrationEndpoint = UseHuaweiSdkMigrationEndpoint;
        }

        public override string ToString()
        {
            StringBuilder builder = new StringBuilder();
            builder.Append("HuaweiMigrationSettings");
            builder.Append(" { ");
            if (PrintMembers(builder))
            {
                builder.Append(' ');
            }
            builder.Append('}');
            return builder.ToString();
        }

        private bool PrintMembers(StringBuilder builder)
        {
            RuntimeHelpers.EnsureSufficientExecutionStack();
            builder.Append("HuaweiSilentMigration = ");
            builder.Append(HuaweiSilentMigration.ToString());
            builder.Append(", UseHuaweiSdkMigrationEndpoint = ");
            builder.Append(UseHuaweiSdkMigrationEndpoint.ToString());
            return true;
        }

        public static bool operator !=(HuaweiMigrationSettings left, HuaweiMigrationSettings right)
        {
            return !(left == right);
        }

        public static bool operator ==(HuaweiMigrationSettings left, HuaweiMigrationSettings right)
        {
            return (object)left == right || (left != null && left.Equals(right));
        }

        public override int GetHashCode()
        {
            unchecked
            {
                return (EqualityComparer<Type>.Default.GetHashCode(EqualityContract) * -1521134295
                    + EqualityComparer<bool>.Default.GetHashCode(HuaweiSilentMigration)) * -1521134295
                    + EqualityComparer<bool>.Default.GetHashCode(UseHuaweiSdkMigrationEndpoint);
            }
        }

        public override bool Equals(object obj)
        {
            return Equals(obj as HuaweiMigrationSettings);
        }

        public bool Equals(HuaweiMigrationSettings other)
        {
            return (object)this == other
                || (other != null
                    && EqualityContract == other.EqualityContract
                    && EqualityComparer<bool>.Default.Equals(HuaweiSilentMigration, other.HuaweiSilentMigration)
                    && EqualityComparer<bool>.Default.Equals(UseHuaweiSdkMigrationEndpoint, other.UseHuaweiSdkMigrationEndpoint));
        }

        private HuaweiMigrationSettings(HuaweiMigrationSettings original)
        {
            HuaweiSilentMigration = original.HuaweiSilentMigration;
            UseHuaweiSdkMigrationEndpoint = original.UseHuaweiSdkMigrationEndpoint;
        }

        public void Deconstruct(out bool HuaweiSilentMigration, out bool UseHuaweiSdkMigrationEndpoint)
        {
            HuaweiSilentMigration = this.HuaweiSilentMigration;
            UseHuaweiSdkMigrationEndpoint = this.UseHuaweiSdkMigrationEndpoint;
        }
    }
}
