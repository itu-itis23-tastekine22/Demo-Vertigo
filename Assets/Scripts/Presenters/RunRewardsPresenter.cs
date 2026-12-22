using System;
using System.Collections.Generic;
using VertigoWheel.Core;
using VertigoWheel.Data;
using VertigoWheel.Events;
using VertigoWheel.Views;

namespace VertigoWheel.Presenters
{
    public sealed class RunRewardsPresenter
    {
        #region Fields

        private readonly RewardInventory _inventory;
        private readonly RewardsPanelView _view;
        private readonly IEventBus _eventBus;
        private readonly List<RewardListEntry> _entries = new List<RewardListEntry>();

        #endregion

        #region Constructor

        public RunRewardsPresenter(RewardInventory inventory, RewardsPanelView view, IEventBus eventBus)
        {
            if (inventory == null)
            {
                throw new ArgumentNullException(nameof(inventory));
            }

            if (!view)
            {
                throw new ArgumentNullException(nameof(view));
            }

            if (eventBus == null)
            {
                throw new ArgumentNullException(nameof(eventBus));
            }

            _inventory = inventory;
            _view = view;
            _eventBus = eventBus;
        }

        #endregion

        #region Public API

        public void Enable()
        {
            _eventBus.Subscribe<RunInventoryChangedEvent>(HandleInventoryChanged);
        }

        public void Disable()
        {
            _eventBus.Unsubscribe<RunInventoryChangedEvent>(HandleInventoryChanged);
        }

        public void Refresh()
        {
            _entries.Clear();

            foreach (KeyValuePair<RewardData, int> item in _inventory.Items)
            {
                _entries.Add(new RewardListEntry(item.Key.Icon, item.Value));
            }

            _view.ShowRewards(_entries);
        }

        #endregion

        #region Handlers

        private void HandleInventoryChanged(RunInventoryChangedEvent inventoryChanged)
        {
            Refresh();
        }

        #endregion
    }
}