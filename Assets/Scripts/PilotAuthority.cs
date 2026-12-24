namespace PlaneCrashSandbox
{
    public class PilotAuthority
    {
        public const int UnlockCost = 330;
        private const string AuthorityKey = "PCS_PILOT_AUTHORITY";

        public bool IsUnlocked =>
            UnityEngine.PlayerPrefs.GetInt(AuthorityKey, 0) == 1;

        public bool TryUnlock(CrashPointsWallet wallet)
        {
            if (wallet == null || IsUnlocked) return false;
            if (!wallet.TrySpend(UnlockCost)) return false;

            UnityEngine.PlayerPrefs.SetInt(AuthorityKey, 1);
            UnityEngine.PlayerPrefs.Save();
            return true;
        }
    }
}
