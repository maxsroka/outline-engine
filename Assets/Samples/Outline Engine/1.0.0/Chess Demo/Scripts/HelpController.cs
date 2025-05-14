using UnityEngine;
using UnityEngine.UIElements;

namespace SHADERGEAR.OutlineEngine.Samples
{
    public class HelpController : MonoBehaviour
    {
        [SerializeField] UIDocument document;

        void Start()
        {
            var root = document.rootVisualElement;
            root.Q<Button>("help-btn").clicked += OnHelpButtonClicked;
            root.Q<Button>("store-btn").clicked += OnStoreButtonClicked;
        }

        void OnHelpButtonClicked()
        {

        }

        void OnStoreButtonClicked()
        {
            Application.OpenURL("https://u3d.as/3wiF");
        }
    }
}