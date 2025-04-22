using UnityEngine;
using SHADERGEAR.OutlineEngine;

public class APITest : MonoBehaviour
{
    [SerializeField]
    OutlineEngine outlineEngine;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        var x = 0.01f + (1 - (0.5f + Mathf.Cos(Time.time) / 2));
        Debug.Log(x);
        outlineEngine.Outline.Softness = x;
        outlineEngine.Refresh();
    }
}
