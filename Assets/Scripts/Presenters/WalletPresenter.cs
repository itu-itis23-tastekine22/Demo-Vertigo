using System;
using System.Collections.Generic;
using VertigoWheel.Core;
using VertigoWheel.Data;
using VertigoWheel.Events;
using VertigoWheel.Views;

namespace VertigoWheel.Presenters
{
    public sealed class WalletPresenter
    {
        #region Fields

        private readonly IWallet _wallet;
        private readonly RewardCatalog _catalog;
        private readonly WalletPanelView _view;
        private readonly IEventBus _eventBus;
        private readonly List<RewardListEntry> _entries = new List<RewardListEntry>();

        #endregion

        #region Constructor

        public WalletPresenter(IWallet wallet, RewardCatalog catalog, WalletPanelView view, IEventBus eventBus)
        {
            if (wallet == null)
            {
                throw new ArgumentNullException(nameof(wallet));
            }

            if (!catalog)
            {
                throw new ArgumentNullException(nameof(catalog));
            }

            if (!view)
            {
                throw new ArgumentNullException(nameof(view));
            }

            if (eventBus == null)
            {
                throw new ArgumentNullException(nameof(eventBus));
            }

            _wallet = wallet;
            _catalog = catalog;
            _view = view;
            _eventBus = eventBus;
        }

        #endregion

        #region Public API

        public void Enable()
        {
            _eventBus.Subscribe<WalletChangedEvent>(HandleWalletChanged);
        }

        public void Disable()
        {
            _eventBus.Unsubscribe<WalletChangedEvent>(HandleWalletChanged);
        }

        public void Refresh()
        {
            _entries.Clear();

            foreach (KeyValuePair<string, int> balance in _wallet.Balances)
            {
                if (_catalog.TryGetReward(balance.Key, out RewardData reward))
                {
                    _entries.Add(new RewardListEntry(reward.Icon, balance.Value));
                }
            }

            _view.ShowBalances(_entries);
        }

        #endregion

        #region Handlers

        private void HandleWalletChanged(WalletChangedEvent walletChanged)
        {
            Refresh();
        }

        #endregion
    }
}