using BepInEx;
using BepInEx.Unity.IL2CPP;
using FungleAPI;
using FungleAPI.Api;
using FungleAPI.PluginLoading;
using FungleAPI.Ship;
using FungleAPI.Utilities;
using HarmonyLib;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace Rivals
{
    [BepInProcess("Among Us.exe")]
    [BepInPlugin("obit.rivals", "Rivals", "0.0.1")]
    [BepInDependency(FungleApiPlugin.ModId)]
    public class RivalesPlugin : BasePlugin, IFungleBasePlugin
    {
        public override void Load()
        {
        }
    }
}
