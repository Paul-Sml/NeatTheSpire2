using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using NeatTheSpire2.NeatTheSpire2Code.Cards;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Regent;

[Pool(typeof(RegentCardPool))]
public class Savings() : NeatTheSpire2Card(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.Self)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new StarsVar(1), new DynamicVar(STAR_INCREASE,2m)];
    private const string STAR_INCREASE = "StarIncrease";
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        await PlayerCmd.GainStars(base.DynamicVars.Stars.BaseValue, base.Owner);
    }
    
    public override Task AfterCardDrawn(PlayerChoiceContext choiceContext, CardModel card, bool fromHandDraw)
    {
        if (card != this)
        {
            return Task.CompletedTask;
        }
        decimal baseValue = base.DynamicVars[STAR_INCREASE].BaseValue;
        base.DynamicVars.Stars.BaseValue += baseValue;
        return Task.CompletedTask;
    }
    
    protected override void OnUpgrade()
    {
        DynamicVars[STAR_INCREASE].UpgradeValueBy(1M);
    }
}