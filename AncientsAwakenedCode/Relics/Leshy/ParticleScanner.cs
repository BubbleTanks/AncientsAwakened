using AncientsAwakened.AncientsAwakenedCode.Cards.Leshy;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;

namespace AncientsAwakened.AncientsAwakenedCode.Relics.Leshy;

[Pool(typeof(EventRelicPool))]
public sealed class ParticleScanner : AncientsAwakenedRelic
{
    public override RelicRarity Rarity =>
        RelicRarity.Ancient;

    protected override IEnumerable<DynamicVar> CanonicalVars => [new EnergyVar(1), new EnergyVar("EnergyLoss", 3)];

    public override decimal ModifyMaxEnergy(Player player, decimal amount)
    {
        return player != Owner ? amount : amount + DynamicVars.Energy.IntValue;
    }
    
    public static readonly SpireField<CardModel, bool> P03Field = new(() => false);
    
    private CardModel? _selectedCard;

    private CardModel? SelectedCard
    {
        get => _selectedCard;
        set
        {
            AssertMutable();
            if(_selectedCard != null)
                P03Field.Set(_selectedCard, false);
            _selectedCard = value;
            if(value == null)
                return;
            P03Field.Set(value, true);
        }
    }

    public override Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player)
    {
        if(player != Owner)
            return Task.CompletedTask;
        
        var playableHand = PileType.Hand.GetPile(Owner).Cards.Where(c => !c.Keywords.Contains(CardKeyword.Unplayable)).ToList();
        if(playableHand.Count == 0)
            return Task.CompletedTask;
        
        var card = Owner.RunState.Rng.CombatCardSelection.NextItem(playableHand);
        if(card == null)
            return Task.CompletedTask;

        SelectedCard = card;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay cardPlay)
    {
        if (SelectedCard == null || cardPlay.Card.Owner != Owner)
            return;
        
        if (cardPlay.Card != SelectedCard)
            await PlayerCmd.LoseEnergy(DynamicVars["EnergyLoss"].BaseValue, Owner);
        
        SelectedCard = null;
    }

    public override Task AfterSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side, IEnumerable<Creature> participants)
    {
        if (side != Owner.Creature.Side || !participants.Contains(Owner.Creature))
            return Task.CompletedTask;
        SelectedCard = null;
        return Task.CompletedTask;
    }

}