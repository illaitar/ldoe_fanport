// PORTED_CLASS: Assets.Core.Models.Location.Spawners.BuilderRoomSpawnerGuard
using System;
using System.Collections.Generic;

namespace Assets.Core.Models.Location.Spawners
{
    public static class BuilderRoomSpawnerGuard
    {
        // PORTED_RVA: 0x5d14d9c
        public static void EnsureUsable(string locationId, Dictionary<string, ISpawnerDescription> spawners, bool isBuilderDisabled, int gridSizeX, int gridSizeZ)
        {
            if (spawners == null || spawners.Count == 0)
            {
                return;
            }
            foreach (KeyValuePair<string, ISpawnerDescription> kvp in spawners)
            {
                if (kvp.Value is BuilderRoomSpawnerDescription)
                {
                    if (isBuilderDisabled)
                    {
                        throw new Exception(DisabledBuilderMessage(locationId, kvp.Key));
                    }
                    if (gridSizeX <= 0 || gridSizeZ <= 0)
                    {
                        throw new Exception(EmptyGridMessage(locationId, kvp.Key, gridSizeX, gridSizeZ));
                    }
                }
            }
        }

        // PORTED_RVA: 0x5d1502c
        private static string DisabledBuilderMessage(string locationId, string spawnerId)
        {
            return "Локация '" + locationId + "', спавнер '" + spawnerId + "': тип 'builder_room' спавнит по комнатам билдера, а у этой локации билдер выключен — в секции 'builder' стоит 'disable_builder'. Комнат в такой локации не бывает, спавнить некуда, поэтому References не собираются и проект не запустится. Поправь одно из двух: убери у локации 'disable_builder', либо поменяй тип спавнера на 'circle', 'rect' или 'point'.";
        }

        // PORTED_RVA: 0x5d15170
        private static string EmptyGridMessage(string locationId, string spawnerId, int gridSizeX, int gridSizeZ)
        {
            return "Локация '" + locationId + "', спавнер '" + spawnerId + "': тип 'builder_room' спавнит по комнатам билдера, но сетка билдера у этой локации пустая — " + gridSizeX + " на " + gridSizeZ + " клеток, комнату в ней не построить. References не собираются и проект не запустится, пока это так. Проверь у локации 'chunks_count_x', 'chunks_count_z', 'chunk_border' и 'grid_border', либо поменяй тип спавнера на 'circle', 'rect' или 'point'.";
        }
    }
}
