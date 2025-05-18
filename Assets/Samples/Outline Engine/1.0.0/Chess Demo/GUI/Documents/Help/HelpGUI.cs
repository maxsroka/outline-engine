using UnityEngine;
using UnityEngine.UIElements;

namespace SHADERGEAR.OutlineEngine.Samples
{
    public class HelpGUI : MonoBehaviour
    {
        [SerializeField] UIDocument document;
        [SerializeField] StartController startController;

        void Start()
        {
            var root = document.rootVisualElement;
            root.Q<Button>("start-btn").clicked += OnStartButtonClicked;
        }

        void OnStartButtonClicked()
        {
            startController.Begin();
        }
    }
}