using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Mage : Player
    {
        private int mana;
        private int intelligence;
        private const int intelligenceMultiplier = 5;

        public int Mana
        {
            get 
            { 
                return mana; 
            }
            set
            {
                mana = value;
            }
        }

        public int Intelligence
        {
            get
            {
                return intelligence;
            }
            set
            {
                intelligence = value;
            }
        }

        public Mage(int maxHealth, int baseDamage, int intelligence, string name, Inventory inventory, int defence) : base(maxHealth, baseDamage, 0, name, inventory, defence)
        {
            mana = 0;
            this.intelligence = intelligence;
            this.baseDamage = baseDamage + intelligenceMultiplier * intelligence;
        }

        public override void Attack()
        {
            throw new NotImplementedException();
        }

        public override void ApplyDamage(int damage)
        {
            throw new NotImplementedException();
        }

        public void AddIntelligence(int amount)
        {
            intelligence += amount;
        }
    }
}
