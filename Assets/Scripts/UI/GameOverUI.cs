using UnityEngine;
using UnityEngine.UI;

namespace MergeCore.UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private Button btnRetry;
        [SerializeField] private Button btnRevive;

        private void Awake()
        {
            if (panel != null) panel.SetActive(false);
        }

        public void Bind(System.Action onRetry, System.Action onRevive)
        {
            if (btnRetry != null)
            {
                btnRetry.onClick.RemoveAllListeners();
                btnRetry.onClick.AddListener(() => onRetry?.Invoke());
            }

            if (btnRevive != null)
            {
                btnRevive.onClick.RemoveAllListeners();
                btnRevive.onClick.AddListener(() => onRevive?.Invoke());
            }
        }

        public void Show()
        {
            if (panel != null) panel.SetActive(true);
        }

        public void Hide()
        {
            if (panel != null) panel.SetActive(false);
        }
    }
}
