using UnityEngine;

namespace CMDS.provided;

public sealed class Money : Command
{
    public override string Name => "money";
    public override string Usage => "/money <=|+|-> <amount>";

    public override void Execute(string[] args)
    {
        if (args.Length != 2 || !int.TryParse(args[1], out int amount)) throw CommandException.Usage(this);

        int current = SemiFunc.StatGetRunCurrency();

        int result = args[0].ToLower() switch
        {
            "=" => amount,
            "+" => current + amount,
            "-" => current - amount,
            _ => throw CommandException.Usage(this)
        };

        SemiFunc.StatSetRunCurrency(Mathf.Max(0, result));
    }
}