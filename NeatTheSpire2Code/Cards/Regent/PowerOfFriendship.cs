using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using NeatTheSpire2.NeatTheSpire2Code.Cards;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Regent;

[Pool(typeof(RegentCardPool))]
public class PowerOfFriendship() : NeatTheSpire2Card(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<GiantRock>(this.IsUpgraded),
        HoverTipFactory.FromCard<Shiv>(this.IsUpgraded),
        HoverTipFactory.FromCard<Soul>(this.IsUpgraded),
        HoverTipFactory.FromCard<Dazed>(this.IsUpgraded)
    ];

    public override int CanonicalStarCost => 4;
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        List<CardModel> cards = [
            base.CombatState.CreateCard<GiantRock>(base.Owner),
            base.CombatState.CreateCard<Shiv>(base.Owner),
            base.CombatState.CreateCard<Soul>(base.Owner),
            base.CombatState.CreateCard<Dazed>(base.Owner)
        ];
        if (base.IsUpgraded)
        {
            CardCmd.Upgrade(cards, CardPreviewStyle.HorizontalLayout);
        }
        foreach (CardModel item in cards)
        {
            await CardPileCmd.AddGeneratedCardToCombat(item, PileType.Hand, addedByPlayer: true);
        }
    }

    protected override void OnUpgrade()
    {

    }
}