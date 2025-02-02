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
                var path = GetSaveFilePath(i);

                if (File.Exists(path)) {
                    var text = File.ReadAllText(path);

                    saves[i] = JsonConvert.DeserializeObject<SaveData>(text);
                }
            }

            return saves;
        }

        public static IEnumerator<Routine> CreateSaveFileRoutine(SaveData saveData, int slotId) {
            EnsureSavesDirectoryExists();

            var path = GetSaveFilePath(slotId);

            var task = File.WriteAllTextAsync(path, JsonConvert.SerializeObject(saveData, Formatting.Indented));

            yield return Routine.WaitUntil(() => task.IsCompleted);
        }

        public static SettingsSaveData LoadSettings() {
            var path = GetSettingsFilePage();

            SettingsSaveData settingsData;

            if (File.Exists(path)) {
                settingsData = JsonConvert.DeserializeObject<SettingsSaveData>(File.ReadAllText(path));
            }
            else {
                settingsData = SettingsSaveData.CreateDefault();
                Routine.Run(SaveSettingsRoutine(settingsData));
            }

            return settingsData;
        }

        public static IEnumerator<Routine> SaveSettingsRoutine(SettingsSaveData settingsData) {
            var path = GetSettingsFilePage();

            var text = JsonConvert.SerializeObject(settingsData);

            var task = File.WriteAllTextAsync(path, JsonConvert.SerializeObject(settingsData, Formatting.Indented));

            yield return Routine.WaitUntil(() => task.IsCompleted);
        }

        private static string GetSaveFilePath(int id) => Path.Combine(SavesPath, $"slot-{id}.json");

        private static string GetSettingsFilePage() => Path.Combine(Application.persistentDataPath, $"settings.json");

        private static void EnsureSavesDirectoryExists() {
            if (!Directory.Exists(SavesPath)) {
                Directory.CreateDirectory(SavesPath);
            }
        }
    }
}
