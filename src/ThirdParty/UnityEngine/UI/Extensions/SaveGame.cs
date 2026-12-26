// PORTED_CLASS: UnityEngine.UI.Extensions.SaveGame
using System;
using System.Collections.Generic;

namespace UnityEngine.UI.Extensions
{
    [Serializable]
    public class SaveGame
    {
        public string savegameName = "New SaveGame";
        public List<SceneObject> sceneObjects = new List<SceneObject>();

        // PORTED_RVA: 0x957b510
        public SaveGame()
        {
        }

        // PORTED_RVA: 0x957b5bc
        public SaveGame(string s, List<SceneObject> list)
        {
            savegameName = s;
            sceneObjects = list;
        }
    }
}
