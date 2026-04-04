// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.Extensions;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models;
// using MegaCrit.Sts2.Core.Models.CardPools;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Defect;
//
// [Pool(typeof(DefectCardPool))]
// public class OneForOne() : NeatTheSpire2Card(1,
//     CardType.Attack, CardRarity.Uncommon,
//     TargetType.AnyEnemy)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(5m, ValueProp.Move), new CardsVar(1)];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay cardPlay)
//     {
//         ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
//         await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this).Targeting(cardPlay.Target)
//             .WithHitFx("vfx/vfx_attack_slash")
//             .Execute(choiceContext);
//         IEnumerable<CardModel> enumerable = PileType.Discard.GetPile(base.Owner).Cards.Where(Filter).ToList();
//         await CardPileCmd.Add(enumerable.TakeRandom(base.DynamicVars.Cards.IntValue, base.Owner.RunState.Rng.CombatCardSelection), PileType.Hand);
//     }
//
//     private bool Filter(CardModel card)
//     {
//         bool flag = card.EnergyCost.GetWithModifiers(CostModifiers.All) == 0 && !card.EnergyCost.CostsX;
//         bool flag2 = flag;
//         if (flag2)
//         {
//             CardType type = card.Type;
//             bool flag3 = (uint)(type - 1) <= 2u;
//             flag2 = flag3;
//         }
//         return flag2;
//     }
//     
//     protected override void OnUpgrade()
//     {
//         base.DynamicVars.Damage.UpgradeValueBy(1m);
//         base.DynamicVars.Cards.UpgradeValueBy(1);
//     }
// }