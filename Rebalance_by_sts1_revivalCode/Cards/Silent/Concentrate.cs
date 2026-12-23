using BaseLib.Utils;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.ValueProps;

namespace Rebalance_by_sts1_revival.Rebalance_by_sts1_revivalCode.Cards.Silent;

/// <summary>
/// 全神贯注（原塔1猎人，改为先古）— 猎人先古，古老牙齿由「生存者」变化而来
/// 1费技能，奇巧：获得 8(11) 点格挡，丢弃 2 张手牌，获得 2(3) 点能量。
///
/// 格挡与生存者完全一致：古老牙齿会把生存者的升级状态继承过来，
/// 生存者+ 是 11 格挡，变化后若少于 11 会让玩家觉得换亏了。
/// 若嫌强，优先削奇巧（改成升级才获得），不要削格挡。
/// </summary>
[Pool(typeof(SilentCardPool))]
public sealed class Concentrate() : Rebalance_by_sts1_revivalCard(1, CardType.Skill, CardRarity.Ancient, TargetType.Self)
{
    private const int CardsToDiscard = 2;

    public override bool GainsBlock => true;

    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Sly];

    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new BlockVar(8m, ValueProp.Move), new EnergyVar(2)];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(CardKeyword.Sly), EnergyHoverTip];

    protected override async Task OnPlay(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        await CreatureCmd.GainBlock(Owner.Creature, DynamicVars.Block, cardPlay);

        var chosen = await CardSelectCmd.FromHandForDiscard(
            choiceContext, Owner,
            new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, CardsToDiscard), null, this);

        if (chosen.Any()) await CardCmd.Discard(choiceContext, chosen);

        // 手牌不足 2 张时照样给费，与弃子争先一致：丢弃是代价，付不满不没收收益。
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }

    protected override void OnUpgrade()
    {
        DynamicVars.Block.UpgradeValueBy(3m);  // 8 -> 11，与生存者+ 相同
        DynamicVars.Energy.UpgradeValueBy(1m); // 2 -> 3
    }
}
