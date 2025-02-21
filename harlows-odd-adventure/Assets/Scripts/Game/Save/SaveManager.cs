using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Violoncello.Bluename.Encounters;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename.Saves {
    public class SaveManager : MonoBehaviour {
        private Player _player;
        private AudioPlayer _audioPlayer;
        private GameData _gameData;
        private SessionModel _sessionModel;
        private PartyManager _partyManger;
        private RoomManager _roomManager;
        private EncounterStarter _encounterStarter;
        private CameraBehaviour _camera;

        public int LastLoadedSaveFile { get; private set; } = -1;

        [Inject]
        private void Construct(
            Player player,
            AudioPlayer audioPlayer,
            GameData gameData,
            SessionModel sessionModel,
            PartyManager partyManager,
            RoomManager roomManager,
            EncounterStarter encounterStarter,
            CameraBehaviour camera
        ) {
            _player = player;
            _audioPlayer = audioPlayer;
            _gameData = gameData;
            _sessionModel = sessionModel;
            _partyManger = partyManager;
            _roomManager = roomManager;
            _encounterStarter = encounterStarter;
            _camera = camera;
        }

        public SaveFile CreateSessionSaveFile() {
            var timePlayed = DateTime.UtcNow - _sessionModel.SessionStartDateTime;

            var seconds = (int)timePlayed.TotalSeconds % 60;
            var minutes = (int)timePlayed.TotalMinutes;

            return new SaveFile() {
                Gold = _sessionModel.Gold,
                PlayerPositionX = _player.RawPosition.x,
                PlayerPositionY = _player.RawPosition.y,
                RoomId = _sessionModel.CurrentRoom.Id,
                PlaytimeMinutes = minutes,
                PlaytimeSeconds = seconds,
                KilledStageTrafficCone = _sessionModel.KilledStageTrafficCone,
                KilledDiningRoomTrashcan = _sessionModel.KilledDiningRoomTrashcan,
                PartyMembers = _sessionModel.PartyMembers.Select(characterModel => new SaveFile.PartyMember() {
                    CharacterId = characterModel.Config.Id,
                    Health = characterModel.Health,
                    Mana = characterModel.Mana,
                    Experience = characterModel.Experience,
                    WeaponId = characterModel.Weapon != null ? characterModel.Weapon.Id : -1,
                    ArmorId = characterModel.Armor != null ? characterModel.Armor.Id : -1,
                    ShieldId = characterModel.Shield != null ? characterModel.Shield.Id : -1,
                    BoostId = characterModel.Boost != null ? characterModel.Boost.Id : -1,
                }).ToArray(),
            };
        }

        public IEnumerator<Routine> ReinitializeSession() {
            yield return Routine.WaitForSubroutine(InitializeSessionRoutine(LastLoadedSaveFile));
        }

        public IEnumerator<Routine> InitializeSessionRoutine(int saveFileId) {
            var settings = SaveService.LoadSettingsFile();
            var save = saveFileId != -1
                ? SaveService.LoadSaveFile(saveFileId)
                : CreateNewSaveFile();

            LastLoadedSaveFile = saveFileId;

            InitializeSessionModel(save);
            InitializePlayer(save, settings);
            InitializeCamera(save);
            InitializePartyManager(save);
            InitializeAudioPlayer(settings);

            _encounterStarter.ResetWalkedDistanceCounter();

            yield return Routine.WaitForSubroutine(InitializeRoomManagerRoutine(save));
        }

        private IEnumerator<Routine> InitializeRoomManagerRoutine(SaveFile save) {
            yield return Routine.WaitForSubroutine(_roomManager.SetActiveRoomRoutine(_gameData.Rooms[save.RoomId], false));
        }

        private void InitializeCamera(SaveFile save) {
            var playerPosition = new Vector2(save.PlayerPositionX, save.PlayerPositionY);
            var bounds = _gameData.Rooms[save.RoomId].Bounds
                                                     .Where(b => b.Contains(playerPosition))
                                                     .Last();

            _camera.Bounds = bounds;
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
            _audioPlayer.SetSoundTypeVolume(SoundType.SFX, settings.SoundVolume / 100f);
            _audioPlayer.SetSoundTypeVolume(SoundType.Voice, settings.VoiceVolume / 100f);
        }

        private void InitializePlayer(SaveFile save, SettingsFile settings) {
            _player.SetRawPosition(new Vector2(save.PlayerPositionX, save.PlayerPositionY));
            _player.AutoRun = settings.AutoRun;
        }

        private void InitializeSessionModel(SaveFile save) {
            _sessionModel.Reset();

            _sessionModel.PreSessionPlaytimeMinutes = save.PlaytimeMinutes;
            _sessionModel.PreSessionPlaytimeSeconds = save.PlaytimeSeconds;
            _sessionModel.SessionStartDateTime = DateTime.UtcNow;

            _sessionModel.Gold = save.Gold;
            _sessionModel.CurrentRoom = _gameData.Rooms[save.RoomId];

            var length = Math.Min(3, save.PartyMembers.Length);

            for (int i = 0; i < length; i++) {
                var character = _gameData.Characters[save.PartyMembers[i].CharacterId];
                var partyMember = save.PartyMembers[i];

                _sessionModel.PartyMembers.Add(new(character) {
                    Health = partyMember.Health,
                    Mana = partyMember.Mana,
                    Experience = partyMember.Experience,
                    Weapon = partyMember.WeaponId != -1 ? _gameData.Equipment[partyMember.WeaponId] : null,
                    Armor = partyMember.ArmorId != -1 ? _gameData.Equipment[partyMember.ArmorId] : null,
                    Shield = partyMember.ShieldId != -1 ? _gameData.Equipment[partyMember.ShieldId] : null,
                    Boost = partyMember.BoostId != -1 ? _gameData.Equipment[partyMember.BoostId] : null,
                });
            }
        }

        private SaveFile CreateNewSaveFile() {
            return new SaveFile() {
                Gold = 0,
                PlayerPositionX = 0f,
                PlayerPositionY = 2.3f,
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
    }
}
