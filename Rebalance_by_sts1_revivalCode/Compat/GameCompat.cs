using System.Reflection;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Rebalance_by_sts1_revival.Rebalance_by_sts1_revivalCode.Compat;

/// <summary>
/// 主分支与 public-beta 签名不同的游戏 API，统一从这里调用。
///
/// 工坊只有一份 DLL，两个分支都会下载它。直接调用会把**编译时那一版**的签名写死进 IL，
/// 另一版上运行就是 MissingMethodException。这里按名字 + 参数在运行时找当前版本实际存在的重载。
///
/// 新增调用前先跑 dev/CompatCheck 对两版 sts2.dll 各查一遍；查出不一致的就加到这里。
/// </summary>
internal static class GameCompat
{
    // 主分支：FromCard(CardModel)；0.113+：FromCard(CardModel, CardPlay?)
    private static readonly MethodInfo FromCardMethod =
        AccessTools.DeclaredMethod(typeof(AttackCommand), "FromCard", [typeof(CardModel), typeof(CardPlay)])
        ?? AccessTools.DeclaredMethod(typeof(AttackCommand), "FromCard", [typeof(CardModel)])
        ?? throw new MissingMethodException(nameof(AttackCommand), "FromCard");

    // 主分支：Passive(ctx, orb, target)；0.113+ 多了 bool countAffectedByHooks = false
    private static readonly MethodInfo OrbPassiveMethod =
        AccessTools.DeclaredMethod(typeof(OrbCmd), "Passive", [typeof(PlayerChoiceContext), typeof(OrbModel), typeof(Creature), typeof(bool)])
        ?? AccessTools.DeclaredMethod(typeof(OrbCmd), "Passive", [typeof(PlayerChoiceContext), typeof(OrbModel), typeof(Creature)])
        ?? throw new MissingMethodException(nameof(OrbCmd), "Passive");

    // 参数两版相同，返回值从 Task 变成了 Task<CardPileAddResult?>——返回类型不同在 IL 里就是另一个方法。
    private static readonly MethodInfo ExhaustMethod =
        AccessTools.DeclaredMethod(typeof(CardCmd), "Exhaust", [typeof(PlayerChoiceContext), typeof(CardModel), typeof(bool), typeof(bool)])
        ?? throw new MissingMethodException(nameof(CardCmd), "Exhaust");

    /// <summary>AttackCommand.FromCard。新版需要 cardPlay，旧版忽略它。</summary>
    public static AttackCommand FromCardCompat(this AttackCommand attack, CardModel card, CardPlay? cardPlay) =>
        (AttackCommand)FromCardMethod.Invoke(attack, FromCardMethod.GetParameters().Length == 2 ? [card, cardPlay] : [card])!;

    /// <summary>OrbCmd.Passive，countAffectedByHooks 取新版默认值 false。</summary>
    public static Task OrbPassive(PlayerChoiceContext choiceContext, OrbModel orb, Creature? target) =>
        (Task)OrbPassiveMethod.Invoke(null, OrbPassiveMethod.GetParameters().Length == 4 ? [choiceContext, orb, target, false] : [choiceContext, orb, target])!;

    /// <summary>CardCmd.Exhaust。新版的 Task&lt;T&gt; 也是 Task，调用方只需 await。</summary>
    public static Task Exhaust(PlayerChoiceContext choiceContext, CardModel card) =>
        (Task)ExhaustMethod.Invoke(null, [choiceContext, card, false, false])!;
}
