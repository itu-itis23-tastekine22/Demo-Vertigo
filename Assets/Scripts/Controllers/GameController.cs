using UnityEngine;
using UnityEngine.Serialization;
using VertigoWheel.Core;
using VertigoWheel.Data;
using VertigoWheel.Events;
using VertigoWheel.Infrastructure;
using VertigoWheel.Presenters;
using VertigoWheel.Views;
using System.Collections;

namespace VertigoWheel.Controllers
{
    public class GameController : MonoBehaviour
    {
        #region Serialized Fields

        [Header("Configuration")]
        [SerializeField, FormerlySerializedAs("zoneSettings")] private ZoneSettings _zoneSettings;
        [SerializeField] private RewardCatalog _rewardCatalog;

        [Header("Views")]
        [SerializeField, FormerlySerializedAs("wheelView")] private WheelView _wheelView;
        [SerializeField, FormerlySerializedAs("rewardsPanelView")] private RewardsPanelView _rewardsPanelView;
        [SerializeField, FormerlySerializedAs("zoneBarView")] private ZoneBarView _zoneBarView;
        [SerializeField, FormerlySerializedAs("bombPopupView")] private BombPopupView _bombPopupView;
        [SerializeField] private WalletPanelView _walletPanelView;

        #endregion

        #region Fields

        private IEventBus _eventBus;
        private GameSession _session;
        private RunRewardsPresenter _runRewardsPresenter;
        private WalletPresenter _walletPresenter;
        private AddressableSpriteLoader _spriteLoader;

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            _spriteLoader = new AddressableSpriteLoader();
            _eventBus = new EventBus();

            IRandomProvider randomProvider = new UnityRandomProvider();
            RewardInventory inventory = new RewardInventory(_eventBus);
            WheelBuilder wheelBuilder = new WheelBuilder(_zoneSettings, randomProvider);
            SpinResolver spinResolver = new SpinResolver(randomProvider);
            IWalletStorage walletStorage = new PlayerPrefsWalletStorage();
            IWallet wallet = new Wallet(walletStorage, _eventBus);

            _session = new GameSession(wheelBuilder, spinResolver, inventory, wallet, _eventBus);
            _runRewardsPresenter = new RunRewardsPresenter(inventory, _rewardsPanelView, _eventBus);
            _walletPresenter = new WalletPresenter(wallet, _rewardCatalog, _walletPanelView, _eventBus);

            _wheelView.Initialize(_eventBus);
            _rewardsPanelView.Initialize(_eventBus);
            _bombPopupView.Initialize(_eventBus);
        }

        private void OnEnable()
        {
            if (_eventBus == null)
            {
                return;
            }

            _eventBus.Subscribe<SpinRequestedEvent>(HandleSpinRequested);
            _eventBus.Subscribe<SpinAnimationCompletedEvent>(HandleSpinAnimationCompleted);
            _eventBus.Subscribe<LeaveRequestedEvent>(HandleLeaveRequested);
            _eventBus.Subscribe<GiveUpRequestedEvent>(HandleGiveUpRequested);
            _eventBus.Subscribe<ZoneChangedEvent>(HandleZoneChanged);
            _eventBus.Subscribe<RunStateChangedEvent>(HandleRunStateChanged);

            _runRewardsPresenter.Enable();
            _walletPresenter.Enable();
        }

        private void OnDisable()
        {
            if (_eventBus == null)
            {
                return;
            }

            _eventBus.Unsubscribe<SpinRequestedEvent>(HandleSpinRequested);
            _eventBus.Unsubscribe<SpinAnimationCompletedEvent>(HandleSpinAnimationCompleted);
            _eventBus.Unsubscribe<LeaveRequestedEvent>(HandleLeaveRequested);
            _eventBus.Unsubscribe<GiveUpRequestedEvent>(HandleGiveUpRequested);
            _eventBus.Unsubscribe<ZoneChangedEvent>(HandleZoneChanged);
            _eventBus.Unsubscribe<RunStateChangedEvent>(HandleRunStateChanged);

            _runRewardsPresenter.Disable();
            _walletPresenter.Disable();
        }

        private IEnumerator Start()
        {
            _bombPopupView.Hide();
            _wheelView.SetSpinInteractable(false);
            _rewardsPanelView.SetLeaveInteractable(false);
            _zoneBarView.Initialize(_zoneSettings);

            yield return _spriteLoader.LoadAll(_zoneSettings, _rewardCatalog);

            _walletPresenter.Refresh();
            _session.StartNewRun();
        }

        private void OnDestroy()
        {
            if (_spriteLoader != null)
            {
                _spriteLoader.ReleaseAll();
            }
        }

        #endregion

        #region Handlers

        private void HandleSpinRequested(SpinRequestedEvent spinRequested)
        {
            if (_session.TryStartSpin(out int sliceIndex))
            {
                _wheelView.PlaySpin(sliceIndex);
            }
        }

        private void HandleSpinAnimationCompleted(SpinAnimationCompletedEvent spinCompleted)
        {
            _session.CompleteSpin();
        }

        private void HandleLeaveRequested(LeaveRequestedEvent leaveRequested)
        {
            if (_session.TryLeave())
            {
                _session.StartNewRun();
            }
        }

        private void HandleGiveUpRequested(GiveUpRequestedEvent giveUpRequested)
        {
            _bombPopupView.Hide();
            _session.StartNewRun();
        }

        private void HandleZoneChanged(ZoneChangedEvent zoneChanged)
        {
            _wheelView.ShowWheel(_session.CurrentWheel);
            _zoneBarView.SetCurrentZone(zoneChanged.Zone);
        }

        private void HandleRunStateChanged(RunStateChangedEvent stateChanged)
        {
            _wheelView.SetSpinInteractable(_session.CanSpin);
            _rewardsPanelView.SetLeaveInteractable(_session.CanLeave);

            if (stateChanged.State == RunState.Dead)
            {
                _bombPopupView.Show();
            }
        }

        #endregion
    }
}