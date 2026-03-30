using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;
using System;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(SpriteRenderer))]
    public abstract class PartyMemberInteraction : PixelPerfectMonobehaviour, IInteractable {
        [SerializeField, GetComponent]
        private SpriteRenderer _spriteRenderer;

        [SerializeField]
        private Dialogue _firstInteractionDialogue;

        [SerializeField]
        private Dialogue _secondaryInteractionCondititionFulfulledDialogue;

        [SerializeField]
        private Dialogue _secondaryInteractionCondititionNotFulfulledDialogue;

        [SerializeField]
        private SoundConfig _partyEnterSound;

        [SerializeField]
        private int _characterLevel;

        [SerializeField]
        private Character _character;
        public Character Character => _character;

        [Header("Sprites")]
        [SerializeField]
        private Sprite _upSprite;

        [SerializeField]
        private Sprite _downSprite;

        [SerializeField]
        private Sprite _leftSprite;

        [SerializeField]
        private Sprite _rightSprite;

        [SerializeField]
        private Direction _defaultDirection;

        [field: SerializeField]
        public bool Interacted { get; set; }

        public event Action<PartyMemberInteraction> OnFirstInteractionComplete;
        public event Action<PartyMemberInteraction> OnRecruitSuccess;

        private AudioPlayer _audioPlayer;
        private Textbox _textbox;
        private PartyManager _partyManager;
        private SessionModel _sessionModel;
        protected SessionModel SessionModel => _sessionModel;

        [Inject]
        private void Construct(Textbox textbox, PartyManager party, AudioPlayer audioPlayer, SessionModel sessionModel) {
            _textbox = textbox;
            _partyManager = party;
            _audioPlayer = audioPlayer;
            _sessionModel = sessionModel;
        }

        protected abstract bool IsConditionFulfilled();

        public IEnumerator<Routine> PerformInteractionRoutine(Player player, CancellationToken cancellationToken = default) {
            _textbox.Show();

            LookAtPlayer(player);

            if (!Interacted) {
                yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_firstInteractionDialogue, cancellationToken));

                Interacted = true;

                OnFirstInteractionComplete?.Invoke(this);
            }
            else {
                var conditionFulfilled = IsConditionFulfilled();

                if (conditionFulfilled) {
                    yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_secondaryInteractionCondititionFulfulledDialogue, cancellationToken));

                    yield return Routine.WaitForSubroutine(AddPartyMemberRoutine(cancellationToken));

                    gameObject.SetActive(false);

                    OnRecruitSuccess?.Invoke(this);
                }
                else {
                    yield return Routine.WaitForSubroutine(_textbox.PlayDialogue(_secondaryInteractionCondititionNotFulfulledDialogue, cancellationToken));
                }
            }

            _spriteRenderer.sprite = GetDirectionSprite(_defaultDirection);

            _textbox.Hide();
        }

        private void LookAtPlayer(Player player) {
            var playerFacingDirection = (player.FacingDirection.Value.x, player.FacingDirection.Value.y); // TODO: Refactor this shit lmao why is it a vector

            _spriteRenderer.sprite = playerFacingDirection switch {
                (1f, 0f) => _leftSprite,
                (-1f, 0f) => _rightSprite,
                (0f, 1f) => _downSprite,
                (0f, -1f) => _upSprite,
                _ => GetDirectionSprite(_defaultDirection)
            };
        }

        private Sprite GetDirectionSprite(Direction direction) {
            return direction switch {
                Direction.Up => _upSprite,
                Direction.Down => _downSprite,
                Direction.Left => _leftSprite,
                Direction.Right => _rightSprite,
                _ => throw new NotImplementedException($"Unhandled case: {direction}"),
            };
        }

        private IEnumerator<Routine> AddPartyMemberRoutine(CancellationToken cancellationToken) {
            if (_sessionModel.PartyMembers.Count == 3) {
                Debug.LogError("Party is full.");
                yield break;
            }

            _audioPlayer.PauseBackgroundMusic();

            var audioRoutineAwaiter = Routine.Run(_audioPlayer.PlayOneShotRoutine(_partyEnterSound.Name)); ;
            
            var text = $"* {_character.Name} joined the party!";
            var charactersPerSecond = Mathf.Min(Mathf.FloorToInt(text.Length / _partyEnterSound.AudioClip.length), 25);

            var line = new DialogueLine(new TextLine(text, charactersPerSecond));

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(line, cancellationToken, false));

            var harlowLevel = SessionModel.PartyMembers[0].Level;
            var level = Mathf.Min(_characterLevel, harlowLevel);

            var characterModel = new CharacterModel(_character, level);

            OnCharacterRecruited(characterModel);

            _sessionModel.PartyMembers.Add(characterModel);
            
            _partyManager.AddFollower(_character);

            yield return Routine.WaitUntil(() => audioRoutineAwaiter.IsComplete);

            _audioPlayer.SoftResumeBackgroundMusic();
        }

        protected virtual void OnCharacterRecruited(CharacterModel characterModel) {
            
        }

        private enum Direction {
            Up, Down, Left, Right
        }
    }
}
