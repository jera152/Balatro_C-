using balatro2627.Classes;
using balatro2627.Enums;

namespace BalatroTests
{
    public class CardSelectionTests
    {
        [Fact]
        public void PlayerCanSelectCardsAndSelectionIsTracked()
        {
            var hand = new Hand();
            var two = new Card(Rank.Two, Suit.Hearts);
            var king = new Card(Rank.King, Suit.Clubs);
            hand.AddCard(two);
            hand.AddCard(king);

            Assert.True(hand.SelectCard(two));
            Assert.True(hand.SelectCard(king));
            Assert.Equal(new[] { two, king }, hand.SelectedCards);
        }

        [Fact]
        public void PlayerCanDeselectCard()
        {
            var hand = new Hand();
            var card = new Card(Rank.Seven, Suit.Spades);
            hand.AddCard(card);
            hand.SelectCard(card);

            Assert.True(hand.DeselectCard(card));
            Assert.Empty(hand.SelectedCards);
        }

        [Fact]
        public void CardOutsideHandCannotBeSelected()
        {
            var hand = new Hand();

            Assert.False(hand.SelectCard(new Card(Rank.Ace, Suit.Diamonds)));
            Assert.False(hand.IsSelectionValid());
        }

        [Fact]
        public void EmptySelectionCannotBeScored()
        {
            var hand = new Hand();

            Assert.Throws<InvalidOperationException>(() => hand.CalculateSelectedScore());
        }

        [Fact]
        public void OnlySelectedCardsContributeToScore()
        {
            var hand = new Hand();
            var two = new Card(Rank.Two, Suit.Hearts);
            var king = new Card(Rank.King, Suit.Clubs);
            var ace = new Card(Rank.Ace, Suit.Spades);
            hand.AddCard(two);
            hand.AddCard(king);
            hand.AddCard(ace);
            hand.SelectCard(two);
            hand.SelectCard(king);

            Assert.True(hand.IsSelectionValid());
            Assert.Equal(12, hand.CalculateSelectedScore());
            Assert.Equal(new[] { two, king }, hand.GetSelectedCardsForScoring());
        }

        [Fact]
        public void SameCardCannotBeAddedToHandTwice()
        {
            var hand = new Hand();
            var card = new Card(Rank.Five, Suit.Diamonds);

            Assert.True(hand.AddCard(card));
            Assert.False(hand.AddCard(card));
        }
    }
}
