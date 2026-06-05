using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;
using static Battleship.CoordinatesManagement;

namespace Battleship
{
    internal class CreateShips
    {
        public static bool CreateShip(Control.ControlCollection controls, int ShipSize)
        {
            Random random = new Random();
            int Ship1CenterVertical = random.Next(0, 10);
            char Ship1Key = (char)('a' + Ship1CenterVertical);
            int Ship1CenterHorizontal = random.Next(0, 10);
            string Ship1Center = $"p2{Ship1Key}{Ship1CenterHorizontal}";
            bool TryFit = false;

            for (int i = 0; i < 8; i++)
            {
                bool result = CheakRotation(controls, Ship1Center, ShipSize, Ship1Key, Ship1CenterHorizontal);
                if (result)
                {
                    TryFit = true;
                    CoordinatesManagement.SetCoordinates();
                    break;
                }
                if (i == 7 && !result)
                {
                    TryFit = false;
                    break;
                }
            }
            return TryFit;
        }
        static bool CheakRotation(Control.ControlCollection controls, string Ship1Center, int ShipSize, char Ship1Key, int Ship1CenterHorizontal)
        {
            Random random = new Random();
            int Rotation = random.Next(0, 4);
            bool Try = false;
            switch (Rotation)
            {
                case 0:
                    Try = ShipToButtonDown(controls, Ship1Center, ShipSize, Ship1Key, Ship1CenterHorizontal);
                    break;
                case 1:
                    Try = ShipToButtonUp(controls, Ship1Center, ShipSize, Ship1Key, Ship1CenterHorizontal);
                    break;
                case 2:
                    Try = ShipToButtonRight(controls, Ship1Center, ShipSize, Ship1Key, Ship1CenterHorizontal);
                    break;
                case 3:
                    Try = ShipToButtonLeft(controls, Ship1Center, ShipSize, Ship1Key, Ship1CenterHorizontal);
                    break;
            }
            return Try;
        }

        #region Ship Rotation Up
        static bool ShipToButtonDown(Control.ControlCollection controls, string Ship1Center, int ShipSize, char Ship1Key, int Ship1CenterHorizontal)
        {
            bool CenterCheck = ShipToButtonCheck(controls[Ship1Center].FindForm(), Ship1Center);
            if (CenterCheck)
            {
                for (int i = 0; i < ShipSize; i++)
                {
                    bool CheackLeft = ShipToButtonCheck(controls[Ship1Center].FindForm(), $"p2{(char)(Ship1Key + i)}{Ship1CenterHorizontal}");
                    if (CheackLeft)
                    {
                        ShipToButtonPlant(controls[Ship1Center].FindForm(), $"p2{(char)(Ship1Key + i)}{Ship1CenterHorizontal}");
                    }
                    else
                    {
                        for (global::System.Int32 j = 0; j < i; j++)
                        {
                            ShipToButtonPlant(controls[Ship1Center].FindForm(), $"p2{(char)(Ship1Key + j)}{Ship1CenterHorizontal}", Color.Gray);
                        }
                        ShipToButtonPlant(controls[Ship1Center].FindForm(), Ship1Center, Color.Gray);
                        return false;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Ship Rotation Down
        static bool ShipToButtonUp(Control.ControlCollection controls, string Ship1Center, int ShipSize, char Ship1Key, int Ship1CenterHorizontal)
        {
            bool CenterCheck = ShipToButtonCheck(controls[Ship1Center].FindForm(), Ship1Center);
            if (CenterCheck)
            {
                for (int i = 0; i < ShipSize; i++)
                {
                    bool CheackLeft = ShipToButtonCheck(controls[Ship1Center].FindForm(), $"p2{(char)(Ship1Key - i)}{Ship1CenterHorizontal}");
                    if (CheackLeft)
                    {
                        ShipToButtonPlant(controls[Ship1Center].FindForm(), $"p2{(char)(Ship1Key - i)}{Ship1CenterHorizontal}");
                    }
                    else
                    {
                        for (global::System.Int32 j = 0; j < i; j++)
                        {
                            ShipToButtonPlant(controls[Ship1Center].FindForm(), $"p2{(char)(Ship1Key - j)}{Ship1CenterHorizontal}", Color.Gray);
                        }
                        ShipToButtonPlant(controls[Ship1Center].FindForm(), Ship1Center, Color.Gray);
                        return false;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Ship Rotation Right
        static bool ShipToButtonRight(Control.ControlCollection controls, string Ship1Center, int ShipSize, char Ship1Key, int Ship1CenterHorizontal)
        {
            bool CenterCheck = ShipToButtonCheck(controls[Ship1Center].FindForm(), Ship1Center);
            if (CenterCheck)
            {
                for (int i = 0; i < ShipSize; i++)
                {
                    bool CheackLeft = ShipToButtonCheck(controls[Ship1Center].FindForm(), $"p2{Ship1Key}{Ship1CenterHorizontal + i}");
                    if (CheackLeft)
                    {
                        ShipToButtonPlant(controls[Ship1Center].FindForm(), $"p2{Ship1Key}{Ship1CenterHorizontal + i}");
                    }
                    else
                    {
                        for (global::System.Int32 j = 0; j < i; j++)
                        {
                            ShipToButtonPlant(controls[Ship1Center].FindForm(), $"p2{Ship1Key}{Ship1CenterHorizontal + j}", Color.Gray);
                        }
                        ShipToButtonPlant(controls[Ship1Center].FindForm(), Ship1Center, Color.Gray);
                        return false;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion

        #region Ship Rotation Left
        static bool ShipToButtonLeft(Control.ControlCollection controls, string Ship1Center, int ShipSize, char Ship1Key, int Ship1CenterHorizontal)
        {
            bool CenterCheck = ShipToButtonCheck(controls[Ship1Center].FindForm(), Ship1Center);
            if (CenterCheck)
            {
                for (int i = 0; i < ShipSize; i++)
                {
                    bool CheackLeft = ShipToButtonCheck(controls[Ship1Center].FindForm(), $"p2{Ship1Key}{Ship1CenterHorizontal - i}");
                    if (CheackLeft)
                    {
                        ShipToButtonPlant(controls[Ship1Center].FindForm(), $"p2{Ship1Key}{Ship1CenterHorizontal - i}");
                    }
                    else
                    {
                        for (global::System.Int32 j = 0; j < i; j++)
                        {
                            ShipToButtonPlant(controls[Ship1Center].FindForm(), $"p2{Ship1Key}{Ship1CenterHorizontal - j}", Color.Gray);
                        }
                        ShipToButtonPlant(controls[Ship1Center].FindForm(), Ship1Center, Color.Gray);
                        return false;
                    }
                }
                return true;
            }
            else
            {
                return false;
            }
        }
        #endregion






        private static bool ShipToButtonCheck(Form form, string ButtonName)
        {
            Control[] FindButton = form.Controls.Find(ButtonName, true);
            if (FindButton.Length > 0 && FindButton[0] is Button Ship)
            {
                if (Ship.RightToLeft == RightToLeft.No)
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            else
            {
                return false;
            }
        }
        private static void ShipToButtonPlant(Form form, string ButtonName, Color? color = null)
        {
            Color NewColor = color ?? Color.Blue;

            if (NewColor == Color.Blue)
            {
                Control[] FindButton = form.Controls.Find(ButtonName, true);
                if (FindButton.Length > 0 && FindButton[0] is Button Ship)
                {
                    Ship.RightToLeft = RightToLeft.Yes;
                    CoordinatesManagement.AddCoordinates(ButtonName);
                    //Ship.BackColor = Color.Green;
                }
            }
            else if (NewColor == Color.Gray)
            {
                Control[] FindButton = form.Controls.Find(ButtonName, true);
                if (FindButton.Length > 0 && FindButton[0] is Button Ship)
                {
                    Ship.RightToLeft = RightToLeft.No;
                    CoordinatesManagement.DelCoordinates();
                    //Ship.BackColor = Color.LightGray;
                }
            }
        }
    }
}



