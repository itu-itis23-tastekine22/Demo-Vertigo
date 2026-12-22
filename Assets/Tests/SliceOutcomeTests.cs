using NUnit.Framework;
using VertigoWheel.Core;
using VertigoWheel.Data;

namespace VertigoWheel.Tests
{
    public class SliceOutcomeTests
    {
        #region Test Doubles

        private sealed class RecordingOutcomeHandler : ISpinOutcomeHandler
        {
            public RewardData CollectedReward { get; private set; }

            public int CollectedAmount { get; private set; }

            public bool HasAdvancedZone { get; private set; }

            public bool HasEndedRun { get; private set; }

            public void CollectReward(RewardData reward, int amount)
            {
                CollectedReward = reward;
                CollectedAmount = amount;
            }

            public void AdvanceZone()
            {
                HasAdvancedZone = true;
            }

            public void EndRun()
            {
                HasEndedRun = true;
            }
        }

        #endregion

        #region Setup

        private TestAssetFactory _factory;

        [SetUp]
        public void SetUp()
        {
            _factory = new TestAssetFactory();
        }

        [TearDown]
        public void TearDown()
        {
            _factory.DestroyAll();
        }

        #endregion

        #region Tests

        [Test]
        public void RewardOutcome_Apply_CollectsRewardAndAdvancesZone()
        {
            RewardData gold = _factory.CreateReward("Reward_Gold", true);
            RewardOutcome outcome = new RewardOutcome(gold, 25);
            RecordingOutcomeHandler handler = new RecordingOutcomeHandler();

            outcome.Apply(handler);

            Assert.AreSame(gold, handler.CollectedReward);
            Assert.AreEqual(25, handler.CollectedAmount);
            Assert.IsTrue(handler.HasAdvancedZone);
            Assert.IsFalse(handler.HasEndedRun);
        }

        [Test]
        public void BombOutcome_Apply_EndsRunWithoutReward()
        {
            BombOutcome outcome = new BombOutcome(null);
            RecordingOutcomeHandler handler = new RecordingOutcomeHandler();

            outcome.Apply(handler);

            Assert.IsTrue(handler.HasEndedRun);
            Assert.IsFalse(handler.HasAdvancedZone);
            Assert.IsNull(handler.CollectedReward);
        }

        [Test]
        public void BombOutcome_HasNoAmountLabel()
        {
            Assert.AreEqual(0, new BombOutcome(null).Amount);
        }

        #endregion
    }
}