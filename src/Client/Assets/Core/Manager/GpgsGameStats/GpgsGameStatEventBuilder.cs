// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder
namespace Assets.Core.Manager.GpgsGameStats
{
    public sealed class GpgsGameStatEventBuilder
    {
        private readonly string _eventName;
        private readonly global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty> _declared;
        private readonly global::System.Collections.Generic.Dictionary<string, object> _properties = new global::System.Collections.Generic.Dictionary<string, object>();

        // PORTED_RVA: 0x586833c
        public GpgsGameStatEventBuilder(string eventName, global::System.Collections.Generic.IReadOnlyList<global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty> declared)
        {
            _eventName = eventName;
            _declared = declared;
        }

        // PORTED_RVA: 0x5867a20
        public global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder Add(string name, string value)
        {
            return Add(name, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.String, value);
        }

        // PORTED_RVA: 0x586847c
        public global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder Add(string name, long value)
        {
            return Add(name, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.Int64, value);
        }

        // PORTED_RVA: 0x58684c4
        public global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder Add(string name, double value)
        {
            return Add(name, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.Double, value);
        }

        // PORTED_RVA: 0x5867a2c
        public global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder Add(string name, bool value)
        {
            return Add(name, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.Bool, value);
        }

        // PORTED_RVA: 0x586850c
        public global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent Build()
        {
            return new global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEvent(_eventName, _properties);
        }

        // PORTED_RVA: 0x58683f4
        private global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatEventBuilder Add(string name, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType type, object value)
        {
            if (IsDeclared(name, type))
            {
                _properties[name] = value;
            }

            return this;
        }

        // PORTED_RVA: 0x5868570
        private bool IsDeclared(string name, global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType type)
        {
            if (_declared == null)
            {
                return false;
            }

            for (int i = 0; i < _declared.Count; i++)
            {
                if (_declared[i].Name == name)
                {
                    return _declared[i].Type == type;
                }
            }

            return false;
        }
    }
}
