using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace NeatTheSpire2.NeatTheSpire2Code.Enchants;

public class SlipperyEnchant : EnchantmentModel
{
    protected override void OnEnchant()
    {
        base.Card.AddKeyword(CardKeyword.Sly);
    }
}