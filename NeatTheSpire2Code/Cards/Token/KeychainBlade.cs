using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Nodes.Vfx;
using MegaCrit.Sts2.Core.ValueProps;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Special;

[Pool(typeof(TokenCardPool))]
public class KeychainBlade() : NeatTheSpire2Card(0,
    CardType.Attack, CardRarity.Token,
    TargetType.AnyEnemy)
{  
    public Decimal _currentDamage = 5M;
    public Decimal CurrentDamage
    {
        get => this._currentDamage;
        set
        {
            this.AssertMutable();
            this._currentDamage = value;
        }
    }
    
    protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(_currentDamage, ValueProp.Move)];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain, CardKeyword.Exhaust];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay cardPlay)
    {
        ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
        await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this).Targeting(cardPlay.Target)
            .WithAttackerFx(null, "event:/sfx/characters/regent/regent_sovereign_blade")
            .WithHitVfxNode((Creature t) => NBigSlashImpactVfx.Create(t))
            .Execute(choiceContext);
    }

    public override Task AfterForge(decimal amount, Player forger, AbstractModel? source)
    {
        AddDamage(amount / 2);
        return base.AfterForge(amount, forger, source);
    }

    public void AddDamage(Decimal amount)
    {
        DamageVar damage = this.DynamicVars.Damage;
        damage.BaseValue = damage.BaseValue + amount;
        CurrentDamage = this.DynamicVars.Damage.BaseValue;
    }
    
    protected override void OnUpgrade()
    {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}