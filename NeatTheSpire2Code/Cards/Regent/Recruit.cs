using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Regent;

[Pool(typeof(RegentCardPool))]
public class Recruit() : NeatTheSpire2Card(0,
    CardType.Skill, CardRarity.Common,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [];
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromCard<MinionStrike>(),
        HoverTipFactory.FromCard<MinionDiveBomb>(),
        HoverTipFactory.FromCard<MinionSacrifice>()
    ];

    public override int CanonicalStarCost => 2;
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        List<CardModel> list = [
            CombatState.CreateCard<MinionStrike>(base.Owner),
            CombatState.CreateCard<MinionDiveBomb>(base.Owner),
            CombatState.CreateCard<MinionSacrifice>(base.Owner)
        ];
        if (IsUpgraded)
            CardCmd.Upgrade((IEnumerable<CardModel>) list, CardPreviewStyle.HorizontalLayout);
        CardModel? card = await CardSelectCmd.FromChooseACardScreen(choiceContext, (IReadOnlyList<CardModel>) list, Owner, false);
        if (card == null)
            return;
        CardPileAddResult combat = await CardPileCmd.AddGeneratedCardToCombat(card, PileType.Hand, true);
    }

    protected override void OnUpgrade()
    {

    }
}