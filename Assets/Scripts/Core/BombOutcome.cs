using UnityEngine;

namespace VertigoWheel.Core
{
    public sealed class BombOutcome : ISliceOutcome
    {
        #region Constants

        private const int NO_AMOUNT = 0;

        #endregion

        #region Fields

        private readonly Sprite _icon;

        #endregion

        #region Constructor

        public BombOutcome(Sprite icon)
        {
            _icon = icon;
        }

        #endregion

        #region Properties

        public Sprite Icon
        {
            get { return _icon; }
        }

        public int Amount
        {
            get { return NO_AMOUNT; }
        }

        #endregion

        #region Public API

        public void Apply(ISpinOutcomeHandler handler)
        {
            handler.EndRun();
        }

        #endregion
    }
}