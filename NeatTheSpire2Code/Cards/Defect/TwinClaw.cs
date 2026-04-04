using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Defect;

[Pool(typeof(DefectCardPool))]
public class TwinClaw() : NeatTheSpire2Card(0,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy)
{
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(3m, ValueProp.Move), new DynamicVar(INCREASE, 2m)];
    const String INCREASE = "Increase";
    
    private decimal _extraDamageFromClawPlays;
    private decimal ExtraDamageFromClawPlays
    {
        get
        {
            return _extraDamageFromClawPlays;
        }
        set
        {
            AssertMutable();
            _extraDamageFromClawPlays = value;
        }
    }
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).WithHitCount(2).FromCard(this).Targeting(cardPlay.Target)
            .WithHitVfxNode((Creature t) => NScratchVfx.Create(t, goingRight: true))
            .Execute(choiceContext);
        IEnumerable<Claw> enumerable = base.Owner.PlayerCombatState.AllCards.OfType<Claw>();
        decimal baseValue = base.DynamicVars[INCREASE].BaseValue;
        foreach (Claw item in enumerable)
        {
            item.BuffFromClawPlay(baseValue);
        }
    }
    
    protected override void AfterDowngraded()
    {
        base.AfterDowngraded();
        base.DynamicVars.Damage.BaseValue += ExtraDamageFromClawPlays;
    }
    
    private void BuffFromClawPlay(decimal extraDamage)
    {
        base.DynamicVars.Damage.BaseValue += extraDamage;
        ExtraDamageFromClawPlays += extraDamage;
    }

    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        switch (cardPlay.Card)
        {
            case Claw claw:
                BuffFromClawPlay(claw.DynamicVars[INCREASE].BaseValue);
                break;
            case TwinClaw dualClaw:
                BuffFromClawPlay(dualClaw.DynamicVars[INCREASE].BaseValue);
                break;
        }

        return base.AfterCardPlayed(context, cardPlay);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars.Damage.UpgradeValueBy(1m);
        base.DynamicVars[INCREASE].UpgradeValueBy(1m);
    }
}