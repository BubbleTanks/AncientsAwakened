using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.CardPools;

namespace AncientsAwakened.AncientsAwakenedCode.Cards.Leshy;

[Pool(typeof(CurseCardPool))]
public sealed class P03sIdea() : AncientsAwakenedCard(-1, CardType.Curse, CardRarity.Curse, TargetType.None)
{
    public override bool CanBeGeneratedByModifiers => false;
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Unplayable, CardKeyword.Eternal];
    public override int MaxUpgradeLevel => 0;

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

        var hand = PileType.Hand.GetPile(Owner);
        if (!hand.Cards.Contains(this))
            return Task.CompletedTask;
        
        var playableHand = hand.Cards.Where(c => !c.Keywords.Contains(CardKeyword.Unplayable)).ToList();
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
            await PlayerCmd.LoseEnergy(3, Owner);
        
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