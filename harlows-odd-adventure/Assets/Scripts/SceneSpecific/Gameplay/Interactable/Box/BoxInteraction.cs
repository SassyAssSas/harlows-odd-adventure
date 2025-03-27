using System;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Harlow.Global.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay {
    [RequireComponent(typeof(SpriteRenderer))]
    public class BoxInteraction : PixelPerfectMonobehaviour, IInteractable {
        [SerializeField]
        private Item _item;

        [SerializeField, Min(1)]
        private int _amount;

        [SerializeField]
        private SoundConfig _textSfx;

        [SerializeField]
        private Sprite _closedSprite;

        [SerializeField]
        private Sprite _openSprite;

        [SerializeField]
        private bool _wasOpened;
        public bool WasOpened {
            get => _wasOpened;
            set {
                _wasOpened = value;
                SpriteRenderer.sprite = value
                    ? _openSprite
                    : _closedSprite;
            }
        }

        private SpriteRenderer _spriteRendererBuffer;
        private SpriteRenderer SpriteRenderer => this.GetComponentBuffer(ref _spriteRendererBuffer);

        private Textbox _textbox;
        private SessionModel _sessionModel;
        protected SessionModel SessionModel => _sessionModel;

        [Inject]
        private void Construct(Textbox textbox, SessionModel sessionModel) {
            _textbox = textbox;
            _sessionModel = sessionModel;
        }

        protected override void Awake() {
            base.Awake();

            WasOpened = _wasOpened;
        }

        protected virtual void OnOpened() {
            
        }

        public IEnumerator<Routine> PerformInteractionRoutine(CancellationToken cancellationToken = default) {
            if (!_wasOpened) {
                var line = new DialogueLine(new TextLine($"* (You found {_item.Name}.)", 25, textSfx: _textSfx));

                yield return Routine.WaitForSubroutine(ShowDialogueRoutine(line, cancellationToken));

                switch (_item) {
                    case FoodItem foodItem:
                        _sessionModel.FoodItems.Add(foodItem, _amount);
                        break;
                    case Equipment equipmentItem:
                        _sessionModel.EquipmentItems.Add(equipmentItem, _amount);
                        break;
                    case KeyItem keyItem:
                        _sessionModel.KeyItems.Add(keyItem, _amount);
                        break;
                    default:
                        throw new NotImplementedException($"Unhandled case: {_item.GetType()}");
                }

                WasOpened = true;

                OnOpened();
            }
            else {
                var line = new DialogueLine(new TextLine($"* (It's empty.)", 25, textSfx: _textSfx));

                yield return Routine.WaitForSubroutine(ShowDialogueRoutine(line, cancellationToken));
            }
        }

        private IEnumerator<Routine> ShowDialogueRoutine(DialogueLine line, CancellationToken cancellationToken = default) {
            _textbox.Show();

            yield return Routine.WaitForSubroutine(_textbox.DisplayLineRoutine(line, cancellationToken));

            _textbox.Hide();
        }
    }
}
