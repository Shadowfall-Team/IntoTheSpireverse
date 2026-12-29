using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace IntoTheSpireverse.IntoTheSpireverseCode.Compatibility;

//Copied from AfterDeathCompat.cs. Not a massive fan, but it is what it is.
[HarmonyPatch]
internal static class ModifyHpLostAfterOstyLateCompat
{
    // 111 = (Creature, decimal, ValueProp, Creature?, CardModel?)
    // 115 = (Creature, decimal, ValueProp, Creature?, CardModel?, DamagePreviewTiming)
    [HarmonyPatch(typeof(AbstractModel), nameof(AbstractModel.ModifyHpLostAfterOstyLate))]
    [HarmonyPostfix]
    internal static void Postfix(AbstractModel __instance, ref decimal __result, object[] __args)
    {
        if (__instance is not IModifyHpLostAfterOstyLateCompat compat) return;

        int i = 0;
        var target = (Creature)__args[i++];
        i++;
        var props = (ValueProp)__args[i++];
        var dealer = __args[i++] as Creature;
        var cardSource = __args[i++] as CardModel;

        var isPreview = __args.Length > i && Convert.ToInt32(__args[i]) != 0;

        __result = compat.ModifyHpLostAfterOstyLateCompat(target, __result, props, dealer, cardSource, isPreview);
    }
}

public interface IModifyHpLostAfterOstyLateCompat
{
    decimal ModifyHpLostAfterOstyLateCompat(Creature target, decimal amount, ValueProp props,
        Creature? dealer, CardModel? cardSource, bool isPreview);
}
