using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Bindings.MegaSpine;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Helpers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Cards;
using MegaCrit.Sts2.Core.Models.Orbs;

namespace NeatTheSpire2.NeatTheSpire2Code.Orbs;

public class MagneticOrb: CustomOrbModel
{
    public override bool IncludeInRandomPool => true;
    
    protected override string PassiveSfx => "event:/sfx/characters/defect/defect_lightning_passive";

    protected override string EvokeSfx => "event:/sfx/characters/defect/defect_lightning_evoke";

    protected override string ChannelSfx => "event:/sfx/characters/defect/defect_lightning_channel";
    
    public override Color DarkenedColor => new Color("796606");

    public override Decimal PassiveVal => 1M;

    public override Decimal EvokeVal => this.ModifyOrbValue(3M);
    
    public override async Task AfterTurnStartOrbTrigger(PlayerChoiceContext choiceContext)
    {
        await this.Passive(choiceContext, (Creature) null);
    }
    
    public override async Task Passive(PlayerChoiceContext choiceContext, Creature? target)
    {
        if (target != null)
            throw new InvalidOperationException("Magnetic orbs cannot target creatures.");
        Trigger();
        await CardPileCmd.Draw(choiceContext, PassiveVal, base.Owner);
    }
    
    public override async Task<IEnumerable<Creature>> Evoke(PlayerChoiceContext playerChoiceContext)
    {
        PlayEvokeSfx();
        await CardPileCmd.Draw(playerChoiceContext, EvokeVal, base.Owner);
        return new List<Creature> { base.Owner.Creature};
    } 
    
    private Node2D _container;

    public override Node2D? CreateCustomSprite()
    {
        _container = new Node2D();
        
        var blue = new Sprite2D();
        blue.Texture = GD.Load<Texture2D>("res://NeatTheSpire2/images/orbs/MagneticOrbBlue.png");
        _container .AddChild(blue);
        var red = new Sprite2D();
        red.Texture = GD.Load<Texture2D>("res://NeatTheSpire2/images/orbs/MagneticOrbRed.png");
        _container .AddChild(red);
        
        return _container ;
    }
    
    public void _Ready()
    {
        if (_container != null)
        {
            var tween = _container.CreateTween().SetLoops();
            tween.TweenProperty(_container, "rotation", Mathf.Tau, 3f);
        }
    }

}