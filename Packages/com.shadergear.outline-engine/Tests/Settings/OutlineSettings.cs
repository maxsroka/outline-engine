using NUnit.Framework;

namespace SHADERGEAR.OutlineEngine.Tests
{
    public class OutlineSettingsTests
    {
        [Test]
        public void CreatingDoesNotThrow()
        {
            new OutlineSettings();
        }

        [Test]
        public void ValidatesWidth()
        {
            var settings = new OutlineSettings();
            settings.Width = 0;
            settings.Validate();

            Assert.AreEqual(1, settings.Width);
        }

        [Test]
        public void ValidatesSoftness()
        {
            var settings = new OutlineSettings();
            
            settings.Softness = -1;
            settings.Validate();
            Assert.AreEqual(0, settings.Softness);

            settings.Softness = 2;
            settings.Validate();
            Assert.AreEqual(1, settings.Softness);
        }
    }
}