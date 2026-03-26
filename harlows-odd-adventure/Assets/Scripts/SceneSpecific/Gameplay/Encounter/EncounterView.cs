using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Violoncello.Routines;
using Violoncello.Harlow.Global.UI;
using Zenject;
using System.Threading;

namespace Violoncello.Harlow.Gameplay.Encounters {
    public class EncounterView : MonoBehaviour {
        [field: SerializeField]
        public Camera Camera { get; private set; }

        [field: SerializeField]
        public ActionButton FleeButton { get; private set; }

        [field: SerializeField]
        public SkillDescriptionView SkillDescription { get; private set; }

        [field: SerializeField]
        public TextTyper NarrationTextTyper { get; private set; }

        [field: SerializeField]
        public DodgeBox Dodgebox { get; private set; }

        [field: SerializeField]
        public GameOver GameOver { get; private set; }

        [field: SerializeField]
        public SoulFlee SoulFlee { get; private set; }

        [field: SerializeField]
        public Cover Cover { get; private set; }

        [field: SerializeField]
        public Image Background { get; private set; }

        [field: SerializeField]
        public EncounterTextboxOld Textbox { get; private set; }

        [field: SerializeField]
        public ListButtonSelector MainActionButtonSelector { get; private set; }

        [field: SerializeField]
        public EncounterTarget ReticleTarget { get; private set; }

        [field: SerializeField]
        public EncounterInfoView BottomInfoPanel { get; private set; }

        [field: SerializeField]
        public SoulExplosionView SoulExplosion { get; private set; }

        [field: SerializeField]
        public TensionPointsBarView TensionPointsBar { get; private set; }

        [Header("Parent Transforms")]
        [SerializeField]
        private Transform _skillViewsParent;
        
        private readonly DoubleIdCollection<EnemyView> spawnedEnemyViews = new();
        public IReadOnlyDoubleIdCollection<EnemyView> EnemyViews => spawnedEnemyViews;

        private readonly DoubleIdCollection<SlashView> spawnedSlashViews = new();
        public IReadOnlyDoubleIdCollection<SlashView> SlashViews => spawnedSlashViews;

        private readonly DoubleIdCollection<DamageView> spawnedDamageViews = new();
        public IReadOnlyDoubleIdCollection<DamageView> DamageViews => spawnedDamageViews;

        private readonly DoubleIdCollection<EffectPopupGroupView> spawnedEffectPopupViews = new();
        public IReadOnlyDoubleIdCollection<EffectPopupGroupView> EffectPopupViews => spawnedEffectPopupViews;

        private readonly DoubleIdCollection<EffectIconGroupView> spawnedEffectIconViews = new();
        public IReadOnlyDoubleIdCollection<EffectIconGroupView> EffectIconViews => spawnedEffectIconViews;

        private EnemyView.Pool _enemyViewPool;
        private SlashView.Pool _slashViewPool;
        private DamageView.Pool _damageViewPool;
        private EffectPopupGroupView.Pool _effectPopupViewPool;
        private SkillView.Pool _skillViewPool;
        private EffectIconGroupView.Pool _effectIconViewPool;
        private AudioPlayer _audioPlayer;

        [Inject]
        public void Construct(
            EnemyView.Pool enemyViewPool,
            SlashView.Pool slashViewPool, 
            DamageView.Pool damageViewPool, 
            EffectPopupGroupView.Pool effectPopupView,
            SkillView.Pool skillViewPool,
            EffectIconGroupView.Pool effectIconView,
            AudioPlayer audioPlayer
        ) {
            _enemyViewPool = enemyViewPool;
            _slashViewPool = slashViewPool;
            _damageViewPool = damageViewPool;
            _effectPopupViewPool = effectPopupView;
            _skillViewPool = skillViewPool;
            _effectIconViewPool = effectIconView;
            _audioPlayer = audioPlayer;
        }

        public EnemyView SpawnEnemy(int fixedId, Vector2 position, EnemyConfig enemyModel) {
            var view = _enemyViewPool.Spawn(position, enemyModel.Sprite, enemyModel.EffectIconsOffset);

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

        public void SpawnSlashOnEnemyFixedId(int fixedId, int enemyFixedId, Color color) {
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

        public void SpawnDamageDisplay(int id, float startFilling, Vector2 position) {
            var view = _damageViewPool.Spawn(position, startFilling);

            spawnedDamageViews.Add(id, view);
        }

        public DamageView SpawnDamageDisplayOnEnemyFixedId(int id, float startFilling, int enemyFixedId) {
            var enemyView = spawnedEnemyViews.GetAtFixedId(enemyFixedId);
            var damageView = _damageViewPool.Spawn(enemyView.RectTransform.anchoredPosition, startFilling);

            spawnedDamageViews.Add(id, damageView);

            return damageView;
        }

        public DamageView SpawnDamageDisplayOnEnemyOrderId(int id, float startFilling, int enemyOrderId) {
            var enemyView = spawnedEnemyViews.GetAtOrderId(enemyOrderId);
            var damageView = _damageViewPool.Spawn(enemyView.RectTransform.anchoredPosition, startFilling);

            spawnedDamageViews.Add(id, damageView);

            return damageView;
        }

        public void SpawnEffectIconGroupOnEnemyFixedId(int id, int enemyFixedId) {
            var enemyView = spawnedEnemyViews.GetAtFixedId(enemyFixedId);
            var iconGroupView = _effectIconViewPool.Spawn(enemyView.GetEffectsIconsPosition());

            spawnedEffectIconViews.Add(id, iconGroupView);
        }

        public void DespawnEffectIconGroup(int fixedId) {
            _effectIconViewPool.Despawn(spawnedEffectIconViews.GetAtFixedId(fixedId));
            spawnedEffectIconViews.RemoveAtFixedId(fixedId);
        }

        public void DespawnAllEffectIconGroups() {
            foreach (var view in spawnedEffectIconViews) {
                _effectIconViewPool.Despawn(view.Item);
            }

            spawnedEffectIconViews.Clear();
        }

        public IEnumerator<Routine> AnimateAndDespawnAllDamageDisplaysRoutine() {
            var awaiters = new List<RoutineAwaiter>(spawnedDamageViews.Count);

            foreach (var view in spawnedDamageViews) {
                awaiters.Add(Routine.Run(view.Item.DisappearRoutine()));
            }

            yield return Routine.WaitForAll(awaiters);

            foreach (var view in spawnedDamageViews) {
                _damageViewPool.Despawn(view.Item);
            }

            spawnedDamageViews.Clear();
        }

        public void DespawnDamageDisplay(int orderId) {
            _damageViewPool.Despawn(spawnedDamageViews.GetAtOrderId(orderId));
            spawnedDamageViews.RemoveAtFixedId(orderId);
        }

        public EffectPopupGroupView SpawnEffectPopupOnEnemyFixedId(int id, int enemyFixedId) {
            var offset = new Vector2(0f, -25);

            var enemyView = spawnedEnemyViews.GetAtFixedId(enemyFixedId);
            var effectView = _effectPopupViewPool.Spawn(enemyView.RectTransform.anchoredPosition + offset);

            spawnedEffectPopupViews.Add(id, effectView);

            return effectView;
        }

        public EffectPopupGroupView SpawnEffectPopupOnEnemyOrderId(int id, int enemyOrderId) {
            var offset = new Vector2(0f, -25);

            var enemyView = spawnedEnemyViews.GetAtOrderId(enemyOrderId);
            var effectView = _effectPopupViewPool.Spawn(enemyView.RectTransform.anchoredPosition + offset);

            spawnedEffectPopupViews.Add(id, effectView);

            return effectView;
        }

        public IEnumerator<Routine> EffectPopupAnimateAndDespawnRoutine(int fixedId) {
            yield return Routine.WaitForSubroutine(spawnedEffectPopupViews.GetAtFixedId(fixedId).DisappearRoutine());

            DespawnEffectPopup(fixedId);
        }

        public void DespawnEffectPopup(int fixedId) {
            _effectPopupViewPool.Despawn(spawnedEffectPopupViews.GetAtFixedId(fixedId));
            spawnedEffectPopupViews.RemoveAtFixedId(fixedId);
        }

        public IEnumerator<Routine> AnimateAndDespawnAllEffectPopupsRoutine() {
            var awaiters = new List<RoutineAwaiter>(spawnedEffectPopupViews.Count);
            
            foreach (var view in spawnedEffectPopupViews) {
                awaiters.Add(Routine.Run(view.Item.DisappearRoutine()));
            }

            yield return Routine.WaitForAll(awaiters);

            foreach (var view in spawnedEffectPopupViews) {
                _effectPopupViewPool.Despawn(view.Item);
            }

            spawnedEffectPopupViews.Clear();
        }
        
        public IEnumerator<Routine> SkillAnimateAndDespawnOnEnemyFixedIdRoutine(int enemyFixedId, string animationName, CancellationToken cancellationToken) {
            var enemyView = spawnedEnemyViews.GetAtFixedId(enemyFixedId);
            var skillView = _skillViewPool.Spawn(enemyView.transform.position, animationName);

            yield return Routine.WaitForSubroutine(skillView.PlayRoutine(cancellationToken));

            _skillViewPool.Despawn(skillView);
        }

        public IEnumerator<Routine> SkillViewInstantiateAnimateAndDestroyOnEnemyFixedIdRoutine(SkillViewStrategy prefab, int enemyFixedId, CancellationToken cancellationToken) {
            var enemyView = spawnedEnemyViews.GetAtFixedId(enemyFixedId);
            var skillView = Instantiate(prefab, enemyView.transform.position, new(), _skillViewsParent);
            skillView.Initialize(_audioPlayer);

            yield return Routine.WaitForSubroutine(skillView.PerformRoutine(cancellationToken));

            Destroy(skillView.gameObject);
        }
    }
}
