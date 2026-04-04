using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace NeatTheSpire2.NeatTheSpire2Code.Powers;

public class SharpenPower : NeatTheSpire2Power
{
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;
    
    public override Task AfterCardPlayed(PlayerChoiceContext context, CardPlay cardPlay)
    {
        if (cardPlay.Card.Owner != base.Owner.Player)
        {
            return Task.CompletedTask;
        }
        if (cardPlay.Card.Type != CardType.Attack)
        {
            return Task.CompletedTask;
        }
        if (cardPlay.Card.DynamicVars.Damage.BaseValue < 0)
        {
            return Task.CompletedTask;
        }
        Flash();
        cardPlay.Card.DynamicVars.Damage.BaseValue += base.Amount;
        return Task.CompletedTask;
    }
}