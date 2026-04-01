using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public abstract class EncounterStrategy : ScriptableObject {
        [field: Header("Music")]
        [field: SerializeField]
        public SoundConfig MusicBuildup { get; private set; }

        [field: SerializeField]
        public SoundConfig MusicLoop { get; private set; }

        [field: Header("Flavor Text")]
        [field: SerializeField, TextArea]
        public string FirstText { get; private set; }

        [field: SerializeField, TextArea]
        public string[] FlavorText { get; private set; }

        [field: SerializeField]
        public int GuaranteedFleeingMinLevel { get; private set; }

        [field: Header("Background")]
        [field: SerializeField]
        public Sprite Background { get; private set; }

        [field: SerializeField]
        public bool OverrideRoomBackground { get; private set; }

        [field: Header("Start Enemy Skill Points")]
        [field: SerializeField]
        public int MinStartEnemySkillPoints { get; private set; }

        [field: SerializeField]
        public int MaxStartEnemySkillPoints { get; private set; }

        [field: Header("Per Turn Enemy Skill Points")]
        [field: SerializeField]
        public int MinEnemySkillPointsPerTurn { get; private set; }

        [field: SerializeField]
        public int MaxEnemySkillPointsPerTurn { get; private set; }
        
        [field: Header("Drops")]
        [field: SerializeField]
        public ItemDropTable ItemDropTable { get; private set; }

        protected SessionModel SessionModel { get; private set; }
        protected AudioPlayer AudioPlayer { get; private set; }

        protected EncounterView View { get; private set; } 
        protected EncounterModel Model { get; private set; }

        protected PlayerTurnState PlayerTurnState { get; private set; }
        protected EnemyTurnState EnemyTurnState { get; private set; }

        public bool Fleeable { get; private set; }
        public bool IsInitialized { get; private set; }

        public void Initialize(EncounterView view, EncounterModel model, PlayerTurnState playerTurnState, EnemyTurnState enemyTurnState, SessionModel sessionModel, AudioPlayer audioPlayer) {
            View = view;
            Model = model;
            PlayerTurnState = playerTurnState;
            EnemyTurnState = enemyTurnState;
            SessionModel = sessionModel;
            AudioPlayer = audioPlayer;
        }

        public IEnumerator<Routine> PerformRoutine(HeapContainer<EncounterResult> result, bool fleeable, CancellationToken cancellationToken = default) {
            Fleeable = fleeable;

            var previousMainCamera = Camera.main;
            previousMainCamera.enabled = false;
            View.Camera.enabled = true;

            var musicCancellationTokenSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
            var previousBackgroundMusicName = AudioPlayer.CurrentBackgroundMusicName;

            SwitchMusic(musicCancellationTokenSource.Token);

            // Starting
            InitializeModel();
            InitializeView();
            Initialize();

            View.Cover.Hide(0.5f);

            yield return Routine.WaitForSubroutine(OnPerformRoutine(result, cancellationToken));

            // Finishing
            musicCancellationTokenSource.Cancel();
            musicCancellationTokenSource.Dispose();

            yield return Routine.WaitForSubroutine(View.Cover.ShowRoutine(0.5f));

            yield return Routine.WaitForSeconds(0.2f);

            ResetView();
            Model.Reset();

            if (result != EncounterResult.Defeat) {
                AudioPlayer.StopBackgroundMusic();
                AudioPlayer.SetBackgroundMusic(previousBackgroundMusicName);
            }

            View.Camera.enabled = false;
            previousMainCamera.enabled = true;
        }
        
        private void SwitchMusic(CancellationToken cancellationToken) {
            if (MusicBuildup != null) {
                AudioPlayer.SetSoundVolume(MusicBuildup.Name, 1f);
                AudioPlayer.SetSoundVolume(MusicLoop.Name, 1f);
                Routine.Run(AudioPlayer.PlayBuildupAndLoopBackgroundMusicRoutine(MusicBuildup.Name, MusicLoop.Name, cancellationToken));
            }
            else {
                AudioPlayer.SetBackgroundMusic(MusicLoop.Name);
                AudioPlayer.SetBackgroundMusicVolume(1f);
                AudioPlayer.PlayBackgroundMusic();
            }            
        }

        private void InitializeView() {
            View.Textbox.Show();
            View.Textbox.SetSizeToDefault();
            View.Textbox.SetPositionToDefault();

            View.Background.sprite = OverrideRoomBackground
                ? Background
                : SessionModel.CurrentRoom.EncounterBackground;

            View.TensionPointsBar.SetValue(Model.RoundTensionPoints, false);

            View.FleeButton.ButtonEnabled = Fleeable;

            // Spawning enemies
            var enemies = GetEnemies();

            for (int i = 0; i < enemies.Count; i++) {
                var enemy = enemies[i];

                View.SpawnEnemy(i, enemy.Position, enemy.Config);
                View.SpawnEffectIconGroupOnEnemyFixedId(i, i);

                Model.Enemies.Add(i, new EnemyModel(enemy.Config, enemy.Priority, enemy.Level));
            }
            
            View.BottomInfoPanel.UpdateContent();
        }

        private void InitializeModel() {
            Model.Encounter = this;
            Model.EnemySkillPoints = Random.Range(MinStartEnemySkillPoints, MaxStartEnemySkillPoints + 1);
            Model.TensionPoints = 0;

            for (int i = 0; i < SessionModel.PartyMembers.Count; i++) {
                Model.PartyMembers.Add(new(SessionModel.PartyMembers[i]));
            }
            
            foreach (var member in SessionModel.PartyMembers) {
                if (member.BoostSlot.TryGetEquipment(out BoostItem boost)) {
                    Model.TensionPoints += boost.StartTensionPointsAddition;
                }
            }
        }

        private void ResetView() {
            View.DespawnAllEffectIconGroups();
            View.DespawnAllEnemies();
            View.BottomInfoPanel.ClearEffects();
            View.BottomInfoPanel.DisableTargets();
        }
        
        protected virtual IEnumerator<Routine> OnPerformRoutine(HeapContainer<EncounterResult> result, CancellationToken cancellationToken) {
            var turnResult = new HeapContainer<EncounterTurnResult>();

            var turn = 0;

            while (!cancellationToken.IsCancellationRequested) {
                yield return Routine.WaitForSubroutine(PlayerTurnState.PerformRoutine(this, turn, turnResult, cancellationToken));

                if (turnResult.Value.FinishedEncounter) {
                    result.Value = turnResult.Value.EncounterResult;
                    break;
                }

                yield return Routine.WaitForSubroutine(EnemyTurnState.PerformRoutine(this, GetEnemyActions(), turn, turnResult, cancellationToken));

                if (turnResult.Value.FinishedEncounter) {
                    result.Value = turnResult.Value.EncounterResult;
                    break;
                }

                turn++;
            }
        }

        protected bool IsFleeingGuaranteedThisTurn() {
            if (SessionModel.PartyMembers.Any(c => c.Level >= GuaranteedFleeingMinLevel)) {
                return true;
            }

            return Model.FleeAttempts > 0 && SessionModel.PartyMembers.Any(c => c.TryGetEquipmentByType(EquipmentType.Boost, out Equipment equipment) && equipment is BoostItem boost && boost.EnableGuaranteedFleeAbility);
        }

        protected virtual void Initialize() {
            
        }

        public virtual bool AllowFlee() {
            if (IsFleeingGuaranteedThisTurn()) {
                return true;
            }
            else {
                return RandomEx.Roll(Mathf.Clamp01(0.5f + (Model.FleeAttempts * 0.1f)));
            }
        }
        
        public virtual string GetFirstText() {
            return FirstText;
        }
        
        public virtual string GetFlavorText() {
            if (FlavorText?.Length > 0) {
                return FlavorText[Random.Range(0, FlavorText.Length)];
            }

            return FirstText;
        }

        public abstract EnemyActions GetEnemyActions();
        public abstract IReadOnlyList<Enemy> GetEnemies();
        
        [System.Serializable]
        public class Enemy {
            [field: SerializeField]
            public EnemyConfig Config { get; private set; }

            [field: SerializeField]
            public int Level { get; private set; }

            [field: SerializeField]
            public Vector2 Position { get; private set; }
            public Vector3 Position3D => (Vector3)Position;

            [field: SerializeField]
            public int Priority { get; private set; }
        }
    }
}
