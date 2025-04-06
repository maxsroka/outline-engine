using UnityEngine;
using SHADERGEAR.OutlineEngine;

public class APITEst : MonoBehaviour
{
    [SerializeField]
    OutlineEngine outlineEngine;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        outlineEngine.Outline.Softness = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
