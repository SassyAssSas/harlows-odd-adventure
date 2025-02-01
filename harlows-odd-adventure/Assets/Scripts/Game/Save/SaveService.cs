using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Bluename.Saves {
    public static class SaveService {
        private static readonly string SavesPath = Path.Combine($"{Application.persistentDataPath}", "Saves");

        public static SaveData[] LoadSaveFiles() {
            EnsureSavesDirectoryExists();

            var saves = new SaveData[16];

            for (int i = 0; i < saves.Length; i++) {
                var path = Path.Combine(SavesPath, $"slot-{i}.json");

                if (File.Exists(path)) {
                    var text = File.ReadAllText(path);

                    saves[i] = JsonConvert.DeserializeObject<SaveData>(text);
                }
            }

            return saves;
        }

        public static IEnumerator<Routine> CreateSaveFileRoutine(SaveData saveData, int slot) {
            EnsureSavesDirectoryExists();

            var path = Path.Combine(SavesPath, $"slot-{slot}.json");

            var task = File.WriteAllTextAsync(path, JsonConvert.SerializeObject(saveData, Formatting.Indented));

            yield return Routine.WaitUntil(() => task.IsCompleted);
        }

        public static void SaveSettings() {
            
        }

        private static void EnsureSavesDirectoryExists() {
            if (!Directory.Exists(SavesPath)) {
                Directory.CreateDirectory(SavesPath);
            }
        }
    }
}
