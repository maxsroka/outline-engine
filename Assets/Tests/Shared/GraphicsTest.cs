using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.TestTools.Graphics;
using System.Collections;
using UnityEngine.SceneManagement;
using NUnit.Framework;

public class GraphicsTest
{
    [UnityTest]
    [UseGraphicsTestCases]
    [PrebuildSetup("SetupGraphicsTestCases")]
    public IEnumerator Run(GraphicsTestCase testCase)
    {
        SceneManager.LoadScene(testCase.ScenePath);

        for (int i = 0; i < 60; i++)
        {
            yield return null;
        }

        var camera = Camera.main;
        Assert.NotNull(camera);

        var autoRP = GameObject.FindAnyObjectByType<AutoRP>();
        Assert.NotNull(autoRP);

        var settings = GameObject.FindAnyObjectByType<GraphicsTestSettings>();
        Assert.NotNull(settings);

        ImageAssert.AreEqual(testCase.ReferenceImage, camera, settings.ImageComparisonSettings);
    }
}
