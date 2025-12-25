using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject.item
{
    internal class Necklace : Jewerly
    {
        private bool isMageNecklace;

        private bool isWarriorNecklace;

        private int mana;

        private int rage;

        public bool IsMageNecklace
        {
            get
            {
                return isMageNecklace;
            }
        }

        public bool IsWarriorNecklace
        {
            get
            {
                return isWarriorNecklace;
            }
        }

        public int Mana
        {
            get
            {
                return mana;
            }
        }

        public int Rage
        {
            get
            {
                return rage;
            }
        }


        public Necklace(int maxStack, string name, string description, int mana, int rage, bool isMageNecklace, bool isWarriorNecklace) : base(maxStack, name, description)
        {
            this.mana = mana;
            this.rage = rage;
            this.isMageNecklace = isMageNecklace;
            this.isWarriorNecklace = isWarriorNecklace;
        }

        public void GetInfo()
        {
            Console.WriteLine($"{name} : {description}");
        }
    }
}
