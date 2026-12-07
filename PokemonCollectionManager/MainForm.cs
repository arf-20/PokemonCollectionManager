using PokemonCollectionManager.Models;

namespace PokemonCollectionManager
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        List<Card> cardCollection = new List<Card>();
        int ownedCount = 0;
        int missingCount = 0;
        int totalCardsInSet = 0;
        decimal completion = 0;


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(textBoxSetName.Text == "")
            {
                MessageBox.Show("Set Name required before cards can be added.");
            }
            else if (textBoxCardName.Text == "")
            {
                MessageBox.Show("Please enter a card name.");
            }
            else if (textBoxCardNumber.Text == "")
            {
                MessageBox.Show("Please enter a card number.");
            }
            else if (textBoxTotalCardsInSet.Text == "")
            {
                MessageBox.Show("Please enter the number of cards in the set.");
            }
            else
            {
                Card newCard = new Card();
                newCard.CardName = textBoxCardName.Text;
                newCard.CardNumber = textBoxCardNumber.Text;

                if (checkBoxOwned.Checked == true) {
                    newCard.Owned = true;
                    ownedCount += 1; textOwned.Text = "Owned: " + ownedCount.ToString();
                }
                else
                {
                    newCard.Owned = false;
                }
             
                cardCollection.Add(newCard);

                dataGridView1.DataSource = null;
                dataGridView1.DataSource = cardCollection;
                dataGridView1.Columns["CardName"].HeaderText = "Card Name";
                dataGridView1.Columns["CardNumber"].HeaderText = "Card Number";
                dataGridView1.Columns["Owned"].HeaderText = "Owned";

                totalCardsInSet = Convert.ToInt32(textBoxTotalCardsInSet.Text);

                txtTotalCards.Text = "Total: " + totalCardsInSet.ToString();

                missingCount = totalCardsInSet - ownedCount;
                textMissingCount.Text = "Missing: " + missingCount.ToString();

                completion = ((decimal)ownedCount / totalCardsInSet) * 100;
                textCompletion.Text = "Completion: " + completion.ToString("0.00") + "%";

                MessageBox.Show("Card added to collection");

                textBoxCardName.Text = "";
                textBoxCardNumber.Text = "";
                checkBoxOwned.Checked = false;


            }
            
        }
    }
}
