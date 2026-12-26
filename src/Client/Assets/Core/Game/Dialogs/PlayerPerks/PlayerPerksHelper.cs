// PORTED_CLASS: Assets.Core.Game.Dialogs.PlayerPerks.PlayerPerksHelper
#pragma warning disable 0067, 0108, 0114, 0169, 0414, 0649, 0809, 1591

using System.Collections.Generic;
using Assets.Core.Models.PlayerPerks;
using Assets.Core.Models.Randoms;
using Assets.Core.Models.Users;

namespace Assets.Core.Game.Dialogs.PlayerPerks
{
	public static class PlayerPerksHelper
	{
		// PORTED_RVA: 0x4edec88
		public static List<string> GetLevelUpPerkIds(Player player, global::Assets.Core.Models.PlayerPerks.PlayerPerks perks, IRandomModel random)
		{
			List<string> result = new List<string>();
			List<KeyValuePair<double, List<string>>> groups = new List<KeyValuePair<double, List<string>>>();
			double totalWeight = GetAvailablePerkIds(player, perks, groups);
			for (int i = 0; i < 3; i++)
			{
				float roll = random.GetValue01();
				double acc = 0.0;
				for (int j = 0; j < groups.Count; j++)
				{
					KeyValuePair<double, List<string>> group = groups[j];
					if (j == groups.Count - 1 || (acc += group.Key) / totalWeight >= roll)
					{
						int idx = random.FromRange(0, group.Value.Count, true);
						result.Add(group.Value[idx]);
						group.Value.RemoveAt(idx);
						if (group.Value.Count == 0)
						{
							totalWeight -= group.Key;
							groups.RemoveAt(j);
						}
						break;
					}
				}
			}
			return result;
		}

		// PORTED_RVA: 0x4edf024
		public static double GetAvailablePerkIds(Player player, global::Assets.Core.Models.PlayerPerks.PlayerPerks perks, List<KeyValuePair<double, List<string>>> groups)
		{
			double totalWeight = 0.0;
			foreach (PlayerPerkGroup group in perks.Descriptions.Groups.Values)
			{
				List<string> availableIds = new List<string>();
				foreach (string perkId in group.Perks)
				{
					PlayerPerk perk = perks[perkId];
					if (perk.CurrentGradeIndex < perk.Description.Grades.Count - 1)
					{
						availableIds.Add(perkId);
					}
				}
				if (availableIds.Count >= 1)
				{
					double weight = player.References.Amounts[group.WeightAmountId].Amount.Generate(player);
					if (weight > 0.0)
					{
						totalWeight += weight;
						groups.Add(new KeyValuePair<double, List<string>>(weight, availableIds));
					}
				}
			}
			return totalWeight;
		}

		// PORTED_RVA: 0x4edf6b8
		public static int GetAvailablePerksCount(global::Assets.Core.Models.PlayerPerks.PlayerPerks perks)
		{
			HashSet<string> availableIds = new HashSet<string>();
			foreach (PlayerPerkGroup group in perks.Descriptions.Groups.Values)
			{
				foreach (string perkId in group.Perks)
				{
					PlayerPerk perk = perks[perkId];
					if (perk.CurrentGradeIndex < perk.Description.Grades.Count - 1 && !availableIds.Contains(perkId))
					{
						availableIds.Add(perkId);
					}
				}
			}
			return availableIds.Count;
		}
	}
}
