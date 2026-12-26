// PORTED_CLASS: Client.Utils.TestsCameraScreenShot
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Assets.Core.Game.Battle;
using Assets.Core.Manager;
using UnityEngine;
using Utils;

namespace Client.Utils
{
    public static class TestsCameraScreenShot
    {
        // PORTED_RVA: 0x48e455c
        public static async void TakeScreenShots(IList<Vector3> positions)
        {
            BattleController battleController = (BattleController)GameManager.Instance.GameSceneManager.CurrentScene.SceneController;
            Camera locationCamera = battleController.CameraSystemController.LocationCamera;
            Vector2Int resolution = GameManager.Instance.OutputController.CurrentResolution;
            long screenshotTime = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
            battleController.CameraSystemController.enabled = false;
            for (int i = 0; i < positions.Count; i++)
            {
                await TakeScreenShot(locationCamera, resolution.y, resolution.x, positions[i], string.Format("screenshot_{0}_{1}", screenshotTime, i));
            }
            battleController.CameraSystemController.enabled = true;
        }

        // PORTED_RVA: 0x48e4604
        private static async Task TakeScreenShot(Camera camera, int width, int height, Vector3 position, string fileName)
        {
            camera.transform.position = position;
            Texture2D texture2D = await CameraScreenShot.TakeScreenShotAsync(camera, width, height);
            await CameraScreenShot.SaveScreenShotToFileAsync(texture2D, GetScreenShotPath(fileName));
            global::UnityEngine.Object.Destroy(texture2D);
        }

        // PORTED_RVA: 0x48e4734
        private static string GetScreenShotPath(string fileName)
        {
            string text = "screenshot_" + fileName + ".png";
            string text2 = Application.persistentDataPath + "/Screenshots/" + text;
            string directoryName = Path.GetDirectoryName(text2);
            if (!Directory.Exists(directoryName))
            {
                Directory.CreateDirectory(directoryName);
            }
            return text2;
        }
    }
}
