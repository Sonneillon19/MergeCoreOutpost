using UnityEngine;

namespace MergeCore.Board
{
    public class BoardSlot : MonoBehaviour
    {
        public int Index { get; private set; }
        public bool HasUnit => Unit != null;
        public MergeCore.Units.UnitView Unit { get; private set; }

        public void Init(int index)
        {
            Index = index;
            Unit = null;
        }

    public void SetUnit(MergeCore.Units.UnitView unit)
    {
        Unit = unit;
        if (Unit != null)
        {
            var rt = Unit.GetComponent<RectTransform>();

            Unit.transform.SetParent(transform, false);

            // Forzar que ocupe todo el slot
            if (rt != null)
            {
                rt.anchorMin = Vector2.zero;
                rt.anchorMax = Vector2.one;
                rt.offsetMin = Vector2.zero;
                rt.offsetMax = Vector2.zero;
                rt.localScale = Vector3.one;
            }

            Unit.SetSlot(this);
        }
    }

        public void ClearUnit()
        {
            Unit = null;
        }
    }
}
