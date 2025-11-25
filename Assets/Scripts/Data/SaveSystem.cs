using UnityEngine;
using System.IO;

namespace TurboDrift.Data
{
    public static class SaveSystem
    {
        private static string SavePath => Path.Combine(Application.persistentDataPath, "playerdata.json");

        public static void Save(PlayerData data)
        {
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(SavePath, json);
            Debug.Log($"Game Saved to {SavePath}");
        }

        public static PlayerData Load()
        {
            if (File.Exists(SavePath))
            {
                string json = File.ReadAllText(SavePath);
                return JsonUtility.FromJson<PlayerData>(json);
            }
            else
            {
                Debug.Log("No save file found, creating new.");
                return new PlayerData();
            }
        }
    }
}
