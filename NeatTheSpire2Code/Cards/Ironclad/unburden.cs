// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.Entities.Creatures;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models.CardPools;
// using MegaCrit.Sts2.Core.Nodes.Vfx;
// using MegaCrit.Sts2.Core.ValueProps;
// using NeatTheSpire2.NeatTheSpire2Code.Cards;
//
// namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Ironclad;
//
// [Pool(typeof(IroncladCardPool))]
// public class unburden() : NeatTheSpire2Card(2,
//     CardType.Attack, CardRarity.Common,
//     TargetType.AnyEnemy)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(19m, ValueProp.Move)];
//     public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay cardPlay)
//     {
//         await DamageCmd.Attack(DynamicVars.Damage.BaseValue).FromCard(this).Targeting(cardPlay.Target)
//             .WithHitFx("vfx/vfx_heavy_blunt", null, "heavy_attack.mp3")
//             .WithHitVfxSpawnedAtBase()
//             .Execute(choiceContext);
//
//     }
//
//     protected override void OnUpgrade()
//     {
//         base.DynamicVars.Damage.UpgradeValueBy(5m);
//     }
// }