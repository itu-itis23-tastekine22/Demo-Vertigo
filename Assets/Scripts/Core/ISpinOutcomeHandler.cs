using VertigoWheel.Data;

namespace VertigoWheel.Core
{
    public interface ISpinOutcomeHandler
    {
        void CollectReward(RewardData reward, int amount);

        void AdvanceZone();

        void EndRun();
    }
}