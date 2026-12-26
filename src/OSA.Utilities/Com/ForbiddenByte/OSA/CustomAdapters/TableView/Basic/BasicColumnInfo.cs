// PORTED_CLASS: Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic.BasicColumnInfo
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

namespace Com.ForbiddenByte.OSA.CustomAdapters.TableView.Basic
{
    public class BasicColumnInfo : global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.IColumnInfo
    {
        private string _Name;
        private float _Size = -1f;

        public string Name
        {
            // PORTED_RVA: 0x904b5ec
            get => _Name;
            // PORTED_RVA: 0x904b5f4
            set
            {
                if (_Name == value)
                    return;
                _Name = value;
                ReconstructDisplayName();
            }
        }

        public string DisplayName { get; set; }
        public global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueType ValueType { get; private set; }
        public global::System.Type EnumValueType { get; private set; }

        // PORTED_RVA: 0x904b6b4
        public float Size
        {
            get => _Size;
        }

        // PORTED_RVA: 0x904b6bc
        public BasicColumnInfo(string name, global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueType valueType, global::System.Type enumValueType = default, global::System.Nullable<float> customSize = default)
        {
            ValueType = valueType;
            EnumValueType = enumValueType;
            if (customSize.HasValue)
                _Size = customSize.Value;
            Name = name;
        }

        // PORTED_RVA: 0x904b658
        private void ReconstructDisplayName()
        {
            DisplayName = ConstructColumnDisplayName(_Name, ValueType, EnumValueType);
        }

        // PORTED_RVA: 0x904b778
        public static string ConstructColumnDisplayName(string name, global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueType valueType, global::System.Type enumValueType = default)
        {
            string typeStr = valueType == global::Com.ForbiddenByte.OSA.CustomAdapters.TableView.TableValueType.ENUMERATION
                ? "ENUM <i>" + (enumValueType == null ? "<Unknown>" : enumValueType.Name) + "</i>"
                : valueType.ToString();
            return name + "\n<color=#00000070><size=12>" + typeStr + "</size></color>";
        }
    }
}
