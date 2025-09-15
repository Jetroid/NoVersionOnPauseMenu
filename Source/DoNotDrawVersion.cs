using System;
using HarmonyLib;
using Verse;
using RimWorld;
using System.Reflection;

namespace Jetroid.DoNotDrawVersion
{
    [StaticConstructorOnStartup]
    public static class DoNotDrawVersionMod
    {
        static DoNotDrawVersionMod()
        {
            var harmony = new Harmony("Jetroid.DoNotDrawVersion");

            // Harmony (and potentially other mods) adds a postfix to show it's own version, we don't want to display that either.
            MethodInfo targetMethod = typeof(VersionControl).GetMethod(nameof(VersionControl.DrawInfoInCorner),
                BindingFlags.Public | BindingFlags.Static);

            if (targetMethod != null)
            {
                harmony.Unpatch(targetMethod, HarmonyPatchType.Postfix);
            }

            harmony.PatchAll();
        }
    }

    // This patch intercepts VersionControl.DrawInfoInCorner and prevents it from running.
    // VersionControl.DrawInfoInCorner also has your steam name, which is why you may want to prevent that.
    [HarmonyPatch(typeof(VersionControl), nameof(VersionControl.DrawInfoInCorner))]
    public static class Patch_VersionControl_DrawInfoInCorner
    {
        public static bool Prefix()
        {
            return false; // Skip original method
        }
    }
}