using UnityEngine;

namespace PlaneCrashSandbox
{
    public class CrashPointsWallet
    {
        private const string BalanceKey = "PCS_CP_BALANCE";
        public int Balance { get; private set; }

        public CrashPointsWallet()
        {
            Balance = PlayerPrefs.GetInt(BalanceKey, 0);
        }

        public void Add(int amount)
        {
            if (amount <= 0) return;
            Balance += amount;
            Save();
        }

        public bool TrySpend(int amount)
        {
            if (amount < 0 || Balance < amount) return false;
            Balance -= amount;
            Save();
            return true;
        }

        private void Save()
        {
            PlayerPrefs.SetInt(BalanceKey, Balance);
            PlayerPrefs.Save();
        }
    }
}
