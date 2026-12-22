using System;
using System.Collections.Generic;
using NUnit.Framework;
using VertigoWheel.Core;
using VertigoWheel.Events;

namespace VertigoWheel.Tests
{
    public class WalletTests
    {
        #region Constants

        private const string GOLD_ID = "Reward_Gold";
        private const string CASH_ID = "Reward_Cash";

        #endregion

        #region Deposit

        [Test]
        public void Deposit_IsRestoredByANewWalletInstance()
        {
            InMemoryWalletStorage storage = new InMemoryWalletStorage();
            Wallet wallet = new Wallet(storage, new EventBus());

            wallet.Deposit(GOLD_ID, 25);
            Wallet reloadedWallet = new Wallet(storage, new EventBus());

            Assert.AreEqual(25, reloadedWallet.GetBalance(GOLD_ID));
        }

        [Test]
        public void Deposit_NewCurrencyIds_AreSupportedWithoutCodeChanges()
        {
            Wallet wallet = new Wallet(new InMemoryWalletStorage(), new EventBus());

            wallet.Deposit("Currency_Gem", 3);
            wallet.Deposit("Currency_Ticket", 7);

            Assert.AreEqual(3, wallet.GetBalance("Currency_Gem"));
            Assert.AreEqual(7, wallet.GetBalance("Currency_Ticket"));
        }

        [Test]
        public void DepositAll_AddsEverythingAndSavesOnce()
        {
            InMemoryWalletStorage storage = new InMemoryWalletStorage();
            Wallet wallet = new Wallet(storage, new EventBus());
            List<WalletDeposit> deposits = new List<WalletDeposit>
            {
                new WalletDeposit(GOLD_ID, 10),
                new WalletDeposit(CASH_ID, 50)
            };

            wallet.DepositAll(deposits);

            Assert.AreEqual(10, wallet.GetBalance(GOLD_ID));
            Assert.AreEqual(50, wallet.GetBalance(CASH_ID));
            Assert.AreEqual(1, storage.SaveCount);
        }

        [Test]
        public void Deposit_NonPositiveAmount_Throws()
        {
            Wallet wallet = new Wallet(new InMemoryWalletStorage(), new EventBus());

            Assert.Throws<ArgumentOutOfRangeException>(() => wallet.Deposit(GOLD_ID, 0));
        }

        #endregion

        #region Spend

        [Test]
        public void TrySpend_WithEnoughBalance_DeductsAndPersists()
        {
            InMemoryWalletStorage storage = new InMemoryWalletStorage();
            Wallet wallet = new Wallet(storage, new EventBus());
            wallet.Deposit(GOLD_ID, 30);

            bool isSpent = wallet.TrySpend(GOLD_ID, 20);
            Wallet reloadedWallet = new Wallet(storage, new EventBus());

            Assert.IsTrue(isSpent);
            Assert.AreEqual(10, wallet.GetBalance(GOLD_ID));
            Assert.AreEqual(10, reloadedWallet.GetBalance(GOLD_ID));
        }

        [Test]
        public void TrySpend_WithInsufficientBalance_ChangesNothing()
        {
            InMemoryWalletStorage storage = new InMemoryWalletStorage();
            Wallet wallet = new Wallet(storage, new EventBus());
            wallet.Deposit(GOLD_ID, 5);
            int saveCountBeforeSpend = storage.SaveCount;

            bool isSpent = wallet.TrySpend(GOLD_ID, 20);

            Assert.IsFalse(isSpent);
            Assert.AreEqual(5, wallet.GetBalance(GOLD_ID));
            Assert.AreEqual(saveCountBeforeSpend, storage.SaveCount);
        }

        [Test]
        public void TrySpend_EntireBalance_RemovesTheEntry()
        {
            Wallet wallet = new Wallet(new InMemoryWalletStorage(), new EventBus());
            wallet.Deposit(GOLD_ID, 15);

            Assert.IsTrue(wallet.TrySpend(GOLD_ID, 15));
            Assert.IsFalse(wallet.Balances.ContainsKey(GOLD_ID));
        }

        #endregion
    }
}