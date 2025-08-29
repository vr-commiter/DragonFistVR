using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.Mono;
using HarmonyLib;
using MyTrueGear;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection.Emit;
using UnityEngine;
using UnityEngine.TextCore;
using static SpecialMoveData;
using static UnityEngine.ParticleSystem.PlaybackState;

namespace DragonFistVR_TrueGear;

[BepInPlugin(MyPluginInfo.PLUGIN_GUID, MyPluginInfo.PLUGIN_NAME, MyPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static new ManualLogSource Logger;
    private static TrueGearMod _TrueGear = null;

    private static float playerHealth = 0;
    private static float lowDamageTime = 0;

    private void Awake()
    {
        // Plugin startup logic
        Logger = base.Logger;

        Harmony.CreateAndPatchAll(typeof(Plugin));
        _TrueGear = new TrueGearMod();

        Logger.LogInfo($"Plugin {MyPluginInfo.PLUGIN_GUID} is loaded!");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(VRCharacterController), "jump")]
    private static void VRCharacterController_jump_Prefix(VRCharacterController __instance)
    {
        if (!__instance.gameCharacter.isMainPlayer())
        {
            return;
        }
        if (!__instance.canJump())
        {
            return;
        }
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("Jump");
        _TrueGear.Play("Jump");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(RigidBodies), "buzz")]
    private static void RigidBodies_buzz_Prefix(RigidBodies __instance, float perc, BodyPartData.Source source, Hittable.HandHitType handHit)
    {
        if (GameData.isNonVR())
        {
            return;
        }
        if (__instance.character == null)
        {
            return;
        }
        if (!__instance.character.isMainPlayer())
        {
            return;
        }
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo(__instance.name);
        if (perc < 0.1f)
        {
            if (source == BodyPartData.Source.LeftHand)
            {
                Logger.LogInfo("LeftHandShortHit");
                _TrueGear.Play("LeftHandShortHit");
            }
            else if (source == BodyPartData.Source.RightHand)
            {
                Logger.LogInfo("RightHandShortHit");
                _TrueGear.Play("RightHandShortHit");
            }
        }
        else
        {
            if (source == BodyPartData.Source.LeftHand)
            {
                switch (handHit)
                {
                    case Hittable.HandHitType.Punch:
                    case Hittable.HandHitType.Elbow:
                        Logger.LogInfo("LeftHandPunchHit");
                        _TrueGear.Play("LeftHandPunchHit");
                        return;
                    case Hittable.HandHitType.FingerJab:
                    case Hittable.HandHitType.Finger:
                        Logger.LogInfo("LeftHandFingerHit");
                        _TrueGear.Play("LeftHandFingerHit");
                        return;
                    case Hittable.HandHitType.Palm:
                    case Hittable.HandHitType.Slap:
                        Logger.LogInfo("LeftHandPalmHit");
                        _TrueGear.Play("LeftHandPalmHit");
                        break;
                    case Hittable.HandHitType.Blade:
                        Logger.LogInfo("LeftHandBladeHit");
                        _TrueGear.Play("LeftHandBladeHit");
                        break;
                    case Hittable.HandHitType.Foot:
                    case Hittable.HandHitType.Shin:
                    case Hittable.HandHitType.Knee:
                        Logger.LogInfo("LeftFootHit");
                        _TrueGear.Play("LeftFootHit");
                        break;
                    case Hittable.HandHitType.General:
                    default:
                        Logger.LogInfo("LeftHandHit");
                        _TrueGear.Play("LeftHandHit");
                        break;
                }
            }
            else if (source == BodyPartData.Source.RightHand)
            {
                switch (handHit)
                {
                    case Hittable.HandHitType.Punch:
                    case Hittable.HandHitType.Elbow:
                        Logger.LogInfo("RightHandPunchHit");
                        _TrueGear.Play("RightHandPunchHit");
                        return;
                    case Hittable.HandHitType.FingerJab:
                    case Hittable.HandHitType.Finger:
                        Logger.LogInfo("RightHandFingerHit");
                        _TrueGear.Play("RightHandFingerHit");
                        return;
                    case Hittable.HandHitType.Palm:
                    case Hittable.HandHitType.Slap:
                        Logger.LogInfo("RightHandPalmHit");
                        _TrueGear.Play("RightHandPalmHit");
                        break;
                    case Hittable.HandHitType.Blade:
                        Logger.LogInfo("RightHandBladeHit");
                        _TrueGear.Play("RightHandBladeHit");
                        break;
                    case Hittable.HandHitType.Foot:
                    case Hittable.HandHitType.Shin:
                    case Hittable.HandHitType.Knee:
                        Logger.LogInfo("RightFootHit");
                        _TrueGear.Play("RightFootHit");
                        break;
                    case Hittable.HandHitType.General:
                    default:
                        Logger.LogInfo("RightHandHit");
                        _TrueGear.Play("RightHandHit");
                        break;
                }
            }
        }
        Logger.LogInfo(source);
        Logger.LogInfo(handHit);
        Logger.LogInfo(perc);
    }


    [HarmonyPrefix, HarmonyPatch(typeof(RigidBodies), "Update")]
    private static void RigidBodies_Update_Prefix(RigidBodies __instance)
    {
        try
        {
            if (__instance.character.isMainPlayer())
            {
                if (playerHealth > __instance.standUpPerc)
                {
                    Logger.LogInfo("---------------------------------------------");
                    float damage = playerHealth - __instance.standUpPerc;
                    if (damage <= 0.01f)
                    {
                        if (Time.time - lowDamageTime > 0.1f)
                        {
                            lowDamageTime = Time.time;
                            Logger.LogInfo("LowDamage");
                            _TrueGear.Play("LowDamage");
                        }
                    }
                    else if (damage > 0.01f && damage < 0.15f)
                    {
                        Logger.LogInfo("MidDamage");
                        _TrueGear.Play("MidDamage");
                    }
                    else
                    {
                        Logger.LogInfo("HighDamage");
                        _TrueGear.Play("HighDamage");
                    }
                    Logger.LogInfo(damage);
                }
                playerHealth = __instance.standUpPerc;
            }
        }
        catch { }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(FallAndGetUp), "Fall")]
    private static void FallAndGetUp_Fall_Prefix(FallAndGetUp __instance)
    {
        if (!__instance.character.isMainPlayer())
        {
            return;
        }
        if (__instance.falling)
        {
            return;
        }
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("Knockdown");
        _TrueGear.Play("Knockdown");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(FallAndGetUp), "GetUp")]
    private static void FallAndGetUp_GetUp_Prefix(FallAndGetUp __instance)
    {
        if (!__instance.character.isMainPlayer())
        {
            return;
        }
        if (!__instance.falling)
        {
            return;
        }
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("GetUp");
        _TrueGear.Play("GetUp");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(GameCharacter), "doSpecial", new System.Type[] { typeof(string), typeof(bool) })]
    private static void GameCharacter_doSpecial_Prefix(GameCharacter __instance)
    {
        if (Time.time < __instance.blockSpecialTime)
        {
            return;
        }
        if (__instance.doingSpecial > 0f)
        {
            return;
        }
        if (!__instance.isMainPlayer())
        {
            return;
        }
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("UseSkill");
        Logger.LogInfo(__instance.name);
        _TrueGear.Play("UseSkill");
    }

    private static bool isLeftFoot = false;
    [HarmonyPostfix, HarmonyPatch(typeof(KickController), "doKick")]
    private static void KickController_doKick_Postfix(KickController __instance, int legID)
    {
        if (!__instance.gameCharacter.isMainPlayer())
        {
            return;
        }
        if (legID == 0)
        {
            isLeftFoot = true;
        }
        else
        {
            isLeftFoot = false;
        }
    }

    [HarmonyPrefix, HarmonyPatch(typeof(RigidBodies), "Hit",new System.Type[] { typeof(bool) , typeof(Vector3) , typeof(Hittable) , typeof(GameCharacter) , typeof(float) , typeof(float) , typeof(Vector3) , typeof(Hittable.HandHitType) , typeof(bool) , typeof(string) })]
    private static void RigidBodies_Hit_Prefix(RigidBodies __instance, bool send, Hittable beingHit, GameCharacter hittingCharacter, Hittable.HandHitType handHit)
    {
        if (send && beingHit.bodyPart.knockDownPerc > 0f && PhotonGameManager.isMultiplayer() && PhotonGameManager.instance.settings.newHits && hittingCharacter != null && !__instance.isDown(true))
        {
            if (!hittingCharacter.isControlling())
            {
                return;
            }
        }
        else if (PhotonGameManager.isMultiplayer() && !send && __instance.character.isControlling() && hittingCharacter.isControlling())
        {
            return;
        }
        if (!hittingCharacter.isMainPlayer())
        {
            return;
        }
        if (handHit == Hittable.HandHitType.Foot || handHit == Hittable.HandHitType.Shin || handHit == Hittable.HandHitType.Knee)
        {
            Logger.LogInfo("---------------------------------------------");
            if (isLeftFoot)
            {
                Logger.LogInfo("LeftFootHit");
                _TrueGear.Play("LeftFootHit");
            }
            else
            {
                Logger.LogInfo("RightFootHit");
                _TrueGear.Play("RightFootHit");
            }
        }
    }

    private static float throwTime = 0;

    [HarmonyPostfix, HarmonyPatch(typeof(GuillotineController), "flyingMovement")]
    private static void GuillotineController_flyingMovement_Postfix(GuillotineController __instance)
    {
        if (!__instance.firer.isMainPlayer())
        {
            return;
        }
        if (Time.time - throwTime < 0.5f)
        {
            return;
        }
        throwTime = Time.time;
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("ThrowGuillotine");
        Logger.LogInfo("ThrowItem");
        _TrueGear.Play("ThrowItem");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(GuillotineController), "OnHit")]
    private static void GuillotineController_OnHit_Postfix(GuillotineController __instance)
    {
        if (!__instance.firer.isMainPlayer())
        {
            return;
        }
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("GuillotineOnHit");
        Logger.LogInfo("GuillotineHit");
        _TrueGear.Play("GuillotineHit");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(OrbitalSphereController), "flyingMovement")]
    private static void OrbitalSphereController_flyingMovement_Postfix(OrbitalSphereController __instance)
    {
        if (!__instance.firer.isMainPlayer())
        {
            return;
        }
        if (Time.time - throwTime < 0.5f)
        {
            return;
        }
        throwTime = Time.time;
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("ThrowOrbitalSphere");
        Logger.LogInfo("ThrowItem");
        _TrueGear.Play("ThrowItem");
    }

    [HarmonyPostfix, HarmonyPatch(typeof(ProjectileController), "flyingMovement")]
    private static void ProjectileController_flyingMovement_Postfix(ProjectileController __instance)
    {
        if (!__instance.firer.isMainPlayer())
        {
            return;
        }
        if (Time.time - throwTime < 0.5f)
        {
            return;
        }
        throwTime = Time.time;
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("ThrowProjectile");
        Logger.LogInfo("ThrowItem");
        _TrueGear.Play("ThrowItem");
    }

    [HarmonyPrefix, HarmonyPatch(typeof(SpecialMoveController), "activateMove")]
    private static void SpecialMoveController_activateMove_Prefix(SpecialMoveController __instance)
    {
        if (__instance.activateOnce && __instance.activated != 0f)
        {
            return;
        }
        if (__instance.activated > Time.time)
        {
            return;
        }
        if (!__instance.character.isMainPlayer())
        {
            return;
        }
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("activateMove");
        string characterName = __instance.character.name.ToLower();
        if (characterName.Contains("onochi takahashi") || characterName.Contains("ichika takahashi") || characterName.Contains("chingamy yip"))
        {
            Logger.LogInfo("Dash");
            _TrueGear.Play("Dash");
        }
        else if (characterName.Contains("moon") || characterName.Contains("shiroi hokori") || characterName.Contains("ho hwa"))
        {
            Logger.LogInfo("ShockWave");
            _TrueGear.Play("ShockWave");
        }
        Logger.LogInfo(__instance.character.name.ToLower());
    }



    [HarmonyPrefix, HarmonyPatch(typeof(TigerClawController), "OnCollisionEnter")]
    private static bool TigerClawController_OnCollisionEnter_Prefix(TigerClawController __instance, UnityEngine.Collision collision)
    {
        if (__instance.rb == null)
        {
            return false;
        }
        if (__instance.rb.velocity.magnitude < 2f)
        {
            return false;
        }
        Hittable component = collision.collider.GetComponent<Hittable>();
        if (component == null)
        {
            __instance.audioSource.PlayOneShot(__instance.hitOtherSound);
            return false;
        }
        if (!__instance.timeCheck(1, component))
        {
            return false;
        }
        if (component.bodyPart == null)
        {
            __instance.audioSource.PlayOneShot(__instance.hitOtherSound);
            return false;
        }
        if (component.bodyPart.knockDownPerc < 0.8f)
        {
            if (Time.time < __instance.allowHitNonDamage)
            {
                return false;
            }
            __instance.allowHitNonDamage = Time.time + 1f;
        }
        if (!component.rb.character.isHostileWith(__instance.rigidBodies.character))
        {
            return false;
        }
        float num = Mathf.Clamp01(__instance.rb.velocity.magnitude / 10f) * component.bodyPart.knockDownPerc;
        if (__instance.hitPersonEffect != null)
        {
            UnityEngine.Object.Instantiate<GameObject>(__instance.hitPersonEffect, collision.contacts[0].point, Quaternion.LookRotation(collision.contacts[0].normal), null);
        }
        component.rb.Hit(true, __instance.rb.velocity, component, __instance.rigidBodies.character, num * 0.25f, num * 0.5f, collision.contacts[0].point, Hittable.HandHitType.General, true, "Tiger Claw");
        component.rb.setLastHit(RigidBodies.LastHit.SpecialMove, collision.contacts[0].point, __instance.rigidBodies.character);
        if (CharacterHaptics.allowHaptics(component.rb.character))
        {
            float x;
            float y;
            CharacterHaptics.hitAngle(out x, out y, component.rb.generalHitPoint, collision.contacts[0].point);
            CharacterHaptics.Play(component.rb.character, CharacterHaptics.instance.punched_key, 1f, 1f, x, y);
        }
        component.rb.character.ProjectileHitVoice();
        __instance.audioSource.PlayOneShot(__instance.hitSound);
        if (component.rb.character.isMainPlayer())
        {
            if (__instance.transform.parent.name.Contains(".L"))
            {
                Logger.LogInfo("---------------------------------------------");
                Logger.LogInfo("LeftHandClawHit");
                _TrueGear.Play("LeftHandClawHit");
            }
            else if (__instance.transform.parent.name.Contains(".R"))
            {
                Logger.LogInfo("---------------------------------------------");
                Logger.LogInfo("RightHandClawHit");
                _TrueGear.Play("RightHandClawHit");
            }
        }
        return false;
    }

    [HarmonyPrefix, HarmonyPatch(typeof(GameCharacter), "addEffect",new System.Type[] { typeof(Vector3), typeof(CharacterEffect.Effect), typeof(float), typeof(bool), typeof(bool), typeof(HandPosition.Position), typeof(HandPosition.Position), typeof(bool)})]
    private static void GameCharacter_addEffect_Prefix(GameCharacter __instance, CharacterEffect.Effect effect)
    {
        if (!__instance.isMainPlayer())
        {
            return;
        }
        Logger.LogInfo("---------------------------------------------");
        Logger.LogInfo("addEffect");
        if (effect == CharacterEffect.Effect.Drunk)
        {
            Logger.LogInfo("Drunk");
            _TrueGear.Play("Drunk");
        }
        Logger.LogInfo(effect);
    }

}
