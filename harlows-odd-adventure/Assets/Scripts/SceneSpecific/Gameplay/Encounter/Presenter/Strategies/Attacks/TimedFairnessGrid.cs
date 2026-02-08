using System.Collections.Generic;
using UnityEngine;
using Violoncello.Extensions;

namespace Violoncello.Harlow.Gameplay {
    [System.Serializable]
    public class TimedFairnessGrid {
        [field: SerializeField]
        public Vector2Int Size { get; private set; }

        [field: SerializeField]
        public BlockShape Shape { get; private set; }

        [field: SerializeField, Min(0f)]
        public float SelectedCellBlockTimeSeconds { get; set; }

        [field: SerializeField, Min(0f)]
        public float NearbyCellsBlockTimeSeconds { get; set; }

        private double[][] _blockTimes;
        public IReadOnlyList<double[]> BlockTimes => _blockTimes;

        public bool IsInitialized { get; private set; }

        public void OnValidate() {
            if (Size.x < 1) {
                Size = Size.But(x: 1);
            }

            if (Size.y < 1) {
                Size = Size.But(y: 1);
            }
        }

        public void Initialize() {
            _blockTimes = new double[Size.x][];

            for (int i = 0; i < _blockTimes.Length; i++) {
                _blockTimes[i] = new double[Size.y];
            }

            IsInitialized = true;
        }

        public bool TrySelectRandomIndexAndBlockCells(out Vector2Int id) {
            if (!IsInitialized) {
                Debug.LogError("TimedFairnessLines wasn't initialized.");
                id = new Vector2Int(-1, -1);
                return false;
            }

            var avaliableIds = new List<Vector2Int>();

            for (int x = 0; x < _blockTimes.Length; x++) {
                for (int y = 0; y < _blockTimes[x].Length; y++) {
                    if (_blockTimes[x][y] < Time.timeAsDouble) {
                        avaliableIds.Add(new Vector2Int(x, y));
                    }
                }
            }

            if (avaliableIds.Count != 0) {
                id = avaliableIds[Random.Range(0, avaliableIds.Count)];

                _blockTimes[id.x][id.y] = Time.timeAsDouble + SelectedCellBlockTimeSeconds;

                switch (Shape) {
                    case BlockShape.AllSurrounding:
                        BlockAllNearbyCells(id);
                        break;

                    case BlockShape.HorizontalCross:
                        BlockCrossNearbyCells(id);
                        break;
                    
                    case BlockShape.DialonalCross:
                        BlockDiagonalNearbyCells(id);
                        break;

                    default:
                        throw new System.NotImplementedException($"Unhandled case: {Shape}");
                }

                return true;
            }

            id = new Vector2Int(-1, -1);
            return false;
        }

        private void BlockAllNearbyCells(Vector2Int center) {
            BlockCrossNearbyCells(center);
            BlockDiagonalNearbyCells(center);
        }

        private void BlockCrossNearbyCells(Vector2Int center) {
            TrySetBlockTime(center + Vector2Int.up, Time.timeAsDouble + NearbyCellsBlockTimeSeconds);
            TrySetBlockTime(center + Vector2Int.down, Time.timeAsDouble + NearbyCellsBlockTimeSeconds);
            TrySetBlockTime(center + Vector2Int.left, Time.timeAsDouble + NearbyCellsBlockTimeSeconds);
            TrySetBlockTime(center + Vector2Int.right, Time.timeAsDouble + NearbyCellsBlockTimeSeconds);
        }

        private void BlockDiagonalNearbyCells(Vector2Int center) {
            TrySetBlockTime(center + new Vector2Int(1, -1), Time.timeAsDouble + NearbyCellsBlockTimeSeconds);
            TrySetBlockTime(center + new Vector2Int(1, 1), Time.timeAsDouble + NearbyCellsBlockTimeSeconds);
            TrySetBlockTime(center + new Vector2Int(-1, -1), Time.timeAsDouble + NearbyCellsBlockTimeSeconds);
            TrySetBlockTime(center + new Vector2Int(-1, 1), Time.timeAsDouble + NearbyCellsBlockTimeSeconds);
        }
        
        private void TrySetBlockTime(Vector2Int id, double time) {
            if (id.x < 0 || id.x >= _blockTimes.Length || id.y < 0 || id.y >= _blockTimes[0].Length) {
                return;
            }

            _blockTimes[id.x][id.y] = time;
        }

        public enum BlockShape {
            AllSurrounding = 0,
            HorizontalCross = 1,
            DialonalCross = 2
        }
    }
}
