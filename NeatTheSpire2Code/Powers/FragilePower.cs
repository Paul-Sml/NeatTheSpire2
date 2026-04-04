using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Powers;
using NeatTheSpire2.NeatTheSpire2Code.Cards.Defect;

namespace NeatTheSpire2.NeatTheSpire2Code.Powers;

public class FragilePower : TemporaryStrengthPower
{
    public override AbstractModel OriginModel => (AbstractModel) ModelDb.Card<Fragile>();

    protected override bool IsPositive => false;
}