using UnityEngine;

namespace CMDS.provided;

public sealed class Damage : Command
{
    public override string Name => "damage";
    public override string Usage => "/damage <player> <amount>";

    public override void Execute(string[] args)
    {
        if (args.Length < 2) throw CommandException.Usage(this);

        PlayerAvatar avatar = Utils.Find(this, args[0]) ?? throw CommandException.PlayerNotFound(this, args[0]);
        if (!int.TryParse(args[1], out int amount) || amount <= 0) throw new CommandException(this, "Damage amount must be higher than 0");

        avatar.playerHealth.HurtOther(amount, Vector3.zero, false);
        CMDS.Log.LogInfo($"Damaged {avatar.playerName} by {amount}");
    }
}
