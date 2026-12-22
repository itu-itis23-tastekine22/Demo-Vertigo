namespace VertigoWheel.Core
{
    public readonly struct WalletDeposit
    {
        public WalletDeposit(string itemId, int amount)
        {
            ItemId = itemId;
            Amount = amount;
        }

        public string ItemId { get; }

        public int Amount { get; }
    }
}