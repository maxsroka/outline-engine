using UnityEngine;
using UnityEngine.UIElements;

namespace SHADERGEAR.OutlineEngine.Samples
{
    public class StartController : MonoBehaviour
    {
        [SerializeField] CursorController cursorController;
        [SerializeField] OrbitCamera orbitCamera;
        [SerializeField] UIDocument helpDocument;

        void OnEnable()
        {
            helpDocument.enabled = true;
        }

        public void Begin()
        {
            helpDocument.rootVisualElement.style.display = DisplayStyle.None;
            cursorController.enabled = true;
            orbitCamera.enabled = true;
        }

        public void Pause()
        {
            helpDocument.rootVisualElement.style.display = DisplayStyle.Flex;
            cursorController.enabled = false;
            orbitCamera.enabled = false;
        }
    }
}