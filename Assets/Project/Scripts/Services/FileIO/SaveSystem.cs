using UnityEngine;
using System.IO;
using System;

namespace Game.Services.FileIO
{
    public class SaveSystem
    {
        static readonly string subfolder = "fileio";
        static readonly string fileExtension = "json";

        public void Save<T>(string key, T data, bool debug = false)
        {
            string path = $"{Application.persistentDataPath}/{subfolder}";

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            string fullPath = $"{path}/{key}.{fileExtension}";

            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(fullPath, json);

                if (debug) Debug.Log($"[S] {data} to {fullPath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[S] failed: {e.Message}");
            }
        }

        public T Load<T>(string key, T defaultValue, bool debug = false)
        {
            string path = $"{Application.persistentDataPath}/{subfolder}/{key}.{fileExtension}";

            if (!File.Exists(path))
            {
                if (debug) Debug.LogWarning($"[L] failed. File not found at {path}");
                return defaultValue;
            }

            try
            {
                string json = File.ReadAllText(path);
                T data = JsonUtility.FromJson<T>(json);

                if (debug) Debug.Log($"[L] {data} from {path}");

                return data;
            }
            catch (Exception e)
            {
                Debug.LogError($"[L] failed: {e.Message}");
                return defaultValue;
            }
        }
    }
}