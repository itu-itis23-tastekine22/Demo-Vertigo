using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace VertigoWheel.Views
{
    public class WheelSliceView : MonoBehaviour
    {
        #region Serialized Fields

        [SerializeField, FormerlySerializedAs("iconImage")] private Image _iconImage;
        [SerializeField, FormerlySerializedAs("amountText")] private TMP_Text _amountText;

        #endregion

        #region Unity Lifecycle

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (!_iconImage)
            {
                _iconImage = GetComponentInChildren<Image>(true);
            }

            if (!_amountText)
            {
                _amountText = GetComponentInChildren<TMP_Text>(true);
            }
        }
#endif

        #endregion

        #region Public API

        public void Show(Sprite icon, int amount)
        {
            _iconImage.sprite = icon;

            bool hasAmount = amount > 0;
            _amountText.gameObject.SetActive(hasAmount);

            if (hasAmount)
            {
                _amountText.text = AmountFormatter.Format(amount);
            }
        }

        #endregion
    }
}