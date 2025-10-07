using System.Collections.Generic;
using System.Linq;
using System.Threading;
using UnityEngine;
using Violoncello.Harlow.Gameplay.Encounters;
using Violoncello.Routines;

namespace Violoncello.Harlow.Gameplay {
    [CreateAssetMenu(fileName = "gaster-first-attack-strategy", menuName = "Project/Attacks/Gaster/First Attack")]
    public class GasterFirstAttackStrategy : TimedAttackStrategy {
        [SerializeField]
        private GasterBlaster _gasterBlasterPrefab;

        protected override IEnumerator<Routine> OnPerformTimedAttackRoutine(CancellationToken cancellationToken) {
            yield return Routine.WaitForSeconds(0.25f);

            Routine.Run(DiagonalCrossWaveRoutine(cancellationToken));

            yield return Routine.WaitForSeconds(1.25f);

            Routine.Run(CrossWaveRoutine(cancellationToken));
            
        }

        private IEnumerator<Routine> CrossWaveRoutine(CancellationToken cancellationToken) {
            var blasters = new GasterBlaster[4] {
                CreateGasterBlaster(new Vector2(-8f, 8f), new Vector3(2f, 2f, 1f)),
                CreateGasterBlaster(new Vector2(-8f, 8f), new Vector3(2f, 2f, 1f)),
                CreateGasterBlaster(new Vector2(8f, -8f), new Vector3(2f, 2f, 1f)),
                CreateGasterBlaster(new Vector2(8f, -8f), new Vector3(2f, 2f, 1f))
            };

            InitializeBlasters(blasters);

            var primaryDistance = 1.5f;
            var secondaryDistance = 3.5f;

            yield return Routine.WaitForAll(
                blasters[0].PerformRoutine(blasters[0].RawPosition, DodgeBox.RoundPosition + new Vector2(-primaryDistance, secondaryDistance), 180f, 0f, 0f, cancellationToken),
                blasters[1].PerformRoutine(blasters[1].RawPosition, DodgeBox.RoundPosition + new Vector2(-secondaryDistance, primaryDistance), 270f, 90f, 0f, cancellationToken),
                blasters[2].PerformRoutine(blasters[2].RawPosition, DodgeBox.RoundPosition + new Vector2(primaryDistance, -secondaryDistance), 0f, 180f, 0f, cancellationToken),
                blasters[3].PerformRoutine(blasters[3].RawPosition, DodgeBox.RoundPosition + new Vector2(secondaryDistance, -primaryDistance), 90f, 270f, 0f, cancellationToken)
            );
        }

        private IEnumerator<Routine> DiagonalCrossWaveRoutine(CancellationToken cancellationToken) {
            var blasters = new GasterBlaster[4] {
                CreateGasterBlaster(new Vector2(-8f, 8f), new Vector3(2f, 2f, 1f)),
                CreateGasterBlaster(new Vector2(8f, 8f), new Vector3(2f, 2f, 1f)),
                CreateGasterBlaster(new Vector2(-8f, -8f), new Vector3(2f, 2f, 1f)),
                CreateGasterBlaster(new Vector2(8f, -8f), new Vector3(2f, 2f, 1f))
            };

            InitializeBlasters(blasters);

            var distance = 3f;

            yield return Routine.WaitForAll(
                blasters[0].PerformRoutine(blasters[0].RawPosition, DodgeBox.RoundPosition + new Vector2(-distance, distance), 225f, 45f, 0f, cancellationToken),
                blasters[1].PerformRoutine(blasters[1].RawPosition, DodgeBox.RoundPosition + new Vector2(distance, distance), -225, -45, 0f, cancellationToken),
                blasters[2].PerformRoutine(blasters[2].RawPosition, DodgeBox.RoundPosition + new Vector2(-distance, -distance), 275f, 135f, 0f, cancellationToken),
                blasters[3].PerformRoutine(blasters[3].RawPosition, DodgeBox.RoundPosition + new Vector2(distance, -distance), -275f, -135f, 0f, cancellationToken)
            );
        }

        private void InitializeBlasters(params GasterBlaster[] blasters) {
            foreach (var blaster in blasters) {
                blaster.Initialize(AudioPlayer);
            }
        }

        private GasterBlaster CreateGasterBlaster(Vector2 position, Vector3 scale) {
            var blaster = Instantiate(_gasterBlasterPrefab, position, new Quaternion());
            blaster.transform.localScale = scale;

            return blaster;
        }

        
    }
}
