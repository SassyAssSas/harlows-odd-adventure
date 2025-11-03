using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using TMPro;
using UnityEngine;
using Violoncello.Extensions;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Harlow.Gameplay.Shop {
    [RequireComponent(typeof(RectTransform))]
    public class ItemInfoView : MonoBehaviour {
        [SerializeField]
        private float _movementFullCycleTimeSeconds;

        [SerializeField]
        private Vector2Int _visiblePosition;

        [SerializeField]
        private Vector2Int _hiddenPosition;

        [SerializeField]
        private TextMeshProUGUI _title;

        [SerializeField]
        private TextMeshProUGUI _description;

        [SerializeField]
        private ItemInfoCharacterStatsDeltaView[] _charactersStatsDeltaViews;

        private RectTransform _rectTransformBuffer;
        private RectTransform RectTransform => this.GetComponentBuffer(ref _rectTransformBuffer);

        private CancellationTokenSource cts;

        private bool isMovingIn = true;
        private float movementElapsedTime;

        private SessionModel _sessionModel;

        [Inject]
        private void Construct(SessionModel sessionModel) {
            _sessionModel = sessionModel;
        }

        private void OnValidate() {
            _charactersStatsDeltaViews ??= new ItemInfoCharacterStatsDeltaView[3];
            
            if (_charactersStatsDeltaViews.Length != 3) {
                Debug.LogWarning("There must be exactly 3 character stats delta views.");

                Array.Resize(ref _charactersStatsDeltaViews, 3);
            }
        }

        public IEnumerator<Routine> MoveInRoutine(CancellationToken cancellationToken) {
            ResetCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(MoveRoutine(true, cts.Token));
        }

        public IEnumerator<Routine> MoveOutRoutine(CancellationToken cancellationToken) {
            ResetCancellationTokenSource(cancellationToken);

            yield return Routine.WaitForSubroutine(MoveRoutine(false, cts.Token));
        }

        private IEnumerator<Routine> MoveRoutine(bool moveIn, CancellationToken cancellationToken) {
            if (isMovingIn != moveIn) {
                movementElapsedTime = 1f - movementElapsedTime;
                isMovingIn = moveIn;
            }

            (Vector2Int start, Vector2Int target) points = moveIn
                    ? (_hiddenPosition, _visiblePosition)
                    : (_visiblePosition, _hiddenPosition);

            while (movementElapsedTime != 1f && !cancellationToken.IsCancellationRequested) {
                movementElapsedTime = _movementFullCycleTimeSeconds > 0
                    ? Mathf.Clamp01(movementElapsedTime + Time.deltaTime / _movementFullCycleTimeSeconds)
                    : 1f;

                var t = Easing.InOutCubic(movementElapsedTime);

                RectTransform.anchoredPosition = Vector2.Lerp(points.start, points.target, t);
                
                yield return Routine.NextFrame();
            }
        }

        public void Initialize(Skill skill) {
            _description.gameObject.SetActive(true);

            foreach (var view in _charactersStatsDeltaViews) {
                view.gameObject.SetActive(false);
            }

            _title.text = "Food";
        }


        public void Initialize(FoodItem foodItem) {
            _description.gameObject.SetActive(true);

            foreach (var view in _charactersStatsDeltaViews) {
                view.gameObject.SetActive(false);
            }

            _title.text = "Food";
            _description.text = foodItem.ShopDescription;
        }

        public void Initialize(Equipment equipmentItem) {
            switch (equipmentItem) {
                case BoostItem boost:
                    InitializeWithBoost(boost);
                    break;
                default:
                    InitializeWithEquipment(equipmentItem);
                    break;
            }
        }

        private void InitializeWithEquipment(Equipment equipmentItem) {
            _description.gameObject.SetActive(false);

            _title.text = GetEquipmentTitle(equipmentItem.Slot);

            for (int i = 0; i < _charactersStatsDeltaViews.Length; i++) {
                var view = _charactersStatsDeltaViews[i];

                if (i < _sessionModel.PartyMembers.Count) {
                    view.gameObject.SetActive(true);

                    var character = _sessionModel.PartyMembers[i];

                    if (!equipmentItem.UseWhitelist || equipmentItem.EquipWhilelist.Contains(character.Config)) {
                        var characterCurrentEquipmentPiece = character.Equipment.FirstOrDefault(p => p != null && p.Slot == equipmentItem.Slot);

                        var attackDelta = characterCurrentEquipmentPiece != null
                            ? equipmentItem.Attack - characterCurrentEquipmentPiece.Attack
                            : equipmentItem.Attack;

                        var defenseDelta = characterCurrentEquipmentPiece != null
                            ? equipmentItem.Defense - characterCurrentEquipmentPiece.Defense
                            : equipmentItem.Defense;

                        view.Initialize(character.Icon, character.AssociatedColor, attackDelta, defenseDelta);
                    }
                    else {
                        view.Initialize(character.Icon);
                    }
                }
                else {
                    view.gameObject.SetActive(false);
                }
            }
        }

        private void InitializeWithBoost(BoostItem boostItem) {
            _description.gameObject.SetActive(true);

            foreach (var view in _charactersStatsDeltaViews) {
                view.gameObject.SetActive(false);
            }

            _title.text = GetEquipmentTitle(EquipmentSlot.Boost);
            _description.text = boostItem.ShopDescription;
        }

        private string GetEquipmentTitle(EquipmentSlot slot) {
            return slot switch {
                EquipmentSlot.Weapon => "Weapon",
                EquipmentSlot.Armor => "Armor",
                EquipmentSlot.Shield => "Shield",
                EquipmentSlot.Boost => "Boost",
                _ => throw new NotImplementedException(),
            };
        }

        private void ResetCancellationTokenSource(CancellationToken linkedToken = default) {
            cts?.Cancel();
            cts?.Dispose();
            cts = CancellationTokenSource.CreateLinkedTokenSource(linkedToken);
        }
    }
}
