using System;
using System.Collections.Generic;
using VertigoWheel.Data;
using VertigoWheel.Events;

namespace VertigoWheel.Core
{
    public sealed class GameSession : ISpinOutcomeHandler
    {
        #region Constants

        private const int FIRST_ZONE = 1;
        private const int NO_PENDING_SLICE = -1;

        #endregion

        #region Fields

        private readonly WheelBuilder _wheelBuilder;
        private readonly SpinResolver _spinResolver;
        private readonly RewardInventory _inventory;
        private readonly IWallet _wallet;
        private readonly IEventBus _eventBus;

        private int _currentZone;
        private RunState _state;
        private RuntimeWheel _currentWheel;
        private int _pendingSliceIndex = NO_PENDING_SLICE;

        #endregion

        #region Constructor

        public GameSession(WheelBuilder wheelBuilder, SpinResolver spinResolver, RewardInventory inventory, IWallet wallet, IEventBus eventBus)
        {
            if (wheelBuilder == null)
            {
                throw new ArgumentNullException(nameof(wheelBuilder));
            }

            if (spinResolver == null)
            {
                throw new ArgumentNullException(nameof(spinResolver));
            }

            if (inventory == null)
            {
                throw new ArgumentNullException(nameof(inventory));
            }

            if (wallet == null)
            {
                throw new ArgumentNullException(nameof(wallet));
            }

            if (eventBus == null)
            {
                throw new ArgumentNullException(nameof(eventBus));
            }

            _wheelBuilder = wheelBuilder;
            _spinResolver = spinResolver;
            _inventory = inventory;
            _wallet = wallet;
            _eventBus = eventBus;
        }

        #endregion

        #region Properties

        public int CurrentZone
        {
            get { return _currentZone; }
        }

        public RunState State
        {
            get { return _state; }
        }

        public RuntimeWheel CurrentWheel
        {
            get { return _currentWheel; }
        }

        public RewardInventory Inventory
        {
            get { return _inventory; }
        }

        public bool CanSpin
        {
            get { return _state == RunState.Idle; }
        }

        public bool CanLeave
        {
            get { return _state == RunState.Idle && _currentWheel.ZoneType.IsLeaveAllowed; }
        }

        #endregion

        #region Public API

        public void StartNewRun()
        {
            _inventory.Clear();
            _currentZone = FIRST_ZONE;
            EnterCurrentZone();
        }

        public bool TryStartSpin(out int sliceIndex)
        {
            if (!CanSpin)
            {
                sliceIndex = NO_PENDING_SLICE;
                return false;
            }

            sliceIndex = _spinResolver.ResolveSliceIndex(_currentWheel.Slices.Count);
            _pendingSliceIndex = sliceIndex;

            SetState(RunState.Spinning);
            _eventBus.Publish(new SpinStartedEvent(sliceIndex));
            return true;
        }

        public void CompleteSpin()
        {
            if (_state != RunState.Spinning)
            {
                throw new InvalidOperationException("CompleteSpin can only be called while the wheel is spinning.");
            }

            ISliceOutcome landedSlice = _currentWheel.Slices[_pendingSliceIndex];
            _pendingSliceIndex = NO_PENDING_SLICE;

            landedSlice.Apply(this);

            if (_state == RunState.Spinning)
            {
                throw new InvalidOperationException($"{landedSlice.GetType().Name} must advance the zone or end the run.");
            }
        }

        public bool TryLeave()
        {
            if (!CanLeave)
            {
                return false;
            }

            BankRunRewards();
            _inventory.Clear();
            SetState(RunState.Left);
            return true;
        }

        #endregion

        #region Spin Outcome Handling

        void ISpinOutcomeHandler.CollectReward(RewardData reward, int amount)
        {
            _inventory.Add(reward, amount);
        }

        void ISpinOutcomeHandler.AdvanceZone()
        {
            _currentZone++;
            EnterCurrentZone();
        }

        void ISpinOutcomeHandler.EndRun()
        {
            _inventory.Clear();
            SetState(RunState.Dead);
        }

        #endregion

        #region Helpers

        private void BankRunRewards()
        {
            List<KeyValuePair<string, int>> deposits = new List<KeyValuePair<string, int>>(_inventory.Items.Count);

            foreach (KeyValuePair<RewardData, int> item in _inventory.Items)
            {
                deposits.Add(new KeyValuePair<string, int>(item.Key.Id, item.Value));
            }

            _wallet.DepositAll(deposits);
        }

        private void EnterCurrentZone()
        {
            _currentWheel = _wheelBuilder.Build(_currentZone);
            _eventBus.Publish(new ZoneChangedEvent(_currentZone));
            SetState(RunState.Idle);
        }

        private void SetState(RunState state)
        {
            _state = state;
            _eventBus.Publish(new RunStateChangedEvent(state));
        }

        #endregion
    }
}