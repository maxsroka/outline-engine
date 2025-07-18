using UnityEngine;
using SHADERGEAR.OutlineEngine; 

public class HotReloading : MonoBehaviour
{
    [SerializeField] OutlineEngine outlineEngine;
    [SerializeField] int width;
    [SerializeField] Texture2D texSrc;
    [SerializeField] Vector2 texScale;
    [SerializeField] Vector2 texOffset;
    [SerializeField] float texRot;
    [SerializeField] float texAnimSpeed;
    [SerializeField] float texAnimDir;

    void Start()
    {
            
    }

    void Update()
    {
        outlineEngine.Outline.Width = width;
        outlineEngine.Outline.TextureScale = texScale;
        outlineEngine.Outline.TextureOffset = texOffset;
        outlineEngine.Outline.TextureSource = texSrc;
        outlineEngine.Outline.TextureRotation = texRot;
        outlineEngine.Outline.TextureAnimationSpeed = texAnimSpeed;
        outlineEngine.Outline.TextureAnimationDirection = texAnimDir;
    }
}
