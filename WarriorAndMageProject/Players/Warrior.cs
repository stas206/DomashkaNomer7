using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarriorAndMageProject
{
    internal class Warrior : Player
    {
        private int rage;
        private int strength;
        private const int strengthMultiplier = 20;

        public int Rage
        {
            get
            {
                return rage;
            }
            set
            {
                rage = value;
            }
        }

        public int Strength
        {

            get
            {
                return strength;
            }
            set
            {
                strength = value;
            }
        }

        public Warrior(int maxHealth, int baseDamage, int strength, string name, Inventory inventory, int defence) : base(maxHealth, baseDamage, 10, name, inventory, defence)
        {
            rage = 0;
            this.strength = strength;
            this.baseDamage = baseDamage + strengthMultiplier * strength;
        }

        public override void Attack()
        {
            throw new NotImplementedException();
        }

        public override void ApplyDamage(int damage)
        {
            throw new NotImplementedException();
        }

        public void AddStrength(int amount)
        {
            strength += amount;
        }
    }
}
