using System;
using System.Collections.Generic;

namespace PlaneCrashSandbox
{
    public class EmergencyScenarioManager
    {
        // Fictional game events. These labels do not describe real aircraft procedures.
        public static readonly List<string> ScenarioNames = new List<string>
        {
            "푸고이드",
            "엔진 동시 고장",
            "화장실 장애",
            "연쇄 고장",
            "C10 코드 고장",
            "H8 스트링거 휘어짐",
            "중공 분해",
            "유압 고장",
            "급격 감압",
            "폭발 감압",
            "공중 분해"
        };

        public string SelectedScenario { get; private set; }
        public bool IsScenarioRunning { get; private set; }

        public event Action<string> ScenarioStarted;
        public event Action ScenarioEnded;

        public bool StartScenario(string scenarioName)
        {
            if (IsScenarioRunning || !ScenarioNames.Contains(scenarioName))
                return false;

            SelectedScenario = scenarioName;
            IsScenarioRunning = true;
            ScenarioStarted?.Invoke(scenarioName);
            return true;
        }

        public void EndScenario()
        {
            if (!IsScenarioRunning) return;

            IsScenarioRunning = false;
            SelectedScenario = null;
            ScenarioEnded?.Invoke();
        }
    }
}
