using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class EncounterRunner : MonoBehaviour {
        [Inject]
        private AudioPlayer _audioPlayer;

        [SerializeField]
        private PlayerData _playerData;

        [SerializeField]
        private Textbox _textbox;

        [SerializeField]
        private Camera _camera;

        [SerializeField]
        private Cover _cover;

        [SerializeField]
        private RectTransform _soul;

        [Header("Button Selectors")]
        [SerializeField]
        private ButtonSelector _actionButtonSelector;

        [SerializeField]
        private ButtonSelector _fightButtonSelector;

        [SerializeField]
        private EncounterInfoDisplay _infoDisplay;

        [Header("Enemies")]
        [SerializeField]
        private SpriteRenderer _enemyPrefab;

        [SerializeField]
        private Enemy _ruinsEnemy;

        [SerializeField]
        private Enemy _snowdinEnemy;

        [SerializeField]
        private Enemy _waterfallEnemy;

        [SerializeField]
        private Enemy _hotlandEnemy;

        [SerializeField]
        private Enemy _coreEnemy;

        [Header("Sounds")]
        [SerializeField]
        private SoundConfig _textSfx;

        private SpriteRenderer[] spawnedEnemies;
        private EnemyData[] enemiesData;

        public IEnumerator<Routine> RunEncounterRoutine(Encounter encounter, CancellationToken cancellationToken) {
            _camera.enabled = true;

            _cover.Hide(0.5f);

            _audioPlayer.Play(encounter.Music.Name);

            SpawnEnemies(encounter);

            _infoDisplay.UpdateContent();

            var finishEncounter = false;

            while (!cancellationToken.IsCancellationRequested && !finishEncounter) {
                var charactersSelectedAction = 0;

                var actionButtonConfirmedSelection = new HeapContainer<bool>();
                var actionButtonSelectedId = new HeapContainer<int>();

                CancellationTokenSource displayLineCts = null;

                var selectedActions = new List<(int action, Vector2Int specific)>(3);

                while (!cancellationToken.IsCancellationRequested && charactersSelectedAction < _playerData.PartyMembers.Count) {
                    _infoDisplay.SetSelectedCharacter(charactersSelectedAction);

                    displayLineCts ??= CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);

                    Routine.Run(_textbox.DisplayLineRoutine(new DialogueLine("* Traffic Cone ALPHA appeared!", 25, SoundMode.Repeat, _textSfx), false, displayLineCts.Token));

                    yield return Routine.WaitForSubroutine(_actionButtonSelector.SelectButtonRoutine(actionButtonConfirmedSelection, actionButtonSelectedId, cancellationToken, canBeCancelled: charactersSelectedAction != 0));

                    if (!actionButtonConfirmedSelection) {
                        charactersSelectedAction--;
                        continue;
                    }

                    displayLineCts.Cancel();
                    displayLineCts.Dispose();
                    displayLineCts = null;

                    var specificActionConfirmedSelection = new HeapContainer<bool>();

                    yield return actionButtonSelectedId.Value switch {
                        0 => Routine.WaitForSubroutine(SelectFightActionRoutine(specificActionConfirmedSelection, cancellationToken)),
                        1 => Routine.WaitForSubroutine(SelectSkillActionRoutine(specificActionConfirmedSelection, cancellationToken)),
                        2 => Routine.WaitForSubroutine(SelectItemActionRoutine(specificActionConfirmedSelection, cancellationToken)),
                        3 => Routine.WaitForSubroutine(SelectDefendActionRoutine(specificActionConfirmedSelection, cancellationToken)),
                        4 => Routine.WaitForSubroutine(SelectFleeActionRoutine(specificActionConfirmedSelection, cancellationToken)),
                        _ => throw new NotImplementedException($"Unhandled action button id: {actionButtonSelectedId.Value}")
                    };

                    if (!specificActionConfirmedSelection) {
                        continue;
                    }

                    if (actionButtonSelectedId.Value == 4) { // Ugly ass mfer
                        finishEncounter = true;
                        break;
                    }

                    charactersSelectedAction++;

                    yield return Routine.NextFrame();
                }

                yield return Routine.NextFrame();
            }

            _audioPlayer.Stop("mus-battle-alpha-cone");

            yield return Routine.WaitForSubroutine(_cover.ShowRoutine(0.5f));
            yield return Routine.WaitForSeconds(0.2f);

            foreach (var enemy in spawnedEnemies) {
                if (enemy != null) {
                    Destroy(enemy.gameObject);
                }
            }

            _camera.enabled = false;
        }

        private IEnumerator<Routine> SelectFightActionRoutine(HeapContainer<bool> confirmed, CancellationToken cancellationToken) {
            _fightButtonSelector.SetButtonsContent(enemiesData.Length, (id, button) => ((EncounterEnemyButton)button).Initialize(enemiesData[id].Name, enemiesData[id].Health / enemiesData[id].MaxHealth));
            
            _fightButtonSelector.gameObject.SetActive(true);

            var selectedId = new HeapContainer<int>();
            
            yield return Routine.WaitForSubroutine(_fightButtonSelector.SelectButtonRoutine(confirmed, selectedId, cancellationToken));

            _fightButtonSelector.gameObject.SetActive(false);
        }

        private IEnumerator<Routine> SelectSkillActionRoutine(HeapContainer<bool> confirmed, CancellationToken cancellationToken) {
            var selectedId = new HeapContainer<Vector2Int>();

            var page = new TextboxPage(tl: "Button");

            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmed, selectedId, PageMode.Horizontal, cancellationToken, page));
        }

        private IEnumerator<Routine> SelectItemActionRoutine(HeapContainer<bool> confirmed, CancellationToken cancellationToken) {
            var selectedId = new HeapContainer<Vector2Int>();

            var page = new TextboxPage(tl: "Button");

            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmed, selectedId, PageMode.Horizontal, cancellationToken, page));
        }

        private IEnumerator<Routine> SelectDefendActionRoutine(HeapContainer<bool> confirmed, CancellationToken cancellationToken) {
            var selectedId = new HeapContainer<Vector2Int>();

            var page = new TextboxPage();

            for (int i = 0; i < _playerData.PartyMembers.Count; i++) {
                page[0, i] = _playerData.PartyMembers[i].Name;
            }

            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmed, selectedId, PageMode.Horizontal, cancellationToken, page));
        }

        private IEnumerator<Routine> SelectFleeActionRoutine(HeapContainer<bool> confirmed, CancellationToken cancellationToken) {
            var selectedId = new HeapContainer<Vector2Int>();

            var page = new TextboxPage(tl: "Flee");

            yield return Routine.WaitForSubroutine(_textbox.SelectButtonRoutine(confirmed, selectedId, PageMode.Horizontal, cancellationToken, page));
        }

        private void SpawnEnemies(Encounter encounter) {
            spawnedEnemies = new SpriteRenderer[encounter.Enemies.Length];
            enemiesData = new EnemyData[encounter.Enemies.Length];

            for (int i = 0; i < encounter.Enemies.Length; i++) {
                spawnedEnemies[i] = Instantiate(_enemyPrefab, encounter.Enemies[i].Position, new Quaternion());
                spawnedEnemies[i].sprite = encounter.Enemies[i].Enemy.Sprite;

                enemiesData[i] = new EnemyData(encounter.Enemies[i].Enemy);
            }
        }
    }
}
