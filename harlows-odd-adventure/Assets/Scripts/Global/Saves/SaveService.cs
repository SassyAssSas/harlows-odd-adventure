using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Global.Saves {
    public static class SaveService {
        private static readonly string SavesPath = Path.Combine($"{Application.persistentDataPath}", "Saves");

        private const int saveFilesAmount = 16;

        public static bool AnySaveFiles() {
            EnsureSavesDirectoryExists();

            for (int i = 0; i < saveFilesAmount; i++) {
                var path = GetSaveFilePath(i);

                if (File.Exists(path)) {
                    return true;
                }
            }

            return false;
        }

        public static SaveFile[] LoadSaveFiles() {
            EnsureSavesDirectoryExists();

            var saves = new SaveFile[saveFilesAmount];

            for (int i = 0; i < saves.Length; i++) {
                var path = GetSaveFilePath(i);

                if (File.Exists(path)) {
                    var text = File.ReadAllText(path);

                    saves[i] = JsonConvert.DeserializeObject<SaveFile>(text);
                }
            }

            return saves;
        }

        public static SaveFile LoadSaveFile(int id) {
            EnsureSavesDirectoryExists();

            var path = GetSaveFilePath(id);

            if (File.Exists(path)) {
                var text = File.ReadAllText(path);

                return JsonConvert.DeserializeObject<SaveFile>(text);
            }
            else {
                throw new System.Exception("Save file not found.");
            }
        }


        public static IEnumerator<Routine> CreateSaveFileRoutine(SaveFile saveData, int slotId) {
            EnsureSavesDirectoryExists();

            var path = GetSaveFilePath(slotId);

            var task = File.WriteAllTextAsync(path, JsonConvert.SerializeObject(saveData, Formatting.Indented));

            yield return Routine.WaitUntil(() => task.IsCompleted);
        }

        public static IEnumerator<Routine> LoadSettingsFileRoutine(HeapContainer<SettingsFile> settingsFile) {
            var path = GetSettingsFilePath();

            SettingsFile settingsData;

            if (File.Exists(path)) {
                settingsData = JsonConvert.DeserializeObject<SettingsFile>(File.ReadAllText(path));
            }
            else {
                settingsData = GetNewSettingsFile();

                yield return Routine.WaitForSubroutine(SaveSettingsRoutine(settingsData));
            }

            settingsFile.Value = settingsData;
        }

        public static IEnumerator<Routine> SaveSettingsRoutine(SettingsFile settingsData) {
            var path = GetSettingsFilePath();

            var text = JsonConvert.SerializeObject(settingsData);
            
            var task = File.WriteAllTextAsync(path, JsonConvert.SerializeObject(settingsData, Formatting.Indented));

            yield return Routine.WaitUntil(() => task.IsCompleted);
        }

        private static string GetSaveFilePath(int id) => Path.Combine(SavesPath, $"slot-{id}.json");

        private static string GetSettingsFilePath() => Path.Combine(Application.persistentDataPath, $"settings.json");

        private static void EnsureSavesDirectoryExists() {
            if (!Directory.Exists(SavesPath)) {
                Directory.CreateDirectory(SavesPath);
            }
        }

        private static SettingsFile GetNewSettingsFile() {
            var highestNativeResolution = Screen.resolutions.Last();
            var highestWindowScale = highestNativeResolution.height / 480;

            return new() {
                AutoRun = false,
                MusicVolume = 100,
                SfxVolume = 100,
                VoiceVolume = 100,
                WindowScale = highestWindowScale,
                TTSVoiceDubbing = true
            };
        }
    }
}
