using NUnit.Framework;

namespace SHADERGEAR.OutlineEngine.Tests
{
    public class RenderingSettingsTests
    {
        [Test]
        public void CreatingDoesNotThrow()
        {
            new RenderingSettingsTests();
        }

        [Test]
        public void ValidatesOccluders()
        {
            var settings = new RenderingSettings();
            settings.Occlusion = RenderingOcclusion.RenderNotOccluded;
            settings.Targets = 0b1001;
            settings.Occluders = 0b1011;
            settings.Validate();

            Assert.AreEqual(0b0010, settings.Occluders.value);
        }
    }
}