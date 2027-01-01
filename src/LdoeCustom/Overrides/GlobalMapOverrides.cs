using System;
using System.Collections.Generic;
using static LdoeCustom.Overrides.ReferenceDictHelpers;

namespace LdoeCustom.Overrides
{
    internal static class GlobalMapOverrides
    {
        public static void Apply(IDictionary<string, object> repositories)
        {
            Dictionary<string, object> gmRoot = MaterializeSection(repositories, "global_maps");
            if (gmRoot == null || !gmRoot.TryGetValue("0", out object gm0Obj)
                || !(gm0Obj is Dictionary<string, object> gm0))
            {
                return;
            }

            if (gm0.TryGetValue("locations", out object locsObj) && locsObj is Dictionary<string, object> locs)
            {
                foreach (object locVal in locs.Values)
                {
                    if (!(locVal is Dictionary<string, object> locDict))
                    {
                        continue;
                    }
                    if (!locDict.TryGetValue("requirements", out object reqsObj)
                        || !(reqsObj is Dictionary<string, object> reqs))
                    {
                        continue;
                    }
                    List<string> toRemove = new List<string>();
                    foreach (string rk in reqs.Keys)
                    {
                        if (rk.StartsWith("level_", StringComparison.Ordinal)
                            || rk == "tutor_aircraft_required"
                            || rk == "tutor_return_home_required")
                        {
                            toRemove.Add(rk);
                        }
                    }
                    for (int i = 0; i < toRemove.Count; i++)
                    {
                        reqs.Remove(toRemove[i]);
                    }
                }
            }

            IDictionary<string, object> allReqs = MaterializeSectionShallow(repositories, "requirements");
            if (allReqs != null)
            {
                allReqs["tier_settlement"] = MakeDict("type", "false");
            }
            if (gm0.TryGetValue("locations", out object gmLocsObj2)
                && gmLocsObj2 is Dictionary<string, object> gmLocs2)
            {
                if (gmLocs2.TryGetValue("NewBase", out object nbObj)
                    && nbObj is Dictionary<string, object> nbDict
                    && nbDict.TryGetValue("requirements", out object nbReqObj)
                    && nbReqObj is Dictionary<string, object> nbReqs)
                {
                    nbReqs["new_base_access"] = MakeDict("type", "false");
                }
                if (gmLocs2.TryGetValue("Battler_Depot_Location", out object bdObj)
                    && bdObj is Dictionary<string, object> bdDict
                    && bdDict.TryGetValue("requirements", out object bdReqObj)
                    && bdReqObj is Dictionary<string, object> bdReqs)
                {
                    bdReqs["access_denied"] = MakeDict("type", "false");
                }
            }

            if (gm0.TryGetValue("events", out object eventsObj) && eventsObj is Dictionary<string, object> eventsDict)
            {
                if (eventsDict.TryGetValue("aircraft_tutor", out object acTutorObj) && acTutorObj is Dictionary<string, object> acTutor)
                {
                    acTutor["player_requirement"] = MakeDict("type", "false");
                }
            }

            if (gm0.TryGetValue("global_map_actions", out object gmaObj) && gmaObj is Dictionary<string, object> gma)
            {
                gma["work_requirement"] = MakeDict("type", "false");
            }

            gm0["min_speed"] = MakeDict(
                "type", "mult",
                "first", MakeDict("type", "sum", "amounts", new List<object>
                {
                    MakeDict("type", "resource", "resource", "global_map_walking_perk_1"),
                    MakeDict("type", "resource", "resource", "global_map_walking_perk_2"),
                    MakeDict("type", "single", "amount", 1.0)
                }),
                "second", MakeDict("type", "single", "amount", 0.048));

            const double RunSpeedMultiplier = 4.0;
            if (gm0.TryGetValue("max_speed", out object rawMaxSpeed)
                && rawMaxSpeed != null
                && !(rawMaxSpeed is IDictionary<string, object>))
            {
                double origMaxSpeed = Convert.ToDouble(rawMaxSpeed);
                if (origMaxSpeed > 0.0)
                {
                    gm0["max_speed"] = origMaxSpeed * RunSpeedMultiplier;
                }
            }
            gm0["seconds_per_energy"] = MakeDict("type", "single", "amount", 0.75);

            Dictionary<string, object> transports = MaterializeSection(repositories, "transports");
            if (transports != null)
            {
                foreach (object trObj in transports.Values)
                {
                    if (!(trObj is Dictionary<string, object> tr))
                    {
                        continue;
                    }
                    if (tr.TryGetValue("ride_speed", out object rsObj)
                        && rsObj != null
                        && !(rsObj is IDictionary<string, object>))
                    {
                        double origRide = Convert.ToDouble(rsObj);
                        if (origRide > 0.0)
                        {
                            tr["ride_speed"] = origRide * 3.0;
                        }
                    }
                }
            }

            if (gm0.TryGetValue("code_locations", out object clObj) && clObj is Dictionary<string, object> cl
                && cl.TryGetValue("bunker", out object bunkerObj) && bunkerObj is Dictionary<string, object> bunker)
            {
                bunker["period"] = 43200L;
            }
        }
    }
}
