using CommonAssets.Scripts.Game;
using DansDevTools.Utils;
using SPTushonka.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using UnityEngine;

namespace DansDevTools.Patches
{
    internal class LabyrinthScavExfilPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            MethodInfo? targetMethod = typeof(ExfiltrationController).GetMethod
            (
                nameof(ExfiltrationController.ScavExfiltrationClaim),
                BindingFlags.Public | BindingFlags.Instance,
                null,
                [typeof(Vector3), typeof(string), typeof(int)],
                null
            );
            if (targetMethod == null)
            {
                throw new MissingMethodException("Cannot find target method");
            }

            return targetMethod;
        }

        [PatchPrefix]
        protected static bool PatchPrefix(ExfiltrationController __instance)
        {
            if (__instance.ScavExfiltrationPoints.Length == 0)
            {
                Comfort.Common.Singleton<LoggingUtil>.Instance.LogInfo("No Scav exfil points found; skipping " + nameof(ExfiltrationController.ScavExfiltrationClaim));
                return false;
            }

            return true;
        }
    }
}
