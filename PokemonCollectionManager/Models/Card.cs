using System;
using System.Collections.Generic;
using System.Text;

namespace PokemonCollectionManager.Models
{
    internal class Card
    {
        string cardName;
        string cardNumber;
        bool owned; 

        public string CardName { get { return cardName; } set { cardName = value; } }

        public string CardNumber { get { return cardNumber; } set { cardNumber = value; } }

        public bool Owned { get { return owned; } set { owned = value; } }

    }
}
