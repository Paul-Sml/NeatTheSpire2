using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.CardPools;
using MegaCrit.Sts2.Core.Models.Powers;
using NeatTheSpire2.NeatTheSpire2Code.Cards;
using NeatTheSpire2.NeatTheSpire2Code.Powers;

namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Silent;

[Pool(typeof(SilentCardPool))]
public class Droplets() : NeatTheSpire2Card(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self)
{
    private const string POISON_AMOUNT = "Poison_amount";

    protected override IEnumerable<DynamicVar> CanonicalVars => [new DynamicVar(POISON_AMOUNT, 1m)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play)
    {
        await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
        await PowerCmd.Apply<DropletsPower>(base.Owner.Creature, base.DynamicVars[POISON_AMOUNT].BaseValue, base.Owner.Creature, this);
    }

    protected override void OnUpgrade()
    {
        base.DynamicVars[POISON_AMOUNT].UpgradeValueBy(1m);
    }
}