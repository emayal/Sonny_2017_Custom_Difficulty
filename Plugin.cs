/*
2026-11-28 emayal
*/

using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using UnityEngine;

namespace Sonny_2017_Custom_Difficulty;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
  internal static new ManualLogSource Logger;

  public static ConfigEntry<float> config_party;
  public static ConfigEntry<float> config_item;
  public static ConfigEntry<float> config_enemy; 
  private void Awake()
  {
    config_party = Config.Bind("General",
                               "Party_Stat_Multiplier",
                               0.5f,
                               "Stat multiplier for a party member's Power, Defense, Speed and Vitality");
    
    config_item = Config.Bind("General",
                              "Item_Stat_Multiplier",
                              0.5f,
                              "Stat multiplier for an item's Power, Defense, Speed and Vitality");

    config_enemy = Config.Bind("General",
                               "Enemy_Stat_Multiplier",
                               1.25f,
                               "Stat multiplier for an enemy's Power, Defense, Speed and Vitality");

    Harmony.CreateAndPatchAll(typeof(Global_Stat_Multiplier));
    Logger = base.Logger;
    Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
  }
}

class Global_Stat_Multiplier
{   
  /*
  Modifies Party stat multiplier

  Profile.UnitDataFor Postfix
  Parameters:
    UnitProfile unitProfile, bool applyCharacterFactor = true
  Return:
    float
  */
  [HarmonyPatch(typeof(Profile), "UnitDataFor")]
  [HarmonyPostfix]
  static void Modify_Party(bool applyCharacterFactor, UnitData __result)
  {
    if (applyCharacterFactor)
    {
      __result.globalStatFactor = Plugin.config_party.Value;
    }
    __result.CalibrateStats();
  }

  /*
  Modifies Item stat multiplier

  Item.StatValueForFactor Prefix
  Parameters:
    float factor
  Return:
    float
  */
  [HarmonyPatch(typeof(Item), "StatValueForFactor")]
  [HarmonyPrefix] // This patch must be prefix because the Item stat multiplier is hardcoded
  static bool Modify_Item(float factor, Item __instance, ref float __result)
  {
    __result = Mathf.Ceil(Formula.StatValue(__instance.level) * factor * Plugin.config_item.Value * Item.RarityFactor(__instance.rarity) * __instance.GetWeightFactorForItemSlot());
    return false;
  }

  /*
  Modifies Enemy stat multiplier

  Team.CreateUnit Postfix
  Parameters:
    UnitData unitData, int level = -1
  Return:
    Unit
  */
  [HarmonyPatch(typeof(Team), "CreateUnit")]
  [HarmonyPostfix]
  static void Modify_Enemy(Team __instance, Unit __result)
  {
    if (__instance == CombatController.Singleton.enemyTeam)
    {
      __result.globalStatFactor = Plugin.config_enemy.Value;
      __result.Initialize(false);
    }
  }
}
