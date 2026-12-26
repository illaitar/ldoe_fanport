// PORTED_CLASS: Assets.Core.Models.Builder.BuilderDamageSnapshot
using System;
using System.Collections.Generic;
using Assets.Core.Any;
using Assets.Core.Models.Builder.Building;
using Extensions;

namespace Assets.Core.Models.Builder
{
    public sealed class BuilderDamageSnapshot : IBuilderDamageSnapshot
    {
        public const string JsonKey = "damaged_snapshot";
        public const string TypeName = "damaged";
        // PORTED_RVA: 0x5e7359c
        private static readonly string[] Sections = new string[]
        {
            "foundaments",
            "walls",
            "furnitures",
            "wall_decors"
        };

        private readonly Dictionary<string, HashSet<ValueTuple<int, int>>> _damaged = new Dictionary<string, HashSet<ValueTuple<int, int>>>();

        // PORTED_RVA: 0x5e71ee8
        private BuilderDamageSnapshot()
        {
        }

        // PORTED_RVA: 0x5e71f70
        public static IBuilderDamageSnapshot Take(Func<string, IEnumerable<IBuilding>> sectionBuildings)
        {
            BuilderDamageSnapshot snapshot = new BuilderDamageSnapshot();
            for (int i = 0; i < Sections.Length; i++)
            {
                string section = Sections[i];
                HashSet<ValueTuple<int, int>> set = snapshot.GetSection(section);
                foreach (IBuilding building in sectionBuildings(section))
                {
                    if (IsDamaged(building))
                    {
                        set.Add(new ValueTuple<int, int>(building.X, building.Y));
                    }
                }
            }
            return snapshot;
        }

        // PORTED_RVA: 0x5e72664
        public static IBuilderDamageSnapshot Parse(IDictionary<string, object> builderNode)
        {
            IDictionary<string, object> node = builderNode.TryGetNode("damaged_snapshot");
            if (node.GetString("type", string.Empty) != "damaged")
            {
                return EmptyBuilderDamageSnapshot.Instance;
            }

            BuilderDamageSnapshot snapshot = new BuilderDamageSnapshot();
            for (int i = 0; i < Sections.Length; i++)
            {
                string section = Sections[i];
                IList<object> list = node.GetObjectList(section);
                if (list.Count == 0)
                {
                    continue;
                }

                HashSet<ValueTuple<int, int>> set = snapshot.GetSection(section);
                for (int j = 0; j < list.Count; j++)
                {
                    List<int> coords = list.GetIntList(j);
                    if (coords.Count > 1)
                    {
                        set.Add(new ValueTuple<int, int>(coords[0], coords[1]));
                    }
                }
            }

            return snapshot;
        }

        // PORTED_RVA: 0x5e729b8
        public void Restore(Func<string, IEnumerable<IBuilding>> sectionBuildings)
        {
            for (int i = 0; i < Sections.Length; i++)
            {
                string section = Sections[i];
                HashSet<ValueTuple<int, int>> set = GetSection(section);
                List<IBuilding> buildings = new List<IBuilding>(sectionBuildings(section));
                foreach (IBuilding building in buildings)
                {
                    if (!set.Contains(new ValueTuple<int, int>(building.X, building.Y)) && IsDamaged(building))
                    {
                        building.Repair();
                    }
                }
            }
        }

        // PORTED_RVA: 0x5e72dc4
        public void Serialize(ISerializeWriter writer)
        {
            writer.NextValue();
            writer.WriteKey("damaged_snapshot");
            writer.WriteDictionaryStart();
            writer.WriteKeyValue("type", "damaged");
            for (int i = 0; i < Sections.Length; i++)
            {
                string section = Sections[i];
                HashSet<ValueTuple<int, int>> set = GetSection(section);
                if (set.Count != 0)
                {
                    writer.NextValue();
                    writer.WriteKey(section);
                    writer.WriteArrayStart();
                    bool first = true;
                    foreach (ValueTuple<int, int> pos in set)
                    {
                        if (!first)
                        {
                            writer.NextValue();
                        }
                        writer.WriteArrayStart();
                        writer.WriteValue(pos.Item1);
                        writer.NextValue();
                        writer.WriteValue(pos.Item2);
                        writer.WriteArrayEnd();
                        first = false;
                    }
                    writer.WriteArrayEnd();
                }
            }
            writer.WriteDictionaryEnd();
        }

        // PORTED_RVA: 0x5e72474
        private HashSet<ValueTuple<int, int>> GetSection(string section)
        {
            if (!_damaged.TryGetValue(section, out HashSet<ValueTuple<int, int>> set))
            {
                set = new HashSet<ValueTuple<int, int>>();
                _damaged[section] = set;
            }
            return set;
        }

        // PORTED_RVA: 0x5e72554
        private static bool IsDamaged(IBuilding building)
        {
            return building.IsBroken || building.IsDamaged;
        }
    }
}
