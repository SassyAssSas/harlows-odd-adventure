using System.Collections.Generic;
using UnityEngine;
using Violoncello.Bluename.Encounters;
using Violoncello.Routines;
using Zenject;

namespace Violoncello.Bluename {
    public class EncounterView {
        private Dictionary<int, EnemyView> spawnedEnemyViews;
        public IReadOnlyDictionary<int, EnemyView> EnemyViews => spawnedEnemyViews;

        private Dictionary<int, SlashView> spawnedSlashViews;
        public IReadOnlyDictionary<int, SlashView> SlashViews => spawnedSlashViews;

        private Dictionary<int, DamageView> spawnedDamageViews;
        public IReadOnlyDictionary<int, DamageView> DamageViews => spawnedDamageViews;

        private EncounterTextbox _textbox;
        private EnemyView.Pool _enemyViewPool;
        private SlashView.Pool _slashViewPool;
        private DamageView.Pool _damageViewPool;

        [Inject]
        public EncounterView(EncounterTextbox textbox, EnemyView.Pool enemyViewPool, SlashView.Pool slashViewPool, DamageView.Pool damageViewPool) {
            _textbox = textbox;
            _enemyViewPool = enemyViewPool;
            _slashViewPool = slashViewPool;
            _damageViewPool = damageViewPool;

            spawnedEnemyViews = new();
            spawnedSlashViews = new();
            spawnedDamageViews = new();
        }

        public void SpawnEnemy(int id, Vector2 position, Sprite sprite) {
            var view = _enemyViewPool.Spawn(position, sprite);

            spawnedEnemyViews.Add(id, view);
        }

        public void DespawnEnemy(int id) {
            _enemyViewPool.Despawn(spawnedEnemyViews[id]);
            spawnedEnemyViews.Remove(id);
        }

        public void DespawnAllEnemies() {
            foreach (var pair in spawnedEnemyViews) {
                _enemyViewPool.Despawn(pair.Value);
            }

            spawnedEnemyViews.Clear();
        }

        public IEnumerator<Routine> DespawnEnemyAnimatedRoutine(int id) {
            yield return Routine.WaitForSubroutine(spawnedEnemyViews[id].DisappearRoutine());

            DespawnEnemy(id);
        }

        public void SpawnSlash(int id, Vector2 position, Color color) {
            var view = _slashViewPool.Spawn(position, color);

            spawnedSlashViews.Add(id, view);
        }

        public void SpawnSlashOnEnemyId(int id, int enemyId, Color color) {
            var view = _slashViewPool.Spawn(spawnedEnemyViews[enemyId].RectTransform.anchoredPosition, color);

            spawnedSlashViews.Add(id, view);
        }

        public void DespawnSlash(int id) {
            _slashViewPool.Despawn(spawnedSlashViews[id]);
            spawnedSlashViews.Remove(id);
        }

        public IEnumerator<Routine> SlashAnimateAndDespawnRoutine(int id) {
            yield return Routine.WaitForSubroutine(spawnedSlashViews[id].PlaySlashAnimationRoutine());

            DespawnSlash(id);
        }

        public void SpawnDamageDisplay(int id, Vector2 position) {
            var view = _damageViewPool.Spawn(position);

            spawnedDamageViews.Add(id, view);
        }

        public void SpawnDamageDisplayOnEnemyId(int id, int enemyId) {
            var view = _damageViewPool.Spawn(spawnedEnemyViews[enemyId].RectTransform.anchoredPosition);

            spawnedDamageViews.Add(id, view);
        }

        public void DespawnAllDamageDisplays() {
            foreach (var pair in spawnedDamageViews) {
                _damageViewPool.Despawn(pair.Value);
            }

            spawnedDamageViews.Clear();
        }

        public void DespawnDamageDisplay(int id) {
            _damageViewPool.Despawn(spawnedDamageViews[id]);
            spawnedDamageViews.Remove(id);
        }
    }
}
