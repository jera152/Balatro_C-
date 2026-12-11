using System;
using System.Collections.Generic;
using balatro2627.Classes;
using balatro2627.Enums;

namespace balatro2627
{
    public class Deck
    {
        public List<Card> availableCards;
        public List<Card> usedCards;

        public Deck()
        {
            this.availableCards = new List<Card>();
            this.usedCards = new List<Card>();

            
            foreach (Suit suit in Enum.GetValues(typeof(Suit)))
            {
                
                foreach (Rank rank in Enum.GetValues(typeof(Rank)))
                {
                    Card newCard = new Card(rank, suit);
                    availableCards.Add(newCard);
                }
            }
        }
    }
}