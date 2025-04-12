using UnityEngine;
using System.IO;
using System;
using Newtonsoft.Json;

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
                object dataToSave = data;

                if (IsPrimitiveOrString(typeof(T)))
                {
                    dataToSave = new PrimitiveWrapper<T>(data);
                }

                string json = JsonConvert.SerializeObject(dataToSave, Formatting.Indented);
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
            string fullPath = $"{Application.persistentDataPath}/{subfolder}/{key}.{fileExtension}";

            if (!File.Exists(fullPath))
            {
                if (debug)
                    Debug.LogWarning($"No save found for {key}, returning default data.");
                return defaultData;
            }

            try
            {
                string json = File.ReadAllText(fullPath);

                if (debug)
                    Debug.Log($"Loaded: {fullPath}\n{json}");

                if (IsPrimitiveOrString(typeof(T)))
                {
                    PrimitiveWrapper<T> wrapper = JsonConvert.DeserializeObject<PrimitiveWrapper<T>>(json);
                    return wrapper.value;
                }
                else
                {
                    return JsonConvert.DeserializeObject<T>(json);
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"[SaveSystem] Failed to load '{key}' at {fullPath}\n{e}");
                return defaultData;
            }
        }

        private bool IsPrimitiveOrString(Type type)
        {
            return type.IsPrimitive || type == typeof(string);
        }
    }
}