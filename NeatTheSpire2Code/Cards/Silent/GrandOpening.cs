// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.CardSelection;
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
// public class GrandOpening() : NeatTheSpire2Card(0,
//     CardType.Attack, CardRarity.Rare,
//     TargetType.AllEnemies)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(30m, ValueProp.Move) ,new CardsVar(4)];
//
//     protected override bool ShouldGlowGoldInternal => IsPlayable;
//     protected override bool IsPlayable
//     {
//         get
//         {
//             var ownerPlayerCombatState = base.Owner.PlayerCombatState;
//             return ownerPlayerCombatState != null && ownerPlayerCombatState.Hand.Cards.Count == CardPile.maxCardsInHand;
//         }
//     }
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay play)
//     {
//         await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this).TargetingAllOpponents(base.CombatState)
//             .WithHitFx("vfx/vfx_attack_slash", null, "blunt_attack.mp3")
//             .Execute(choiceContext);
//         await CardCmd.Discard(choiceContext, await CardSelectCmd.FromHandForDiscard(choiceContext, base.Owner, new CardSelectorPrefs(CardSelectorPrefs.DiscardSelectionPrompt, base.DynamicVars.Cards.IntValue), null, this));
//     }
//
//     protected override void OnUpgrade()
//     {
//         base.DynamicVars.Damage.UpgradeValueBy(5m);
//     }
// }