using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename.Encounters {
    public class EncounterView : MonoBehaviour {
        [field: SerializeField]
        public DodgeBox Dodgebox { get; private set; }

        [field: SerializeField]
        public GameOver GameOver { get; private set; }


        [field: SerializeField]
        public Cover Cover { get; private set; }

        [field: SerializeField]
        public Image Background { get; private set; }

        [field: SerializeField]
        public EncounterTextbox Textbox { get; private set; }

        [field: SerializeField]
        public ListButtonSelector MainActionButtonSelector { get; private set; }

        [field: SerializeField]
        public EncounterTarget ReticleTarget { get; private set; }

        [field: SerializeField]
        public EncounterInfoDisplay Stats { get; private set; }

        [field: SerializeField]
        public SoulExplosionView SoulExplosion { get; private set; }

        private DoubleIdCollection<EnemyView> spawnedEnemyViews;
        public IReadOnlyDoubleIdCollection<EnemyView> EnemyViews => spawnedEnemyViews;

        private DoubleIdCollection<SlashView> spawnedSlashViews;
        public IReadOnlyDoubleIdCollection<SlashView> SlashViews => spawnedSlashViews;

        private DoubleIdCollection<DamageView> spawnedDamageViews;
        public IReadOnlyDoubleIdCollection<DamageView> DamageViews => spawnedDamageViews;

        private EnemyView.Pool _enemyViewPool;
        private SlashView.Pool _slashViewPool;
        private DamageView.Pool _damageViewPool;
        
        [Inject]
        public void Construct(EnemyView.Pool enemyViewPool, SlashView.Pool slashViewPool, DamageView.Pool damageViewPool) {
            _enemyViewPool = enemyViewPool;
            _slashViewPool = slashViewPool;
            _damageViewPool = damageViewPool;

            spawnedEnemyViews = new();
            spawnedSlashViews = new();
            spawnedDamageViews = new();
        }

        public EnemyView SpawnEnemy(int fixedId, Vector2 position, Sprite sprite) {
            var view = _enemyViewPool.Spawn(position, sprite);

            spawnedEnemyViews.Add(fixedId, view);

            return view;
        }

        public void DespawnEnemy(int fixedId) {
            _enemyViewPool.Despawn(spawnedEnemyViews.GetAtFixedId(fixedId));
            spawnedEnemyViews.RemoveAtFixedId(fixedId);
        }

        public void DespawnAllEnemies() {
            foreach (var view in spawnedEnemyViews) {
                _enemyViewPool.Despawn(view.Item);
            }

            spawnedEnemyViews.Clear();
        }

        public IEnumerator<Routine> DespawnEnemyAnimatedRoutine(int fixedId) {
            yield return Routine.WaitForSubroutine(spawnedEnemyViews.GetAtFixedId(fixedId).DisappearRoutine());

            DespawnEnemy(fixedId);
        }

        public void SpawnSlash(int fixedId, Vector2 position, Color color) {
            var view = _slashViewPool.Spawn(position, color);

            spawnedSlashViews.Add(fixedId, view);
        }

        public void SpawnSlashOnEnemyId(int fixedId, int enemyFixedId, Color color) {
            var enemyView = spawnedEnemyViews.GetAtFixedId(enemyFixedId);
            var slashView = _slashViewPool.Spawn(enemyView.RectTransform.anchoredPosition, color);

            spawnedSlashViews.Add(fixedId, slashView);
        }

        public void SpawnSlashOnEnemyOrderId(int fixedId, int enemyOrderId, Color color) {
            var enemyView = spawnedEnemyViews.GetAtOrderId(enemyOrderId);
            var slashView = _slashViewPool.Spawn(enemyView.RectTransform.anchoredPosition, color);

            spawnedSlashViews.Add(fixedId, slashView);
        }

        public void DespawnSlash(int fixedId) {
            _slashViewPool.Despawn(spawnedSlashViews.GetAtFixedId(fixedId));
            spawnedSlashViews.RemoveAtFixedId(fixedId);
        }

        public IEnumerator<Routine> SlashAnimateAndDespawnRoutine(int fixedId) {
            yield return Routine.WaitForSubroutine(spawnedSlashViews.GetAtFixedId(fixedId).PlaySlashAnimationRoutine());

            DespawnSlash(fixedId);
        }

        public void SpawnDamageDisplay(int id, Vector2 position) {
            var view = _damageViewPool.Spawn(position);

            spawnedDamageViews.Add(id, view);
        }

        public void SpawnDamageDisplayOnEnemyId(int id, int enemyFixedId) {
            var enemyView = spawnedEnemyViews.GetAtFixedId(enemyFixedId);
            var view = _damageViewPool.Spawn(enemyView.RectTransform.anchoredPosition);

            spawnedDamageViews.Add(id, view);
        }

        public void SpawnDamageDisplayOnEnemyOrderId(int id, int enemyOrderId) {
            var enemyView = spawnedEnemyViews.GetAtOrderId(enemyOrderId);
            var damageView = _damageViewPool.Spawn(enemyView.RectTransform.anchoredPosition);

            spawnedDamageViews.Add(id, damageView);
        }

        public void DespawnAllDamageDisplays() {
            foreach (var view in spawnedDamageViews) {
                _damageViewPool.Despawn(view.Item);
            }

            spawnedDamageViews.Clear();
        }

        public void DespawnDamageDisplay(int fixedId) {
            _damageViewPool.Despawn(spawnedDamageViews.GetAtFixedId(fixedId));
            spawnedDamageViews.RemoveAtFixedId(fixedId);
        }
    }
}
