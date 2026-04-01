using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Harlow.Global.Saves;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    public class SaveManager : MonoBehaviour {
        private Player _player;
        private AudioPlayer _audioPlayer;
        private GameData _gameData;
        private SessionModel _sessionModel;
        private SettingsModel _settingsModel;
        private PartyManager _partyManger;
        private RoomManager _roomManager;
        private EncounterStarter _encounterStarter;
        private CameraBehaviour _camera;
        private NavigationMenu _navigationMenu;

        [Inject]
        private void Construct(
            Player player,
            AudioPlayer audioPlayer,
            GameData gameData,
            SessionModel sessionModel,
            SettingsModel settingsModel,
            PartyManager partyManager,
            RoomManager roomManager,
            EncounterStarter encounterStarter,
            CameraBehaviour camera,
            NavigationMenu navigationMenu
        ) {
            _player = player;
            _audioPlayer = audioPlayer;
            _gameData = gameData;
            _sessionModel = sessionModel;
            _settingsModel = settingsModel;
            _partyManger = partyManager;
            _roomManager = roomManager;
            _encounterStarter = encounterStarter;
            _camera = camera;
            _navigationMenu = navigationMenu;
        }

        public IEnumerator<Routine> AddCompletedMainStoryAchievement() {
            var container = new HeapContainer<AchievementsFile>();
            
            yield return Routine.WaitForSubroutine(SaveService.LoadAchievementsFileRoutine(container));

            container.Value.CompletedMainStory = true;

            yield return Routine.WaitForSubroutine(SaveService.SaveAchievementsRoutine(container.Value));
        }

        public IEnumerator<Routine> AddCompletedExtraStageAchievement() {
            var container = new HeapContainer<AchievementsFile>();

            yield return Routine.WaitForSubroutine(SaveService.LoadAchievementsFileRoutine(container));

            container.Value.CompletedExtraStage = true;

            yield return Routine.WaitForSubroutine(SaveService.SaveAchievementsRoutine(container.Value));
        }

        public IEnumerator<Routine> UpdateSettingsFileFromCurrentSettingsRoutine() {
            var settings = CreateSettingsFileFromCurrentSettings();

            yield return Routine.WaitForSubroutine(SaveService.SaveSettingsRoutine(settings));
        }

        public SettingsFile CreateSettingsFileFromCurrentSettings() {
            return new SettingsFile() { // Fullscreen isn't getting saved since the game tradinionally starts in windowed mode
                AutoRun = _settingsModel.AutoRun.Value,
                MusicVolume = _settingsModel.MusicVolume.Value,
                SfxVolume = _settingsModel.SfxVolume.Value,
                VoiceVolume = _settingsModel.VoiceVolume.Value,
                WindowScale = _settingsModel.WindowScale.Value,
                TTSVoiceDubbing = _settingsModel.TTSVoiceDubbing.Value
            };
        }

        public IEnumerator<Routine> UpdateSaveFileFromCurrentSessionRoutine(int slotId) {
            var save = CreateSaveFileFromCurrentSession();

            yield return Routine.WaitForSubroutine(SaveService.CreateSaveFileRoutine(save, slotId));
        }

        public SaveFile CreateSaveFileFromCurrentSession() {
            var timePlayed = DateTime.UtcNow - _sessionModel.SessionStartDateTime;

            var seconds = _sessionModel.PreSessionPlaytimeSeconds + (int)timePlayed.TotalSeconds % 60;
            var minutes = _sessionModel.PreSessionPlaytimeMinutes + (int)timePlayed.TotalMinutes;

            var file = new SaveFile() {
                Gold = _sessionModel.Gold,
                Kills = _sessionModel.Kills,
                PlayerPositionX = _player.RawPosition.x,
                PlayerPositionY = _player.RawPosition.y,
                RoomId = _sessionModel.CurrentRoom.Id,
                RoomBoundsId = _sessionModel.CurrentRoomBoundsId,
                PlaytimeMinutes = minutes,
                PlaytimeSeconds = seconds,

                FoodItems = _sessionModel.FoodItems.Select(p => new SaveFile.ItemAmount(p.Item.Id, p.Amount)).ToArray(),
                EquipmentItems = _sessionModel.EquipmentItems.Select(p => new SaveFile.ItemAmount(p.Item.Id, p.Amount)).ToArray(),
                KeyItems = _sessionModel.KeyItems.Select(p => new SaveFile.ItemAmount(p.Item.Id, p.Amount)).ToArray(),

                KilledStageTrafficCone = _sessionModel.KilledStageTrafficCone,
                KilledStageCamera = _sessionModel.KilledStageCamera,

                KilledDiningRoomTrashcan = _sessionModel.KilledDiningRoomTrashcan,
                KilledDiningRoomCamera = _sessionModel.KilledDiningRoomCamera,

                KilledBoneZoneCamera = _sessionModel.KilledBoneZoneCamera,
                InteractedBoneZoneStageSteal = _sessionModel.InteractedBoneZoneStageSteal,
                InteractedBoneZoneStickyNote = _sessionModel.InteractedBoneZoneStickyNote,

                KilledKitchenCamera = _sessionModel.KilledKitchenCamera,
                KilledKitchenTrashcan = _sessionModel.KilledKitchenTrashcan,

                KilledLobbyCamera = _sessionModel.KilledLobbyCamera,
                KilledLobbyTrashcan = _sessionModel.KilledLobbyTrashcan,

                KilledMenRestroomCamera = _sessionModel.KilledMenRestroomCamera,

                KilledArcadeCornerCamera = _sessionModel.KilledArcadeCornerCamera,
                KilledArcadeCornerTrashcan = _sessionModel.KilledArcadeCornerTrashcan,

                KilledLeftHallwayCamera = _sessionModel.KilledLeftHallwayCamera,
                KilledLeftHallwayTrashcan = _sessionModel.KilledLeftHallwayTrashcan,

                KilledRightVentCamera = _sessionModel.KilledRightVentCamera,
                HitRightVentRegretTrigger = _sessionModel.HitRightVentRegretTrigger,
                HitRightVentSusTrigger = _sessionModel.HitRightVentSusTrigger,

                TalkedToAsriel = _sessionModel.TalkedToAsriel,
                TalkedToChara = _sessionModel.TalkedToChara,

                WasKnifeBoxOpened = _sessionModel.WasKnifeBoxOpened,
                WasToySpearBoxOpened = _sessionModel.WasToySpearBoxOpened,
                WasJamburgersBoxOpened = _sessionModel.WasJamburgersBoxOpened,
                PartyMembers = _sessionModel.PartyMembers.Select(characterModel => new SaveFile.PartyMember() {
                    CharacterId = characterModel.Config.Id,
                    Health = characterModel.Health,
                    Mana = characterModel.Mana,
                    Experience = characterModel.Experience,
                    WeaponId = characterModel.WeaponSlot.TryGetEquipment(out Equipment weapon) ? weapon.Id : -1,
                    ArmorId = characterModel.ArmorSlot.TryGetEquipment(out Equipment armor) ? armor.Id : -1,
                    ShieldId = characterModel.ShieldSlot.TryGetEquipment(out Equipment shield) ? shield.Id : -1,
                    BoostId = characterModel.BoostSlot.TryGetEquipment(out BoostItem boost) ? boost.Id : -1
                }).ToArray(),
            };

            file.GenerateHash();

            return file;
        }

        public IEnumerator<Routine> InitializeSessionRoutine(int saveFileId, bool fadeInBackgroundMusic = false, bool changeBackgroundMusic = true) {
            var settings = new HeapContainer<SettingsFile>();

            yield return Routine.WaitForSubroutine(SaveService.LoadSettingsFileRoutine(settings));

            SaveFile save;
            if (saveFileId == -1) {
                save = GetNewSaveFile();
            }
            else {
                var loadedSave = SaveService.LoadSaveFile(saveFileId);

                if (!loadedSave.Checksum() && !loadedSave.FoundEaster) {
                    save = GetLostWorldSaveFile();
                    loadedSave.FoundEaster = true;
                    loadedSave.GenerateHash();

                    yield return Routine.WaitForSubroutine(SaveService.CreateSaveFileRoutine(loadedSave, saveFileId));
                }
                else {
                    save = loadedSave;
                }
            }

            ValidateSettingsFile(settings);

            InitializeSessionModel(save);
            InitializePlayer(save);
            InitializeCamera(save);
            InitializePartyManager(save);
            InitializeAudioPlayer(settings);

            _navigationMenu.UpdateMinuatureStatsDisplay();

            yield return Routine.WaitForSubroutine(InitializeRoomManagerRoutine(save, fadeInBackgroundMusic, changeBackgroundMusic));
        }

        private IEnumerator<Routine> InitializeRoomManagerRoutine(SaveFile save, bool fadeInBackgroundMusic, bool chageBackgroundMusic) {
            yield return Routine.WaitForSubroutine(_roomManager.SetActiveRoomRoutine(_gameData.Rooms[save.RoomId], false, fadeInBackgroundMusic, chageBackgroundMusic));
        }
        
        private void ValidateSettingsFile(SettingsFile settings) {
            settings.MusicVolume = Mathf.Clamp(settings.MusicVolume, 0, 100);
            settings.VoiceVolume = Mathf.Clamp(settings.VoiceVolume, 0, 100);
            settings.SfxVolume = Mathf.Clamp(settings.SfxVolume, 0, 100);

            var resolutionsAmount = Screen.currentResolution.height / 480;

            settings.WindowScale = Mathf.Clamp(settings.WindowScale, 1, resolutionsAmount + 1);

            settings.FpsMode = Mathf.Clamp(settings.FpsMode, 0, 2);
        }

        private void InitializeCamera(SaveFile save) {
            var playerPosition = new Vector2(save.PlayerPositionX, save.PlayerPositionY);

            if (save.RoomBoundsId >= _gameData.Rooms[save.RoomId].Bounds.Length) {
                Debug.LogWarning("Room bounds id was out of range. Falling back to 0.");
                save.RoomBoundsId = 0;
            }

            _camera.Bounds = _gameData.Rooms[save.RoomId].Bounds[save.RoomBoundsId];
            _camera.SetPosition(playerPosition);
        }

        private void InitializePartyManager(SaveFile save) {
            _partyManger.RemoveFollowers();

            var length = Math.Min(3, save.PartyMembers.Length);

            for (int i = 1; i < length; i++) {
                var character = _gameData.Characters[save.PartyMembers[i].CharacterId];

                _partyManger.AddFollower(character);
            }

            _partyManger.WarpToPlayer();
        }

        private void InitializeAudioPlayer(SettingsFile settings) {
            _audioPlayer.StopAllSounds();

            _audioPlayer.SetSoundTypeVolume(SoundType.Music, settings.MusicVolume / 100f);
            _audioPlayer.SetSoundTypeVolume(SoundType.SFX, settings.SfxVolume / 100f);
            _audioPlayer.SetSoundTypeVolume(SoundType.Voice, settings.VoiceVolume / 100f);
        }

        private void InitializePlayer(SaveFile save) {
            _player.Warp(new Vector2(save.PlayerPositionX, save.PlayerPositionY));
            _player.FaceDirection(Vector2.down);
            _player.SetCharacterConfig(_gameData.Characters[save.PartyMembers[0].CharacterId]);
        }

        private void InitializeSessionModel(SaveFile save) {
            _sessionModel.Reset();

            _sessionModel.PreSessionPlaytimeMinutes = save.PlaytimeMinutes;
            _sessionModel.PreSessionPlaytimeSeconds = save.PlaytimeSeconds;
            _sessionModel.SessionStartDateTime = DateTime.UtcNow;

            _sessionModel.Gold.Value = save.Gold;
            _sessionModel.Kills.Value = save.Kills;
            _sessionModel.CurrentRoom = _gameData.Rooms[save.RoomId];
            _sessionModel.CurrentRoomBoundsId = save.RoomBoundsId;

            foreach (var pair in save.FoodItems) {
                _sessionModel.FoodItems.Add(_gameData.FoodItems[pair.ItemId], pair.Amount);
            }

            foreach (var pair in save.EquipmentItems) {
                _sessionModel.EquipmentItems.Add(_gameData.Equipment[pair.ItemId], pair.Amount);
            }

            foreach (var pair in save.KeyItems) {
                _sessionModel.KeyItems.Add(_gameData.KeyItems[pair.ItemId], pair.Amount);
            }

            _sessionModel.KilledStageCamera = save.KilledStageCamera;
            _sessionModel.KilledStageTrafficCone = save.KilledStageTrafficCone;

            _sessionModel.KilledDiningRoomCamera = save.KilledDiningRoomCamera;
            _sessionModel.KilledDiningRoomTrashcan = save.KilledDiningRoomTrashcan;

            _sessionModel.KilledBoneZoneCamera = save.KilledBoneZoneCamera;
            _sessionModel.InteractedBoneZoneStageSteal = save.InteractedBoneZoneStageSteal;
            _sessionModel.InteractedBoneZoneStickyNote = save.InteractedBoneZoneStickyNote;

            _sessionModel.KilledKitchenCamera = save.KilledKitchenCamera;
            _sessionModel.KilledKitchenTrashcan = save.KilledKitchenTrashcan;

            _sessionModel.KilledLobbyCamera = save.KilledLobbyCamera;
            _sessionModel.KilledLobbyTrashcan = save.KilledLobbyTrashcan;

            _sessionModel.KilledMenRestroomCamera = save.KilledMenRestroomCamera;

            _sessionModel.KilledArcadeCornerCamera = save.KilledArcadeCornerCamera;
            _sessionModel.KilledArcadeCornerTrashcan = save.KilledArcadeCornerTrashcan;

            _sessionModel.KilledLeftHallwayCamera = save.KilledLeftHallwayCamera;
            _sessionModel.KilledLeftHallwayTrashcan = save.KilledLeftHallwayTrashcan;

            _sessionModel.KilledRightVentCamera = save.KilledRightVentCamera;
            _sessionModel.HitRightVentRegretTrigger = save.HitRightVentRegretTrigger;
            _sessionModel.HitRightVentSusTrigger = save.HitRightVentSusTrigger;

            _sessionModel.TalkedToChara = save.TalkedToChara;
            _sessionModel.TalkedToAsriel = save.TalkedToAsriel;

            _sessionModel.WasKnifeBoxOpened = save.WasKnifeBoxOpened;
            _sessionModel.WasJamburgersBoxOpened = save.WasJamburgersBoxOpened;
            _sessionModel.WasToySpearBoxOpened = save.WasToySpearBoxOpened;

            var length = Math.Min(3, save.PartyMembers.Length);

            for (int i = 0; i < length; i++) {
                var character = _gameData.Characters[save.PartyMembers[i].CharacterId];
                var partyMember = save.PartyMembers[i];

                var characterModel = new CharacterModel(character) {
                    Health = partyMember.Health,
                    Mana = partyMember.Mana,
                    Experience = partyMember.Experience
                };

                if (TryGetEquipment(partyMember.WeaponId, out Equipment weapon)) {
                    if (!characterModel.WeaponSlot.TrySetEquipment(weapon)) {
                        Debug.LogWarning("Couldn't load weapon from save file.");
                    }
                }

                if (TryGetEquipment(partyMember.ArmorId, out Equipment armor)) {
                    if (!characterModel.ArmorSlot.TrySetEquipment(armor)) {
                        Debug.LogWarning("Couldn't load armor from save file.");
                    }
                }

                if (TryGetEquipment(partyMember.ShieldId, out Equipment shield)) {
                    if (!characterModel.ShieldSlot.TrySetEquipment(shield)) {
                        Debug.LogWarning("Couldn't load shield from save file.");
                    }
                }

                if (TryGetEquipment(partyMember.BoostId, out Equipment boost)) {
                    if (!characterModel.BoostSlot.TrySetEquipment(boost)) {
                        Debug.LogWarning("Couldn't load boost from save file.");
                    }
                }

                _sessionModel.PartyMembers.Add(characterModel);
            }
        }

        private bool TryGetEquipment(int gameDataId, out Equipment equipment) {
            if (gameDataId < 0) {
                equipment = null;
                return false;
            }

            equipment = _gameData.Equipment[gameDataId];
            return true;
        }

        private SaveFile GetNewSaveFile() {
            return new SaveFile() {
                Gold = 0,
                PlayerPositionX = 0f,
                PlayerPositionY = 1.5f,
                PlaytimeMinutes = 0,
                RoomId = 0,
                PartyMembers = new SaveFile.PartyMember[] {
                    new() {
                        CharacterId = 0,
                        WeaponId = -1,
                        ArmorId = -1,
                        ShieldId = -1,
                        BoostId = -1,
                        Health = 20,
                        Mana = 100,
                        Experience = 0
                    }
                }
            };
        }

        private SaveFile GetLostWorldSaveFile() {
            return new SaveFile() {
                Gold = 0,
                PlayerPositionX = 0f,
                PlayerPositionY = 0f,
                PlaytimeMinutes = 0,
                RoomId = 10,
                PartyMembers = new SaveFile.PartyMember[] {
                    new() {
                        CharacterId = 4,
                        WeaponId = -1,
                        ArmorId = -1,
                        ShieldId = -1,
                        BoostId = -1,
                        Health = 20,
                        Mana = 100,
                        Experience = 0
                    }
                }
            };
        }
    }
}
