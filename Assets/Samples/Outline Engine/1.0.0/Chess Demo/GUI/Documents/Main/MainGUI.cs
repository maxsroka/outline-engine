using UnityEngine;
using UnityEngine.UIElements;

namespace SHADERGEAR.OutlineEngine.Samples
{
    public class MainGUI : MonoBehaviour
    {
        [SerializeField] UIDocument mainDocument;
        [SerializeField] StartController startController;

        void Start()
        {
            var root = mainDocument.rootVisualElement;
            root.Q<Button>("help-btn").clicked += OnHelpButtonClicked;
            root.Q<Button>("store-btn").clicked += OnStoreButtonClicked;
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.F1))
            {
                OnHelpButtonClicked();
            }

            if (Input.GetKeyDown(KeyCode.F2))
            {
                OnStoreButtonClicked();
            }
        }

        void OnHelpButtonClicked()
        {
            startController.Pause();
        }

        void OnStoreButtonClicked()
        {
            Application.OpenURL("https://u3d.as/3wiF");
        }
    }
}