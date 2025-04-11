using UnityEngine;
using System.IO;
using System;

namespace Game.Services.FileIO
{
    public class SaveSystem
    {
        static readonly string subfolder = "fileio";
        static readonly string fileExtension = "json";

        [Serializable]
        private class PrimitiveWrapper<T>
        {
            public T value;
            public PrimitiveWrapper(T value)
            {
                this.value = value;
            }
        }

        public void Save<T>(string key, T data, bool debug = false)
        {
            string path = $"{Application.persistentDataPath}/{subfolder}";

            if (!Directory.Exists(path))
                Directory.CreateDirectory(path);

            string fullPath = $"{path}/{key}.{fileExtension}";

            try
            {
                // Prüfen ob primitiver Datentyp
                object dataToSave = data;

                if (typeof(T).IsPrimitive || data is string)
                {
                    dataToSave = new PrimitiveWrapper<T>(data);
                }

                string json = JsonUtility.ToJson(dataToSave, true);
                File.WriteAllText(fullPath, json);

                if (debug)
                    Debug.Log($"[SaveSystem] Saved '{key}' to {fullPath}\n{json}");
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Failed to save '{key}' at {fullPath}\n{e}");
            }
        }

        public T Load<T>(string key, T defaultData, bool debug = false)
        {
            string path = $"{Application.persistentDataPath}/{subfolder}/{key}.{fileExtension}";

            if (!File.Exists(path))
            {
                if (debug)
                    Debug.LogWarning($"No save found for {key}, returning default data.");
                return defaultData;
            }

            string json = File.ReadAllText(path);

            if (debug)
                Debug.Log($"Loaded: {path}\n{json}");

            if (IsPrimitiveOrString(typeof(T)))
            {
                PrimitiveWrapper<T> wrapper = JsonUtility.FromJson<PrimitiveWrapper<T>>(json);
                return wrapper.value;
            }
            else
            {
                return JsonUtility.FromJson<T>(json);
            }
        }
        private bool IsPrimitiveOrString(Type type)
        {
            return type.IsPrimitive || type == typeof(string);
        }
    }
}