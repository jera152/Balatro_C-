using balatro2627.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace balatro2627.Classes
{
    public class Card
    {
        
        public Rank number;
        public Suit suit;

        
        public Card(Rank number, Suit suit)
        {
            this.number = number;
            this.suit = suit;
        }

        
        public void printMe()
        {
            Console.WriteLine(number + " of " + suit);
        }
    }
}