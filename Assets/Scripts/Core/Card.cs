using System.Collections.Generic;

namespace PokerPredictor.Core
{
    public enum Suit
    {
        Unknown = 0,
        Spade,
        Heart,
        Diamond,
        Club
    }

    public enum Rank
    {
        Unknown = 0,
        Two = 2,
        Three = 3,
        Four = 4,
        Five = 5,
        Six = 6,
        Seven = 7,
        Eight = 8,
        Nine = 9,
        Ten = 10,
        Jack = 11,
        Queen = 12,
        King = 13,
        Ace = 14
    }

    public struct Card
    {
        public Suit Suit;
        public Rank Rank;

        public Card(Suit suit, Rank rank)
        {
            Suit = suit;
            Rank = rank;
        }

        public bool IsValid()
        {
            return Suit != Suit.Unknown && Rank != Rank.Unknown;
        }

        public override string ToString()
        {
            if (!IsValid()) return "Unknown Card";

            string rankStr = Rank switch
            {
                Rank.Jack => "J",
                Rank.Queen => "Q",
                Rank.King => "K",
                Rank.Ace => "A",
                _ => ((int)Rank).ToString()
            };

            string suitStr = Suit switch
            {
                Suit.Spade => "♠",
                Suit.Heart => "♥",
                Suit.Diamond => "♦",
                Suit.Club => "♣",
                _ => "?"
            };

            return $"{suitStr}{rankStr}";
        }
    }
}
