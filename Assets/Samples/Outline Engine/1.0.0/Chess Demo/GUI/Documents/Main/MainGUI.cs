using UnityEngine;
using UnityEngine.UIElements;

namespace SHADERGEAR.OutlineEngine.Samples
{
    public class MainGUI : MonoBehaviour
    {
        [SerializeField] UIDocument document;

        void Start()
        {
            var root = document.rootVisualElement;
            root.Q<Button>("store-btn").clicked += OnStoreButtonClicked;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                OnStoreButtonClicked();
            }
        }

        void OnStoreButtonClicked()
        {
            Application.OpenURL("https://u3d.as/3wiF");
        }
    }
}