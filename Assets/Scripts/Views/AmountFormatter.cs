using System.Globalization;

namespace VertigoWheel.Views
{
    public static class AmountFormatter
    {
        #region Constants

        private const int THOUSAND = 1000;
        private const int MILLION = 1000000;
        private const string AMOUNT_PREFIX = "x";
        private const string THOUSAND_SUFFIX = "K";
        private const string MILLION_SUFFIX = "M";
        private const string ABBREVIATION_FORMAT = "0.#";

        #endregion

        #region Public API

        public static string Format(int amount)
        {
            if (amount >= MILLION)
            {
                return AMOUNT_PREFIX + Abbreviate(amount / (float)MILLION) + MILLION_SUFFIX;
            }

            if (amount >= THOUSAND)
            {
                return AMOUNT_PREFIX + Abbreviate(amount / (float)THOUSAND) + THOUSAND_SUFFIX;
            }

            return AMOUNT_PREFIX + amount.ToString(CultureInfo.InvariantCulture);
        }

        #endregion

        #region Helpers

        private static string Abbreviate(float value)
        {
            return value.ToString(ABBREVIATION_FORMAT, CultureInfo.InvariantCulture);
        }

        #endregion
    }
}