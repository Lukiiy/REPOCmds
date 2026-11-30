using System.Linq;
using System.Text.RegularExpressions;
using Photon.Pun;
using UnityEngine;

namespace CMDS.provided;

public sealed class Summon : Command // TODO
{
    public override string Name => "summon";
    public override string Usage => "/summon <enemy> [count]";

    public override void Execute(string[] args)
    {
        if (args.Length < 1) throw CommandException.Usage(this);

        int count = 1;
        if (args.Length > 1 && int.TryParse(args[^1], out int n))
        {
            count = Mathf.Clamp(n, 1, 10);
            args = args[..^1];
        }

        string query = string.Join(' ', args).ToLower();
        EnemyDirector director = EnemyDirector.instance;
        var enemies = director.enemiesDifficulty1.Concat(director.enemiesDifficulty2).Concat(director.enemiesDifficulty3).Where(e => e);

        EnemySetup setup = enemies.FirstOrDefault(e => Clean(e) == query) ?? enemies.FirstOrDefault(e => Clean(e).StartsWith(query)) ?? throw new CommandException(this, $"Enemy {query} not found.");
        Vector3 pos = SemiFunc.LevelPointsGetClosestToLocalPlayer().transform.position;

        for (int i = 0; i < count; i++)
        {
            foreach (PrefabRef pr in setup.spawnObjects)
            {
                GameObject obj = GameManager.instance.gameMode == 0 ? Object.Instantiate(pr.Prefab, pos, Quaternion.identity) : PhotonNetwork.InstantiateRoomObject(pr.ResourcePath, pos, Quaternion.identity, 0);
                EnemyParent parent = obj.GetComponent<EnemyParent>();
                if (!parent) continue;

                parent.SetupDone = true;
                obj.GetComponentInChildren<Enemy>()?.EnemyTeleported(pos);
                parent.firstSpawnPointUsed = true;
            }
        }
    }

    private static string Clean(EnemySetup e) => Regex.Replace(e.name, "^Enemy (- )?", "").ToLower();
}
