using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace IntoTheSpireverse.IntoTheSpireverseCode.Nodes.Resources;

// The counter next to the current energy, not the node scene
public partial class NBloodCounter : Control
{
    public const string Scene = "res://IntoTheSpireverse/scenes/combat/blood_counter.tscn";

}

[HarmonyPatch]
internal static class NBloodCounterPatches
{

    [HarmonyPatch(typeof(NCombatUi), nameof(NCombatUi._Ready))]
    [HarmonyPostfix]
    internal static void AddBloodCounter(NCombatUi __instance)
    {
        NBloodCounter counter = ResourceLoader.Load<PackedScene>(NBloodCounter.Scene).Instantiate<NBloodCounter>();

        __instance.EnergyCounterContainer.AddChildSafely(counter);
    }
}
