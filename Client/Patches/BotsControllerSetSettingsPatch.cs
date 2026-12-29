using Comfort.Common;
using EFT;
using SPTushonka.Reflection.Patching;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace DansDevTools.Patches
{
    internal class BotsControllerSetSettingsPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            MethodInfo? targetMethod = typeof(BotsController).GetMethod(nameof(BotsController.SetSettings), BindingFlags.Public | BindingFlags.Instance);
            if (targetMethod == null)
            {
                throw new MissingMethodException("Cannot find target method");
            }

            return targetMethod;
        }

        [PatchPostfix]
        protected static void PatchPostfix()
        {
            Singleton<GameWorld>.Instance.gameObject.GetOrAddComponent<Components.CheatsComponent>();
        }
    }
}
