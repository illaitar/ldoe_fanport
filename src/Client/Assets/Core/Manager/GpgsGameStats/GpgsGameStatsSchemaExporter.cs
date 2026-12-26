// PORTED_CLASS: Assets.Core.Manager.GpgsGameStats.GpgsGameStatsSchemaExporter
namespace Assets.Core.Manager.GpgsGameStats
{
    public static class GpgsGameStatsSchemaExporter
    {
        // PORTED_RVA: 0x588cc28
        public static string BuildCsv(global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventSourceDescription>> sources)
        {
            global::System.Text.StringBuilder stringBuilder = new global::System.Text.StringBuilder();
            stringBuilder.Append("Event Name,Property Name,Property Type\n");
            foreach (global::System.Collections.Generic.KeyValuePair<string, global::Assets.Core.Manager.GpgsGameStats.IGpgsGameStatEventSourceDescription> pair in sources)
            {
                if (pair.Value?.Properties == null)
                {
                    continue;
                }

                foreach (global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatProperty property in pair.Value.Properties)
                {
                    stringBuilder.Append(pair.Key).Append(',').Append(property.Name).Append(',').Append(ToCsvType(property.Type)).Append('\n');
                }
            }

            return stringBuilder.ToString();
        }

        // PORTED_RVA: 0x588d32c
        private static string ToCsvType(global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType type)
        {
            return type switch
            {
                global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.Int64 => "INT64",
                global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.Double => "DOUBLE",
                global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.String => "STRING",
                global::Assets.Core.Manager.GpgsGameStats.GpgsGameStatPropertyType.Bool => "BOOL",
                _ => "STRING"
            };
        }
    }
}
