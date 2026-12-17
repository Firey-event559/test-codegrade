class Deck
{
    // Create field _cards
    public int Count => _cards.Count;
    private readonly Random _rng = new(0);
    private readonly Stack<Card> _cards = new Stack<Card>();

    public Deck()
    {
        InitializeDeck();
        Shuffle();
    }

    private void InitializeDeck()
    {
        List<string> ranks = ["2", "3", "4", "5", "6", "7", "8", "9", "10", "Jack", "Queen", "King", "Ace"];
        foreach (Suit suit in Enum.GetValues<Suit>())
        {
            foreach (string rank in ranks)
            {
                // Create a new Card using variables `suit` and `rank`
                Card henk = new Card(suit,rank);
                // and add it to _cards
                _cards.Push(henk);
            }
        }
    }

    private void Shuffle()
    {
        List<Card> list = new(_cards);
        _cards.Clear();

        while (list.Count > 0)
        {
            int index = _rng.Next(list.Count);
            _cards.Push(list[index]);
            list.RemoveAt(index);
        }
    }

    public void Add(Card card)
    {
        _cards.Push(card);
    }

    public Card Draw()
    {
        if(_cards.Count == 0){
            return null;
        }
        return _cards.Pop();
    }

    public List<Card> Draw(int amount)
    {
        List<Card> test2 = new List<Card>();

        if(_cards.Count == 0){
            return null;
        }
        if(_cards.Count < amount){
            return null;
        }
        for(int i = 0; i < amount; i++){
            Card card = _cards.Pop();
            test2.Add(card);
        }
        return test2;
    }
}