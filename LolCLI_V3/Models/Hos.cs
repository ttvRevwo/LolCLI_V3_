using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace LolCLI_V3.Models
{
    public class Hos
    {
        public string Name { get; private set; }
        public string Title { get; private set; }
        public string Category { get; private set; }
        public double HP { get; private set; }
        public double Movespeed { get; private set; }
        public double Armor { get; private set; }

        public Hos(string sor)
        {
            string[] adatok = sor.Split(';');
            Name = adatok[0];
            Title = adatok[1];
            Category = adatok[2];
            HP = Convert.ToDouble(adatok[3]);
            Movespeed = Convert.ToDouble(adatok[4]);
            Armor = Convert.ToDouble(adatok[5]);
        }

        public double ArmorLevel(int level)
        {
            if (level < 1 || level > 18)
            {
                return -1;
            }
            double armorPerLevel = 0;
            switch (Category)
            {
                case "Fighter":
                    armorPerLevel = 20;
                    break;
                case "Mage":
                    armorPerLevel = 15;
                    break;
                case "Assassin":
                    armorPerLevel = 18;
                    break;
                case "Tank":
                    armorPerLevel = 40;
                    break;
                case "Marksman":
                    armorPerLevel = 10;
                    break;
                case "Support":
                    armorPerLevel = 30;
                    break;
            }
            return Armor + armorPerLevel * (level);
        }
    }
}
