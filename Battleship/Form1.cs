using System.Drawing;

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
            StartButton.Enabled = false;
            console();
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
        bool first = true;
        List<string> ShipCoord = new List<string>();
        Dictionary<string, int> ShipValues = new Dictionary<string, int>();
        void console()
        {
            if (first)
            {
                ShipCoord = CoordinatesManagement.GetCoordinates();

                foreach (var coord in ShipCoord)
                {
                    Console.WriteLine(coord);
                }

                foreach (var ship in ShipCoord)
                {
                    string cleaned = ship.Replace(";", "").Trim();
                    string[] coords = cleaned.Split(',');

                    foreach (var coord in coords)
                    {
                        if (!string.IsNullOrEmpty(coord))
                            ShipValues[coord.Trim()] = 0;
                    }
                }
                first = false;
            }
            LabelEnemy.Text = "";

            

            for (int i = 0; i < ShipCoord.Count; i++)
            {
                string cleaned = ShipCoord[i].Replace(";", "").Trim();
                string[] coords = cleaned.Split(',');

                for (int j = 0; j < coords.Length; j++)
                {
                    string coord = coords[j].Trim();
                    if (string.IsNullOrEmpty(coord)) continue;

                    bool hit = ShipValues.ContainsKey(coord) && ShipValues[coord] == 1;
                    LabelEnemy.Text += hit ? "X" : "#";
                }

                if (i < ShipCoord.Count - 1)
                    LabelEnemy.Text += ", ";
            }
            if (!LabelEnemy.Text.Contains("#"))
            {
                MessageBox.Show("You Won");
            }
        }
        void p2Click(object sender, EventArgs e)
        {
            Button button = (Button)sender;

            if (ShipValues.ContainsKey(button.Name))
            {
                ShipValues[button.Name] = 1;
                button.Enabled = false;
                console(); // ekraný güncelle
            }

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
