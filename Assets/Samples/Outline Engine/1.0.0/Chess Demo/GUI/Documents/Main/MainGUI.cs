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

            if (Time.frameCount % 60 == 0)
            {
                var label = document.rootVisualElement.Q<Label>("fps-label");
                var fps = Mathf.RoundToInt(1f / Time.smoothDeltaTime);
                label.text = $"FPS: {fps}";
            }
        }

        void OnStoreButtonClicked()
        {
            Application.OpenURL("https://u3d.as/3wiF");
        }
    }
}