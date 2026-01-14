using UnityEngine;
using UnityEngine.UI;

namespace MergeCore.Board
{
    /// <summary>
    /// Ajusta automáticamente el tamaño de las celdas del GridLayoutGroup
    /// para que un tablero de columns x rows quepa dentro del rect.
    /// </summary>
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(GridLayoutGroup))]
    public class GridAutoSizer : MonoBehaviour
    {
        [SerializeField] private int columns = 5;
        [SerializeField] private int rows = 4;

        [Tooltip("Tamaño máximo permitido por celda (evita celdas gigantes en pantallas grandes).")]
        [SerializeField] private float maxCellSize = 200f;

        private RectTransform _rt;
        private GridLayoutGroup _grid;

        private void Awake()
        {
            _rt = GetComponent<RectTransform>();
            _grid = GetComponent<GridLayoutGroup>();
        }

        private void Start()
        {
            Recalculate();
        }

        private void OnRectTransformDimensionsChange()
        {
            // Se llama cuando cambia el tamaño (por ejemplo al cambiar resolución/aspect)
            Recalculate();
        }

        public void Recalculate()
        {
            if (_rt == null || _grid == null) return;
            if (columns <= 0 || rows <= 0) return;

            var rect = _rt.rect;

            float paddingH = _grid.padding.left + _grid.padding.right;
            float paddingV = _grid.padding.top + _grid.padding.bottom;

            float spacingH = _grid.spacing.x * (columns - 1);
            float spacingV = _grid.spacing.y * (rows - 1);

            float availableW = rect.width - paddingH - spacingH;
            float availableH = rect.height - paddingV - spacingV;

            if (availableW <= 0f || availableH <= 0f) return;

            float cellW = availableW / columns;
            float cellH = availableH / rows;

            float cell = Mathf.Floor(Mathf.Min(cellW, cellH, maxCellSize));

            _grid.cellSize = new Vector2(cell, cell);
        }
    }
}
