namespace Battleship
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        bool test(int ShipSize)
        {
            bool Try = CreateShips.CreateShip(this.Controls, ShipSize);
            return Try;
        }
        private void DeBugButton_Click(object sender, EventArgs e)
        {
            CreateAllShips();
            DeBugButton.Enabled = false;
        }
        void CreateAllShips()
        {
            for (int i = 2; i < 7; i++)
            {
                bool Try = test(i);
                if (!Try)
                {
                    i--;
                }
            }
        }

        void p2Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;
            if (button.RightToLeft == RightToLeft.Yes)
            {
                button.BackColor = Color.Red;
            }
            else if (button.RightToLeft == RightToLeft.No)
            {
                button.Text = "X";
            }
        }
    }
}
