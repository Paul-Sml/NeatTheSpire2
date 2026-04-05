// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.Entities.Creatures;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models.CardPools;
// using MegaCrit.Sts2.Core.Models.Powers;
// using MegaCrit.Sts2.Core.ValueProps;
// using NeatTheSpire2.NeatTheSpire2Code.Cards;
//
// namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Silent;
//
// [Pool(typeof(SilentCardPool))]
// public class TakeOut() : NeatTheSpire2Card(1,
//     CardType.Attack, CardRarity.Common,
//     TargetType.AllEnemies)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(7m, ValueProp.Move)];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         IReadOnlyList<Creature> hittableEnemies = base.CombatState.HittableEnemies;
//         if (hittableEnemies.Count == 1)
//         {
//             await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).WithHitCount(2).FromCard(this).Targeting(hittableEnemies.First())
//                 .WithHitFx("vfx/vfx_attack_slash")
//                 .Execute(choiceContext);
//         }
//         else
//         {
//             await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this).Targeting(hittableEnemies.First())
//                 .WithHitFx("vfx/vfx_attack_slash")
//                 .Execute(choiceContext);
//             await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this).Targeting(hittableEnemies.Last())
//                 .WithHitFx("vfx/vfx_attack_slash")
//                 .Execute(choiceContext);
//         }
//
//     
//     }
//
//     protected override void OnUpgrade()
//     {
//         base.DynamicVars.Damage.UpgradeValueBy(2m);
//     }
// }