using UnityEngine;

namespace SHADERGEAR.OutlineEngine
{
    [RequireComponent(typeof(MeshRenderer))]
    public class OutlineRenderer : MonoBehaviour
    {
        [field: SerializeField]
        public OutlineEngine Engine { get; set; }
        
        [field: SerializeField]
        public int Id { get; set; }

        [field: SerializeField]
        public Color Color { get; private set; }
        public Renderer MeshRenderer { get; private set; }

        void OnValidate()
        {
            MeshRenderer = GetComponent<MeshRenderer>();
            Engine.Renderers.Add(this);
        }
    }
}