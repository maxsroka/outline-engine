using NUnit.Framework;
using UnityEngine;

namespace SHADERGEAR.OutlineEngine.Tests
{
    public class RendererFeatureTests
    {
        [Test]
        public void CreatingInstanceDoesNotThrow()
        {
            ScriptableObject.CreateInstance<OutlineEngine>();
        }

        [Test]
        public void CreatingResourcesDoesNotThrow()
        {
            var outlineEngine = ScriptableObject.CreateInstance<OutlineEngine>();
            outlineEngine.Create();
        }

        [Test]
        public void DisposingResourcesDoesNotThrow()
        {
            var outlineEngine = ScriptableObject.CreateInstance<OutlineEngine>();
            outlineEngine.Create();
            outlineEngine.Dispose();
        }

        [Test]
        public void DestroyingInstanceDoesNotThrow()
        {
            var outlineEngine = ScriptableObject.CreateInstance<OutlineEngine>();
            ScriptableObject.DestroyImmediate(outlineEngine);
        }
    }
}