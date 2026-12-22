using System;
using System.Collections.Generic;
using UnityEngine;
using VertigoWheel.Core;

namespace VertigoWheel.Infrastructure
{
    public sealed class PlayerPrefsWalletStorage : IWalletStorage
    {
        #region Constants

        private const string SAVE_KEY = "VertigoWheel.Wallet.v2";

        #endregion

        #region Public API

        public Dictionary<string, int> Load()
        {
            Dictionary<string, int> balances = new Dictionary<string, int>();

            if (!PlayerPrefs.HasKey(SAVE_KEY))
            {
                return balances;
            }

            WalletSaveData saveData = JsonUtility.FromJson<WalletSaveData>(PlayerPrefs.GetString(SAVE_KEY));

            if (saveData == null)
            {
                return balances;
            }

            IReadOnlyList<WalletSaveEntry> entries = saveData.Entries;

            for (int entryIndex = 0; entryIndex < entries.Count; entryIndex++)
            {
                WalletSaveEntry entry = entries[entryIndex];
                balances[entry.Id] = entry.Amount;
            }

            return balances;
        }

        public void Save(IReadOnlyDictionary<string, int> balances)
        {
            WalletSaveData saveData = new WalletSaveData();

            foreach (KeyValuePair<string, int> balance in balances)
            {
                saveData.Add(new WalletSaveEntry(balance.Key, balance.Value));
            }

            PlayerPrefs.SetString(SAVE_KEY, JsonUtility.ToJson(saveData));
            PlayerPrefs.Save();
        }

        #endregion

        #region Save Format

        [Serializable]
        private sealed class WalletSaveData
        {
            [SerializeField] private List<WalletSaveEntry> _entries = new List<WalletSaveEntry>();

            public IReadOnlyList<WalletSaveEntry> Entries
            {
                get { return _entries; }
            }

            public void Add(WalletSaveEntry entry)
            {
                _entries.Add(entry);
            }
        }

        [Serializable]
        private sealed class WalletSaveEntry
        {
            [SerializeField] private string _id;
            [SerializeField] private int _amount;

            public WalletSaveEntry(string id, int amount)
            {
                _id = id;
                _amount = amount;
            }

            public string Id
            {
                get { return _id; }
            }

            public int Amount
            {
                get { return _amount; }
            }
        }

        #endregion
    }
}