using System.Collections;
using System.Linq;
using System.Text.RegularExpressions;
using Photon.Pun;
using UnityEngine;

namespace CMDS.provided;

public sealed class Valuable : Command
{
    public override string Name => "valuable";
    public override string Usage => "/valuable <name>";

    public static PrefabRef[] All() => RunManager.instance.levels.SelectMany(l => l.ValuablePresets).SelectMany(p => p.tiny.Concat(p.small).Concat(p.medium).Concat(p.big).Concat(p.wide).Concat(p.tall).Concat(p.veryTall)).Where(x => x.IsValid()).ToArray();

    public static string Clean(PrefabRef p) => Regex.Replace(p.PrefabName, "^Valuable ", "");

    public override void Execute(string[] args)
    {
        if (args.Length < 1) throw CommandException.Usage(this);

        string query = string.Join(' ', args).ToLower();
        PrefabRef prefab = All().FirstOrDefault(p => Clean(p).ToLower() == query) ?? All().FirstOrDefault(p => Clean(p).ToLower().StartsWith(query)) ?? throw new CommandException(this, $"Valuable {query} not found.");

        Transform me = PlayerAvatar.instance.transform;
        Vector3 pos = me.position + me.forward + Vector3.up;
        GameObject obj = GameManager.instance.gameMode == 0 ? UnityEngine.Object.Instantiate(prefab.Prefab, pos, me.rotation) : PhotonNetwork.InstantiateRoomObject(prefab.ResourcePath, pos, me.rotation, 0);

        obj.GetComponent<ValuableObject>().DollarValueSetLogic();
    }
}