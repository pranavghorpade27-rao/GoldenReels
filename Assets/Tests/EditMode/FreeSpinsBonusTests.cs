using NUnit.Framework;
using SlotGame.Core;

namespace SlotGame.Tests.EditMode
{
    public sealed class FreeSpinsBonusTests
    {
        [Test]
        public void StartsInactive()
        {
            var bonus = new FreeSpinsBonus();

            Assert.AreEqual(0, bonus.Remaining);
            Assert.IsFalse(bonus.IsActive);
        }

        [Test]
        public void AddActivatesBonus()
        {
            var bonus = new FreeSpinsBonus();
            bonus.Add(10);

            Assert.AreEqual(10, bonus.Remaining);
            Assert.AreEqual(10, bonus.TotalAwarded);
            Assert.IsTrue(bonus.IsActive);
        }

        [Test]
        public void ConsumeDecrementsRemaining()
        {
            var bonus = new FreeSpinsBonus();
            bonus.Add(2);

            Assert.IsTrue(bonus.TryConsume());
            Assert.AreEqual(1, bonus.Remaining);
            Assert.IsTrue(bonus.TryConsume());
            Assert.IsFalse(bonus.TryConsume());
            Assert.AreEqual(0, bonus.Remaining);
        }

        [Test]
        public void RetriggerStacksRemaining()
        {
            var bonus = new FreeSpinsBonus();
            bonus.Add(10);
            bonus.TryConsume();
            bonus.Add(5);

            Assert.AreEqual(14, bonus.Remaining);
            Assert.AreEqual(15, bonus.TotalAwarded);
        }

        [Test]
        public void ClearEndsBonus()
        {
            var bonus = new FreeSpinsBonus();
            bonus.Add(5);
            bonus.Clear();

            Assert.IsFalse(bonus.IsActive);
            Assert.AreEqual(0, bonus.Remaining);
        }
    }
}
