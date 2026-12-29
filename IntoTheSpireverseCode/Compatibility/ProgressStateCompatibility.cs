using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Saves;

namespace IntoTheSpireverse.IntoTheSpireverseCode.Compatibility;

public static class ProgressStateCompatibility
{
    // 111 = Wins / NumberOfRuns properties
    // 115 = GetTotalNumberOfWins() / GetTotalNumberOfRuns()
    private static readonly MethodInfo? v115GetTotalNumberOfWins;
    private static readonly MethodInfo? v115GetTotalNumberOfRuns;
    private static readonly MethodInfo? v111WinsGetter;
    private static readonly MethodInfo? v111NumberOfRunsGetter;

    static ProgressStateCompatibility()
    {
        v115GetTotalNumberOfWins = AccessTools.Method(typeof(ProgressState), "GetTotalNumberOfWins");
        v115GetTotalNumberOfRuns = AccessTools.Method(typeof(ProgressState), "GetTotalNumberOfRuns");
        v111WinsGetter = AccessTools.PropertyGetter(typeof(ProgressState), "Wins");
        v111NumberOfRunsGetter = AccessTools.PropertyGetter(typeof(ProgressState), "NumberOfRuns");

        if ((v115GetTotalNumberOfWins is null || v115GetTotalNumberOfRuns is null)
            && (v111WinsGetter is null || v111NumberOfRunsGetter is null))
        {
            throw new MethodAccessException("No valid signature for ProgressState total wins/runs found!");
        }
    }

    public static float GetTotalWinRate(ProgressState progress)
    {
        if (v115GetTotalNumberOfWins is not null && v115GetTotalNumberOfRuns is not null)
        {
            return (float)(int)v115GetTotalNumberOfWins.Invoke(progress, [])
                   / (int)v115GetTotalNumberOfRuns.Invoke(progress, []);
        }

        if (v111WinsGetter is not null && v111NumberOfRunsGetter is not null)
        {
            return (float)(int)v111WinsGetter.Invoke(progress, [])
                   / (int)v111NumberOfRunsGetter.Invoke(progress, []);
        }

        throw new MissingMethodException("No valid signature for ProgressState total wins/runs found!");
    }
}
