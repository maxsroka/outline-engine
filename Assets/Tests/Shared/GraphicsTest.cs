using UnityEngine;
using UnityEngine.TestTools;
using UnityEditor.TestTools;
using UnityEditor.TestTools.Graphics;
using UnityEngine.TestTools.Graphics;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using NUnit.Framework;

public class GraphicsTest : IPrebuildSetup
{
    public void Setup()
    {
        SetupGraphicsTestCases.Setup();
    }

    [UnityTest]
    [UseGraphicsTestCases]
    public IEnumerator Run(GraphicsTestCase testCase)
    {
        SceneManager.LoadScene(testCase.ScenePath);
        yield return null;

        var camera = Camera.main;
        Assert.NotNull(camera);

        var autoRP = GameObject.FindAnyObjectByType<AutoRP>();
        Assert.NotNull(autoRP);

        var settings = GameObject.FindAnyObjectByType<GraphicsTestSettings>();
        Assert.NotNull(settings);

        ImageAssert.AreEqual(testCase.ReferenceImage, camera, settings.ImageComparisonSettings);
    }
}
