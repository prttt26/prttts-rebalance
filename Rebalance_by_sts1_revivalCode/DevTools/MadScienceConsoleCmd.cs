#if DEBUG
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Runs;

namespace Rebalance_by_sts1_revival.Rebalance_by_sts1_revivalCode.DevTools;

/// <summary>
/// 开发用控制台命令：生成指定类型 + 附加效果的「疯狂科学」。仅 Debug 构建编入，Release（工坊包）里没有。
///
/// 原版 `card MAD_SCIENCE` 只能生成类型、效果都未设置的空卡；`event TINKER_TIME` 的类型和效果
/// 都是 3 选 2 随机，想要的那个不一定出现。DevConsole 会反射扫描 mod 程序集里的
/// AbstractConsoleCmd 子类，所以这里声明即注册。
///
/// 用法：madscience &lt;attack|skill|power&gt; &lt;rider&gt; [pile]   例：madscience power expertise
/// </summary>
public class MadScienceConsoleCmd : AbstractConsoleCmd
{
    // 与 TinkerTime.ChooseRiderEffect 的分组一致：只允许事件本身能产出的组合。
    private static readonly Dictionary<CardType, TinkerTime.RiderEffect[]> Riders = new()
    {
        [CardType.Attack] = [TinkerTime.RiderEffect.Sapping, TinkerTime.RiderEffect.Violence, TinkerTime.RiderEffect.Choking],
        [CardType.Skill] = [TinkerTime.RiderEffect.Energized, TinkerTime.RiderEffect.Wisdom, TinkerTime.RiderEffect.Chaos],
        [CardType.Power] = [TinkerTime.RiderEffect.Expertise, TinkerTime.RiderEffect.Curious, TinkerTime.RiderEffect.Improvement],
    };

    public override string CmdName => "madscience";

    public override string Args => "<type:attack|skill|power> <rider:string> [pileName:string]";

    public override string Description => "[Rebalance dev] Spawns Mad Science with the given type and rider (hand by default).";

    public override bool IsNetworked => true;

    public override CmdResult Process(Player? issuingPlayer, string[] args)
    {
        if (args.Length < 2)
        {
            return new CmdResult(success: false, "Usage: madscience <attack|skill|power> <rider> [pile]");
        }
        if (!RunManager.Instance.IsInProgress)
        {
            return new CmdResult(success: false, "A run is currently not in progress!");
        }
        if (!TryParseEnum<CardType>(args[0], out var type) || !Riders.TryGetValue(type, out var allowed))
        {
            return new CmdResult(success: false, $"Unknown type '{args[0]}'. Valid: {string.Join(", ", Riders.Keys)}");
        }
        if (!TryParseEnum<TinkerTime.RiderEffect>(args[1], out var rider) || !allowed.Contains(rider))
        {
            return new CmdResult(success: false, $"Rider '{args[1]}' is not valid for {type}. Valid: {string.Join(", ", allowed)}");
        }

        var pile = PileType.Hand;
        if (args.Length >= 3 && !TryParseEnum(args[2], out pile))
        {
            return new CmdResult(success: false, $"Unknown pile '{args[2]}'. Valid piles: {string.Join(", ", Enum.GetNames<PileType>())}");
        }
        if (pile == PileType.Hand && PileType.Hand.GetPile(issuingPlayer).Cards.Count >= CardPile.MaxCardsInHand)
        {
            return new CmdResult(success: false, "The hand is full.");
        }

        // 与原版 CardConsoleCmd 相同：战斗牌堆用战斗 scope，牌组等用 run scope。
        ICardScope scope = pile.IsCombatPile() ? CombatManager.Instance.DebugOnlyGetState() : RunManager.Instance.DebugOnlyGetState();
        var card = (MadScience)scope.CreateCard(ModelDb.Card<MadScience>(), issuingPlayer);
        card.TinkerTimeType = type;
        card.TinkerTimeRider = rider;

        var task = CardPileCmd.Add(card, pile);
        return new CmdResult(task, success: true, $"Added Mad Science ({type}, {rider}) to '{pile}'");
    }

    public override CompletionResult GetArgumentCompletions(Player? player, string[] args)
    {
        if (args.Length <= 1)
        {
            return CompleteArgument(Riders.Keys.Select(t => t.ToString().ToLowerInvariant()), [], args.FirstOrDefault() ?? "");
        }
        if (args.Length == 2)
        {
            var riders = TryParseEnum<CardType>(args[0], out var type) && Riders.TryGetValue(type, out var allowed)
                ? allowed
                : Riders.Values.SelectMany(r => r);
            return CompleteArgument(riders.Select(r => r.ToString().ToLowerInvariant()), [args[0]], args[1]);
        }
        if (args.Length == 3)
        {
            return CompleteArgument(Enum.GetNames<PileType>(), [args[0], args[1]], args[2]);
        }
        return base.GetArgumentCompletions(player, args);
    }
}
#endif
