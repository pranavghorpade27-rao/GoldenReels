using System.Collections;
using NUnit.Framework;
using SlotGame.Runtime;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace SlotGame.Tests.PlayMode
{
    public sealed class GameSceneTests
    {
        private static IEnumerator LoadGame()
        {
            yield return SceneManager.LoadSceneAsync("Game");
            yield return null;
        }

        [UnityTest]
        public IEnumerator SceneContainsFullyWiredController()
        {
            yield return LoadGame();

            var controller = Object.FindFirstObjectByType<GameController>();

            Assert.IsNotNull(controller, "GameController was not found in the scene.");
            Assert.IsTrue(controller.HasValidSetup, "GameController is missing one or more serialized references.");
            Assert.IsNotNull(controller.Session);
            Assert.AreEqual(1000, controller.Session.Wallet.Balance);
            Assert.AreEqual(3, controller.Reels.Length);
        }

        [UnityTest]
        public IEnumerator ReelsShowSymbolSprites()
        {
            yield return LoadGame();

            var controller = Object.FindFirstObjectByType<GameController>();

            foreach (var reel in controller.Reels)
            {
                Assert.IsNotNull(reel);
                Assert.AreEqual(3, reel.RowCount);
                foreach (var cell in reel.Cells)
                {
                    Assert.IsNotNull(cell, "Reel cell is missing.");
                    Assert.IsNotNull(cell.sprite, "Reel cell has no symbol sprite assigned.");
                }
            }
        }

        [UnityTest]
        public IEnumerator SpinRunsToCompletionAndUpdatesSession()
        {
            yield return LoadGame();

            var controller = Object.FindFirstObjectByType<GameController>();
            controller.ConfigureTiming(0.05f, 0.02f, 0.05f);

            controller.OnSpinPressed();

            yield return new WaitForSeconds(1.2f);

            Assert.AreEqual(1, controller.Session.SpinCount);
            Assert.IsFalse(controller.IsSpinning);
            Assert.GreaterOrEqual(controller.Session.LastWin, 0);
        }

        [UnityTest]
        public IEnumerator BetButtonsChangeTotalBet()
        {
            yield return LoadGame();

            var controller = Object.FindFirstObjectByType<GameController>();
            long before = controller.Session.TotalBet;

            controller.Session.IncreaseBet();
            yield return null;

            Assert.Greater(controller.Session.TotalBet, before);
        }
    }
}
