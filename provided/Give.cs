using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Photon.Pun;
using UnityEngine;

namespace CMDS.provided;

public sealed class Give : Command
{
    public override string Name => "give";
    public override string Usage => "/give <player> <item>";

    public override void Execute(string[] args)
    {
        if (args.Length < 2) throw CommandException.Usage(this);

        PlayerAvatar avatar = Utils.Find(this, args[0]) ?? throw CommandException.PlayerNotFound(this, args[0]);
        string query = string.Join(' ', args[1..]).ToLower();
        IEnumerable<Item> items = StatsManager.instance.itemDictionary.Values.Where(i => i);
        Item item = items.FirstOrDefault(i => Clean(i) == query) ?? items.FirstOrDefault(i => Clean(i).StartsWith(query)) ?? throw new CommandException(this, $"Item {query} not found.");
        Vector3 pos = avatar.transform.position + Vector3.up;

        if (GameManager.instance.gameMode == 0) Object.Instantiate(item.prefab.Prefab, pos, avatar.transform.rotation); else PhotonNetwork.InstantiateRoomObject(item.prefab.ResourcePath, pos, avatar.transform.rotation, 0);
    }

    private static string Clean(Item i) => Regex.Replace(i.name, "^Item ", "").ToLower();
}