using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;

namespace Rebalance_by_sts1_revival.Rebalance_by_sts1_revivalCode;

[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node
{
    public const string ModId = "Rebalance_by_sts1_revival"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } = new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize()
    {
        //If you want to use scripts defined in your mod for Godot scenes, uncomment the following line.
        //Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(Assembly.GetExecutingAssembly());
        
        Harmony harmony = new(ModId);

        PatchEachClass(harmony);

        // 羽化：把基础游戏的事件卡提升为无色稀有卡（稀有度由 MetamorphosisPatch 改）。
        // [Pool] 特性只能标在自己的卡类上，基础卡入池必须走这个 API，
        // 且必须在游戏初始化完成前调用，否则 ModHelper 会抛「太晚了」。
        ModHelper.AddModelToPool(typeof(ColorlessCardPool), typeof(Metamorphosis));

        // 强撑：机器人罕见 → 战士罕见。机器人侧的移除在 CardPoolPatches.Defect。
        ModHelper.AddModelToPool(typeof(IroncladCardPool), typeof(FightThrough));

        // A patch class naming a member its type doesn't *declare* throws "Undefined target method".
        // PatchEachClass logs and skips it; listing what actually bound shows the rest made it.
        foreach (var m in harmony.GetPatchedMethods())
            Logger.Info($"patched: {m.DeclaringType?.Name}.{m.Name}");
    }

    /// <summary>
    /// 等价于 harmony.PatchAll()，但逐个补丁类挂载：PatchAll 遇到第一个失败就整体中止，
    /// 后面所有补丁连同 Initialize 的剩余部分都不会执行。主分支和 public-beta 共用同一份 DLL，
    /// 某个目标在一边不存在时，只应丢掉那一个补丁。
    /// </summary>
    private static void PatchEachClass(Harmony harmony)
    {
        int failed = 0;
        foreach (var type in AccessTools.GetTypesFromAssembly(typeof(MainFile).Assembly))
        {
            try
            {
                harmony.CreateClassProcessor(type).Patch();
            }
            catch (Exception e)
            {
                failed++;
                Logger.Error($"patch class {type.FullName} failed, skipped: {e.GetBaseException().Message}");
            }
        }
        if (failed > 0) Logger.Error($"{failed} patch class(es) failed on this game version — the affected cards keep base-game behavior.");
    }
}
