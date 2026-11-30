namespace CMDS.provided;

public sealed class Say : Command
{
    public override string Name => "say";
    public override string Usage => "/say <player> <message>";

    public override void Execute(string[] args)
    {
        if (args.Length < 2) throw CommandException.Usage(this);

        PlayerAvatar avatar = Utils.Find(this, args[0]) ?? throw CommandException.PlayerNotFound(this, args[0]);
        string text = string.Join(' ', args[1..]);

        if (text.StartsWith('/')) throw new CommandException(this, "Message can't start with /");
        avatar.ChatMessageSend(text);
    }
}