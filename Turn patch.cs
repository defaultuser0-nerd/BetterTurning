using GorillaLocomotion;
using GorillaNetworking;
using HarmonyLib;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace BetterTurning;

[HarmonyPatch(typeof(GorillaComputer), "ProcessTurnState")]
    public class Turn_patch
    {
        public static int mode = PlayerPrefs.GetInt("extraTurnMode", 0);

        static void Prefix(GorillaKeyboardBindings __0)
        {
            if (__0 == GorillaKeyboardBindings.R) mode = 0;
            if (__0 == GorillaKeyboardBindings.T) mode = 1;
            if (__0 == GorillaKeyboardBindings.P) mode = 2;
            if (__0 == GorillaKeyboardBindings.S) mode = 3;
            if (__0 == GorillaKeyboardBindings.L) mode = 4;

            PlayerPrefs.SetInt("extraTurnMode", mode);
        }
    }

    [HarmonyPatch(typeof(GorillaComputer), "TurnScreen")]
    public class Turn_patcha
    {
        static void Postfix(GorillaComputer __instance)
        {
            var joystick = "RIGHT STICK";
            if (Turn_patch.mode == 1) joystick = "TRIGGERS";
            if (Turn_patch.mode == 2) joystick = "PRI BUTTONS";
            if (Turn_patch.mode == 3) joystick = "SEC BUTTONS";
            if (Turn_patch.mode == 4) joystick = "LEFT STICK";

            __instance.screenText.Append("\nCURRENT JOYSTICK: " + joystick);
            __instance.screenText.Append("\n\nR = RSTICK  L = LSTICK  T = TRIGGERS\nP = PRI BUTTONS  S = SEC BUTTONS");
        }
    }

    [HarmonyPatch(typeof(GorillaSnapTurn), "Tick")]
    public class Turn_patchaa
    {
        static float ns;

        static bool Prefix(GorillaSnapTurn __instance)
        {
            if (Turn_patch.mode == 0) return true;

            var left = false;
            var right = false;

            if (Turn_patch.mode == 1)
            {
                left = ControllerInputPoller.instance.leftControllerIndexFloat > 0.7f;
                right = ControllerInputPoller.instance.rightControllerIndexFloat > 0.7f;
            }
            if (Turn_patch.mode == 2)
            {
                left = ControllerInputPoller.instance.leftControllerPrimaryButton;
                right = ControllerInputPoller.instance.rightControllerPrimaryButton;
            }
            if (Turn_patch.mode == 3)
            {
                left = ControllerInputPoller.instance.leftControllerSecondaryButton;
                right = ControllerInputPoller.instance.rightControllerSecondaryButton;
            }
            if (Turn_patch.mode == 4)
            {
                left = ControllerInputPoller.instance.leftControllerPrimary2DAxis.x < -0.75f;
                right = ControllerInputPoller.instance.leftControllerPrimary2DAxis.x > 0.75f;
            }

            if (!left && !right)
            {
                ns = 0f;
                return false;
            }

            var amount = left ? -__instance.turnAmount : __instance.turnAmount;

            if (__instance.turnType == "SMOOTH")
            {
                GTPlayer.Instance.Turn(amount);
            }

            if (__instance.turnType == "SNAP" && Time.time > ns)
            {
                GTPlayer.Instance.Turn(amount);
                ns = Time.time + 0.5f;
            }

            return false;
        }
    }