using System;
using System.Text;
using ComputerInterface.Enumerations;
using ComputerInterface.Interfaces;
using ComputerInterface.Models;
using UnityEngine;

namespace BetterTurning;

public class Turn_view : ComputerView
{
    protected override string GetViewText()
    {
        StringBuilder stringBuilder = new StringBuilder();
        stringBuilder.AppendLine("<align=\"center\">Better Turning</align>");
        stringBuilder.AppendLine();
        
        if (Turn_patch.mode == 0) stringBuilder.AppendLine("<color=#ed6540>></color> " + "RIGHT STICK");
        else stringBuilder.AppendLine("  RIGHT STICK");

        if (Turn_patch.mode == 1) stringBuilder.AppendLine("<color=#ed6540>></color> " + "TRIGGERS");
        else stringBuilder.AppendLine("  TRIGGERS");

        if (Turn_patch.mode == 2) stringBuilder.AppendLine("<color=#ed6540>></color> " + "PRI BUTTONS");
        else stringBuilder.AppendLine("  PRI BUTTONS");

        if (Turn_patch.mode == 3) stringBuilder.AppendLine("<color=#ed6540>></color> " + "SEC BUTTONS");
        else stringBuilder.AppendLine("  SEC BUTTONS");
        
        if (Turn_patch.mode == 4) stringBuilder.AppendLine("<color=#ed6540>></color> " + "LEFT STICK");
        else stringBuilder.AppendLine("  LEFT STICK");

        stringBuilder.AppendLine();
        stringBuilder.AppendLine("Change turn mode in settings");

        return stringBuilder.ToString();
    }

    public override void OnButtonPressed(EKeyboardButton button)
    {
        if (button == EKeyboardButton.Back)
        {
            ReturnToMainMenu();
            return;
        }

        if (button == EKeyboardButton.Up && Turn_patch.mode > 0) Turn_patch.mode--;
        if (button == EKeyboardButton.Down && Turn_patch.mode < 4) Turn_patch.mode++;

        Turn_patch.mode = Turn_patch.mode;
        PlayerPrefs.SetInt("extraTurnMode", Turn_patch.mode);
        PlayerPrefs.Save();

        UpdateViewScreen();
    }
}

public class ExampleViewEntry : IComputerViewEntry
{
    public string EntryName => "Better Turning";
    public Type EntryComputerView => typeof(Turn_view);
}