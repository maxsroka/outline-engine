using UnityEngine;

namespace SHADERGEAR.OutlineEngine.Samples
{
    public class ChessController : MonoBehaviour
    {
        [SerializeField] GameObject[] pieces;
        int selected = 0;

        void Start()
        {
            Select(0);
        }

        void Update()
        {
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                Select(selected + 1);
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                Select(selected - 1);
            }
        }

        public void Select(int index)
        {
            pieces[selected].SetActive(false);

            selected = index;
            if (selected >= pieces.Length)
            {
                selected = 0;
            }
            else if (selected < 0)
            {
                selected = pieces.Length - 1;
            }
            
            pieces[selected].SetActive(true);
        }
    }
}