using System.Collections.Generic;
using UnityEngine;

namespace MergeCore.Board
{
    public class BoardManager : MonoBehaviour
    {
        [Header("Board")]
        [SerializeField] private Transform boardParent; // BoardPanel (con GridLayoutGroup)
        [SerializeField] private BoardSlot slotPrefab;
        [SerializeField] private int columns = 5;
        [SerializeField] private int rows = 4;

        private readonly List<BoardSlot> _slots = new List<BoardSlot>();

        public IReadOnlyList<BoardSlot> Slots => _slots;
        public int TotalSlots => columns * rows;

        private void Awake()
        {
            if (boardParent == null) Debug.LogError("[BoardManager] boardParent no asignado.");
            if (slotPrefab == null) Debug.LogError("[BoardManager] slotPrefab no asignado.");

            BuildBoard();
        }

        private void BuildBoard()
        {
            // Limpia si hubiera hijos previos
            for (int i = boardParent.childCount - 1; i >= 0; i--)
                Destroy(boardParent.GetChild(i).gameObject);

            _slots.Clear();

            int total = TotalSlots;
            for (int i = 0; i < total; i++)
            {
                var slot = Instantiate(slotPrefab, boardParent);
                slot.name = $"Slot_{i:D2}";
                slot.Init(i);
                _slots.Add(slot);
            }
        }

        public BoardSlot GetRandomFreeSlot()
        {
            var free = new List<BoardSlot>();
            foreach (var s in _slots)
            {
                if (!s.HasUnit) free.Add(s);
            }

            if (free.Count == 0) return null;
            return free[Random.Range(0, free.Count)];
        }
    }
}
