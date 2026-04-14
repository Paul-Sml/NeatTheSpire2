using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using NeatTheSpire2.NeatTheSpire2Code.Cards.Silent;

namespace NeatTheSpire2.NeatTheSpire2Code.Powers;

public class UrchinCloakPower : CustomTemporaryPowerModel
{
    protected override Func<Creature, decimal, Creature?, CardModel?, bool, Task> ApplyPowerFunc
        => (creature, amount, applier, cardSource, _)
            => PowerCmd.Apply<ThornsPower>(creature, amount, applier, cardSource);
    public override PowerModel InternallyAppliedPower => new ThornsPower();
    public override AbstractModel OriginModel => (AbstractModel) ModelDb.Card<UrchinCloak>();
}