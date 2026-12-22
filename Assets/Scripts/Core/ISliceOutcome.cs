using UnityEngine;

namespace VertigoWheel.Core
{
    // A slice kind. Amount 0 means the slice shows no amount label.
    public interface ISliceOutcome
    {
        Sprite Icon { get; }

        int Amount { get; }

        void Apply(ISpinOutcomeHandler handler);
    }
}