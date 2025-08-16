using HarmonyLib;
using RimWorld;
using System.Collections.Generic;
using Verse;
using Verse.AI;

namespace FedMe
{
    [StaticConstructorOnStartup]
    public static class Bootstrap
    {
        static Bootstrap()
        {
            Log.Message("Hello, feed me!");
            new Harmony("xeronax.feedme").PatchAll();
            Log.Message("Patched");
        }
    }

    [HarmonyPatch(typeof(JobDriver_FoodFeedPatient), "MakeNewToils")]
    public static class Patch_FeedPatient_MakeNewToils
    {
        public static IEnumerable<Toil> Postfix(IEnumerable<Toil> __result, JobDriver_FoodFeedPatient __instance)
        {
            foreach (var t in __result) yield return t;

            var finisher = ToilMaker.MakeToil("FeedPatient_RelationBump");
            finisher.initAction = () =>
            {
                var feeder = __instance.pawn;
                var targetPawn = __instance.job?.targetB.Thing as Pawn;
                if (feeder == null || targetPawn == null) return;
                if (!targetPawn.RaceProps?.Humanlike ?? true) return;

                var fedMe = DefDatabase<ThoughtDef>.GetNamedSilentFail("XER_FedMe");

                targetPawn.needs?.mood?.thoughts?.memories?.TryGainMemory(fedMe, feeder);
            };
            finisher.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return finisher;
        }
    }
}
