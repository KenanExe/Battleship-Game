using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Battleship
{
    internal class CoordinatesManagement
    {
        static string RawCoordinates;

        static List<string> Ships = new List<string>();

        static public void SetCoordinates()
        {
            Ships.Add(RawCoordinates);
            RawCoordinates = null;
        }
        static public void DelCoordinates()
        {
            RawCoordinates = null;
        }

        static public List<string> GetCoordinates()
        {
            return Ships;
        }
        static public int GetCoordinatesCount()
        {
            return Ships.Count;
        }


        static public void AddCoordinates(string Coordinates)
        {
            if (RawCoordinates == null)
            {
                RawCoordinates = Coordinates;
                RawCoordinates += ';';
            }
            else
            {
                var x = RawCoordinates[RawCoordinates.Length- 1];
                if (x == ';')
                {
                    RawCoordinates = RawCoordinates.Remove(RawCoordinates.Length - 1);
                    RawCoordinates += ',';
                    RawCoordinates += Coordinates;
                }
                else
                {
                    RawCoordinates += Coordinates;
                }
                RawCoordinates += ';';
            }
        }
    }
}
