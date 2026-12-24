namespace PlaneCrashSandbox
{
    public static class LandingReward
    {
        public const int MaximumReward = 514;

        // The landing/scenario scoring system can calculate a proposed reward,
        // then this method safely clamps it to the game's maximum.
        public static int ClampReward(int proposedReward)
        {
            if (proposedReward < 0) return 0;
            if (proposedReward > MaximumReward) return MaximumReward;
            return proposedReward;
        }

        public static int Award(CrashPointsWallet wallet, int proposedReward)
        {
            int reward = ClampReward(proposedReward);
            if (wallet != null) wallet.Add(reward);
            return reward;
        }
    }
}
