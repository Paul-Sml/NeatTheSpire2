// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.Combat;
// using MegaCrit.Sts2.Core.Combat.History.Entries;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models.CardPools;
// using MegaCrit.Sts2.Core.ValueProps;
//
// namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Silent;
//
// [Pool(typeof(SilentCardPool))]
// public class SurpriseAttack() : NeatTheSpire2Card(1,
//     CardType.Attack, CardRarity.Common,
//     TargetType.AnyEnemy)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(8m, ValueProp.Move)];
//     private bool HasBeenPlayed => CombatManager.Instance.History.CardPlaysFinished.Any((CardPlayFinishedEntry e) => e.CardPlay.Card == this);
//     
//     protected override bool ShouldGlowGoldInternal => !HasBeenPlayed;
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay cardPlay)
//     {
//         ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
//         var hitCount = 1;
//         if (HasBeenPlayed)
//         {
//             hitCount++;
//         }
//         await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).WithHitCount(hitCount).FromCard(this).Targeting(cardPlay.Target)
//             .WithHitFx("vfx/vfx_attack_slash")
//             .Execute(choiceContext);
//     }
//
//     protected override void OnUpgrade()
//     {
//         base.DynamicVars.Damage.UpgradeValueBy(2m);
//     }
// }