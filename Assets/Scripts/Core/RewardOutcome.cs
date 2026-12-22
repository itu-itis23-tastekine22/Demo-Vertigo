using System;
using UnityEngine;
using VertigoWheel.Data;

namespace VertigoWheel.Core
{
    public sealed class RewardOutcome : ISliceOutcome
    {
        #region Fields

        private readonly RewardData _reward;
        private readonly int _amount;

        #endregion

        #region Constructor

        public RewardOutcome(RewardData reward, int amount)
        {
            if (!reward)
            {
                throw new ArgumentNullException(nameof(reward));
            }

            _reward = reward;
            _amount = amount;
        }

        #endregion

        #region Properties

        public RewardData Reward
        {
            get { return _reward; }
        }

        public Sprite Icon
        {
            get { return _reward.Icon; }
        }

        public int Amount
        {
            get { return _amount; }
        }

        #endregion

        #region Public API

        public void Apply(ISpinOutcomeHandler handler)
        {
            handler.CollectReward(_reward, _amount);
            handler.AdvanceZone();
        }

        #endregion
    }
}