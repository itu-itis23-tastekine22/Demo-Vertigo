using System;
using System.Collections.Generic;
using VertigoWheel.Events;

namespace VertigoWheel.Core
{
    public sealed class Wallet : IWallet
    {
        #region Fields

        private readonly Dictionary<string, int> _balances;
        private readonly IWalletStorage _storage;
        private readonly IEventBus _eventBus;

        #endregion

        #region Constructor

        public Wallet(IWalletStorage storage, IEventBus eventBus)
        {
            if (storage == null)
            {
                throw new ArgumentNullException(nameof(storage));
            }

            if (eventBus == null)
            {
                throw new ArgumentNullException(nameof(eventBus));
            }

            _storage = storage;
            _eventBus = eventBus;
            _balances = storage.Load();
        }

        #endregion

        #region Properties

        public IReadOnlyDictionary<string, int> Balances
        {
            get { return _balances; }
        }

        #endregion

        #region Public API

        public int GetBalance(string itemId)
        {
            if (_balances.TryGetValue(itemId, out int balance))
            {
                return balance;
            }

            return 0;
        }

        public void Deposit(string itemId, int amount)
        {
            AddToBalance(itemId, amount);
            SaveAndNotify();
        }

        public void DepositAll(IReadOnlyList<WalletDeposit> deposits)
        {
            if (deposits.Count == 0)
            {
                return;
            }

            for (int depositIndex = 0; depositIndex < deposits.Count; depositIndex++)
            {
                WalletDeposit deposit = deposits[depositIndex];
                AddToBalance(deposit.ItemId, deposit.Amount);
            }

            SaveAndNotify();
        }

        public bool TrySpend(string itemId, int amount)
        {
            ValidateItemId(itemId);
            ValidateAmount(amount);

            int balance = GetBalance(itemId);

            if (balance < amount)
            {
                return false;
            }

            int remainingBalance = balance - amount;

            if (remainingBalance == 0)
            {
                _balances.Remove(itemId);
            }
            else
            {
                _balances[itemId] = remainingBalance;
            }

            SaveAndNotify();
            return true;
        }

        #endregion

        #region Helpers

        private void AddToBalance(string itemId, int amount)
        {
            ValidateItemId(itemId);
            ValidateAmount(amount);

            _balances[itemId] = GetBalance(itemId) + amount;
        }

        private static void ValidateItemId(string itemId)
        {
            if (string.IsNullOrEmpty(itemId))
            {
                throw new ArgumentException("Item id cannot be empty.", nameof(itemId));
            }
        }

        private static void ValidateAmount(int amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(amount), "Amount must be positive.");
            }
        }

        private void SaveAndNotify()
        {
            _storage.Save(_balances);
            _eventBus.Publish(new WalletChangedEvent());
        }

        #endregion
    }
}