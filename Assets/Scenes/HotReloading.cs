using UnityEngine;
using SHADERGEAR.OutlineEngine; 

public class HotReloading : MonoBehaviour
{
    [SerializeField] OutlineEngine outlineEngine;

    void Start()
    {
            
    }

    void Update()
    {
        // outlineEngine.Outline.Color = Random.ColorHSV();
        // outlineEngine.Outline.Softness = Random.Range(0f, 1f);
        outlineEngine.Outline.Softness += Time.deltaTime;
        // outlineEngine.outlinePass.material.SetColor("_Color", outlineEngine.Outline.Color);
        // outlineEngine.Refresh();
    }
}
