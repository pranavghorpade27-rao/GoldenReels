using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;

namespace SlotGame.Tests.PlayMode
{
    public sealed class ScaffoldPlayModeTests
    {
        [UnityTest]
        public IEnumerator PlayModePipeline_Runs()
        {
            yield return null;
            Assert.IsTrue(Application.isPlaying);
        }
    }
}
