using UnityEngine;

namespace SHADERGEAR.OutlineEngine.Samples
{
    public class CursorController : MonoBehaviour
    {
        void Update()
        {
            if (Input.GetMouseButton(2))
            {
                Cursor.lockState = CursorLockMode.Confined;
            }
            else 
            {
                Cursor.lockState = CursorLockMode.None;
            }
        }
    }
}