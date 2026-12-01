using System.Globalization;
using UnityEngine;

namespace CMDS.provided;

public sealed class Stamina : Command
{
    public override string Name => "stamina";
    public override string Usage => "/stamina [amount]";

    public override void Execute(string[] args)
    {
        PlayerController controller = PlayerController.instance;
        float amount = args.Length > 0 && float.TryParse(args[0], NumberStyles.Float, CultureInfo.InvariantCulture, out float a) ? a : controller.EnergyStart;

        controller.EnergyCurrent = Mathf.Clamp(controller.EnergyCurrent + amount, 0f, controller.EnergyStart);
    }
}