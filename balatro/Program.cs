using balatro2627.Classes;

namespace balatro2627
{
    class Program
    {
        static void Main(string[] args)
        {
            Deck myDeck = new Deck();

            Console.WriteLine("Aantal kaarten: " + myDeck.availableCards.Count);

            foreach (Card card in myDeck.availableCards)
            {
                card.printMe();
            }
        }
    }
}
