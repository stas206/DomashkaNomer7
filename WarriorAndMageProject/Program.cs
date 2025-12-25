using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarriorAndMageProject.item;

namespace WarriorAndMageProject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inventory inventoryMage = new Inventory();

            Inventory inventoryWarrior = new Inventory();

            Mage mage = new Mage(100, 20, 10, "Vova", inventoryMage, 10);

            Warrior warrior = new Warrior(100, 20, 20, "Nasta", inventoryWarrior, 30);



            Bomb bomb = new Bomb(5, 10, "BOOM", "BIG BOOOM");

            Armor helmet = new Armor(5, "helmet", "Increase defence", true, false, false, false, false, true, false, 10, 0);

            Armor breastplate = new Armor(5, "breastplate", "Increase defence", false, true, false, false, false, true, false, 10, 0);

            Armor gloves = new Armor(5, "gloves", "Increase defence", false, false, true, false, false, true, false, 10, 5);

            Armor footProtection = new Armor(5, "footProtection", "Increase defence", false, false, false, true, false, true, false, 10, 7);

            Armor boots = new Armor(5, "boots", "Increase defence", false, false, false, false, true, true, false, 10, 3);

            Weapon sword = new Weapon(1, "sword", "Increase baseStrength", 5, 2, 0, true, false);

            Armor legendarHelmet = new Armor(1, "Legendar helmet", "Increasse defence", true, false, false, false, false, false, true, 6, 2);

            Ring ring1 = new Ring(2, "Ring1", "Increase something", 4, 0, true, false);

            Ring ring2 = new Ring(2, "Ring2", "Increase something", 4, 0, true, false);

            Necklace necklace = new Necklace(1, "Necklace", "Increase something", 5, 6, false, true);


            EquipmentManager equipmentManagerMage = mage.EquipmentManager;

            EquipmentManager equipmentManagerWarrior = warrior.EquipmentManager;

            Console.WriteLine("Mage");
            Console.WriteLine(mage.Health + " health");
            Console.WriteLine(mage.BaseDamage + " BaseDamage");
            Console.WriteLine(mage.Mana + " Mana");
            Console.WriteLine(mage.Intelligence + " Intelligence");
            Console.WriteLine(mage.Defence + " Defence");

            Console.WriteLine();

            Console.WriteLine("Warrior");
            Console.WriteLine(warrior.Health + " Health");
            Console.WriteLine(warrior.BaseDamage + " BaseDamage");
            Console.WriteLine(warrior.Rage + " Rage");
            Console.WriteLine(warrior.Strength + " Strength");
            Console.WriteLine(warrior.Defence + " Defence");

            Console.WriteLine();


            equipmentManagerMage.EquipArmor(helmet, mage);
            equipmentManagerMage.EquipArmor(breastplate, mage);
            equipmentManagerMage.EquipArmor(gloves, mage);
            equipmentManagerMage.EquipArmor(footProtection, mage);
            equipmentManagerMage.EquipArmor(sword, mage);
            equipmentManagerWarrior.EquipWeapon(sword, warrior);

            equipmentManagerMage.EquipRing(ring1, mage);
            equipmentManagerMage.EquipRing(ring2, mage);
            equipmentManagerMage.EquipRing(ring1, mage);

            equipmentManagerMage.UnequipRing(ring1, mage);
            equipmentManagerMage.EquipRing(ring1, mage);
            equipmentManagerMage.EquipRing(ring2, mage);

            equipmentManagerWarrior.UnequipWeapon(sword, warrior);
            equipmentManagerWarrior.UnequipWeapon(sword, warrior);

            equipmentManagerWarrior.EquipNecklace(necklace, warrior);
            equipmentManagerWarrior.UnequipNecklace(necklace, warrior);

            equipmentManagerMage.UnequipArmor(helmet, mage);
            equipmentManagerMage.UnequipArmor(breastplate, mage);
            equipmentManagerMage.UnequipArmor(gloves, mage);
            equipmentManagerMage.UnequipArmor(footProtection, mage);

            Console.WriteLine();

            Console.WriteLine("Mage");
            Console.WriteLine(mage.Health + " health");
            Console.WriteLine(mage.BaseDamage + " BaseDamage");
            Console.WriteLine(mage.Mana + " Mana");
            Console.WriteLine(mage.Intelligence + " Intelligence");
            Console.WriteLine(mage.Defence + " Defence");

            Console.WriteLine();

            Console.WriteLine("Warrior");
            Console.WriteLine(warrior.Health + " Health");
            Console.WriteLine(warrior.BaseDamage + " BaseDamage");
            Console.WriteLine(warrior.Rage + " Rage");
            Console.WriteLine(warrior.Strength + " Strength");
            Console.WriteLine(warrior.Defence + " Defence");
        }
    }
}
