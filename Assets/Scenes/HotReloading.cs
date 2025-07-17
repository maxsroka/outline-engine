using UnityEngine;
using SHADERGEAR.OutlineEngine; 

public class HotReloading : MonoBehaviour
{
    [SerializeField] OutlineEngine outlineEngine;
    [SerializeField] int width;

    void Start()
    {
            
    }

    void Update()
    {
        // outlineEngine.Outline.Color = Random.ColorHSV();
        // outlineEngine.Outline.Softness = Random.Range(0f, 1f);
        // outlineEngine.Outline.Width = Mathf.RoundToInt(outlineEngine.Outline.Width + Time.deltaTime * 25);
        // outlineEngine.outlinePass.material.SetColor("_Color", outlineEngine.Outline.Color);
        // outlineEngine.Refresh();
        outlineEngine.Outline.Width = Random.Range(1, 100);
    }
}
