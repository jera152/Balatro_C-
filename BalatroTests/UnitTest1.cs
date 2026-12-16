using balatro2627;

namespace BalatroTests
{
    public class UnitTest1
    {
        public class DeckTest1
        {
            [Fact]
            public void Test52Cards()
            {
                Deck myDeck = new Deck();
                Assert.Equal(52, myDeck.availableCards.Count);
            }
        }
    }
}
