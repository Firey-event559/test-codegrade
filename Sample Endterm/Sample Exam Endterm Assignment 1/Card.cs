class Card : IComparable<Card>
{
    public readonly Suit CardSuit;
    public readonly string Rank;

    public Card(Suit suit, string rank)
    {
        CardSuit = suit;
        Rank = rank;
    }

    public int CompareTo(Card? other)
    {
        if (other is null) { return 1; }

        int rankCompare = GetNumericValue(this).CompareTo(GetNumericValue(other));
        if (rankCompare != 0) { return rankCompare; }

        int rank = this.CardSuit.CompareTo(other.CardSuit);


        return rank;
    }

    private static int GetNumericValue(Card card) => card.Rank switch
    {
        "Jack" => 11,
        "Queen" => 12,
        "King" => 13,
        "Ace" => 14,
        _ => int.Parse(card.Rank),
    };

    public override string ToString() => $"{Rank} of {CardSuit}";
}