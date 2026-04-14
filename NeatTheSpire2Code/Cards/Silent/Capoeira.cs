// using BaseLib.Utils;
// using MegaCrit.Sts2.Core.Commands;
// using MegaCrit.Sts2.Core.Entities.Cards;
// using MegaCrit.Sts2.Core.GameActions.Multiplayer;
// using MegaCrit.Sts2.Core.HoverTips;
// using MegaCrit.Sts2.Core.Localization.DynamicVars;
// using MegaCrit.Sts2.Core.Models.CardPools;
// using MegaCrit.Sts2.Core.Models.Powers;
// using MegaCrit.Sts2.Core.ValueProps;
// using NeatTheSpire2.NeatTheSpire2Code.Powers;
//
// namespace NeatTheSpire2.NeatTheSpire2Code.Cards.Silent;
//
// [Pool(typeof(SilentCardPool))]
// public class Capoeira() : NeatTheSpire2Card(1,
//     CardType.Attack, CardRarity.Common,
//     TargetType.AnyEnemy)
// {
//     protected override IEnumerable<DynamicVar> CanonicalVars => [new DamageVar(6m, ValueProp.Move), new PowerVar<DexterityPower>(2m)];
//     protected override IEnumerable<IHoverTip> ExtraHoverTips => [HoverTipFactory.FromPower<DexterityPower>()];
//
//     protected override async Task OnPlay(
//         PlayerChoiceContext choiceContext,
//         CardPlay cardPlay)
//     {
//         ArgumentNullException.ThrowIfNull(cardPlay.Target, "cardPlay.Target");
//         await DamageCmd.Attack(base.DynamicVars.Damage.BaseValue).FromCard(this).Targeting(cardPlay.Target)
//             .WithHitFx("vfx/vfx_attack_slash")
//             .Execute(choiceContext);
//         await CreatureCmd.TriggerAnim(base.Owner.Creature, "Cast", base.Owner.Character.CastAnimDelay);
//         await PowerCmd.Apply<CapoeiraPower>(base.Owner.Creature, base.DynamicVars.Dexterity.BaseValue, base.Owner.Creature, this);
//     }
//
//     protected override void OnUpgrade()
//     {
//         base.DynamicVars.Damage.UpgradeValueBy(2m);
//         base.DynamicVars.Dexterity.UpgradeValueBy(1m);
//     }
// }