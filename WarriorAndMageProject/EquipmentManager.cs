using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WarriorAndMageProject.item;

namespace WarriorAndMageProject
{
    internal class EquipmentManager
    {
        private Weapon weaponSlot;

        private Armor headArmorSlot;

        private Armor bodyArmorSlot;

        private Armor handsArmorSlot;

        private Armor legsArmorSlot;

        private Armor bootsArmorSlot;

        private List<Ring> ringsSlot = new List<Ring>();

        private Necklace necklaceSlot;

        private int maxRingsAmount = 2;

        private int extraBaseDamage;

        private int extraStrength;

        private int extraIntelligence;

        private int extraMana;

        private int extraRage;

        private int extraDefence;

        private int extraHealth;

        public void EquipWeapon(Item item, Player player)
        {
            if (item is Weapon)
            {
                Weapon weapon = (Weapon)item;

                if (weaponSlot == null)
                {
                    if (weapon.IsWarriorWeapon && player is Warrior)
                    {
                        weaponSlot = weapon;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetWeaponPoints(weapon, (Warrior)player);
                    }
                    else if (weapon.IsMageWeapon && player is Mage)
                    {
                        weaponSlot = weapon;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetWeaponPoints(weapon, (Mage)player);
                    }
                    else
                    {
                        Console.WriteLine("Невозможно экипировать выбранный предмет для данного персонажа");
                    }
                }
                else
                {
                    Console.WriteLine("Слот заполнен. Сначала снимите оружие");
                }
            }
            else
            {
                Console.WriteLine("Не удалось экипировать. Это не оружие");
            }
        }

        public void EquipArmor(Item item, Player player)
        {
            if (item is Armor)
            {
                Armor armor = (Armor)item;

                if (armor.IsWarriorArmor && player is Warrior)
                {
                    if (armor.OnHead && headArmorSlot == null)
                    {
                        headArmorSlot = armor;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetArmorPoints(armor, (Warrior)player);
                    }
                    else if (armor.OnBody && bodyArmorSlot == null)
                    {
                        bodyArmorSlot = armor;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetArmorPoints(armor, (Warrior)player);
                    }
                    else if (armor.OnHands && handsArmorSlot == null)
                    {
                        handsArmorSlot = armor;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetArmorPoints(armor, (Warrior)player);
                    }
                    else if (armor.OnLegs && legsArmorSlot == null)
                    {
                        legsArmorSlot = armor;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetArmorPoints(armor, (Warrior)player);
                    }
                    else if (armor.OnBoots && bootsArmorSlot == null)
                    {
                        bootsArmorSlot = armor;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetArmorPoints(armor, (Warrior)player);
                    }
                    else
                    {
                        Console.WriteLine("Слот заполнен. Сначала снимите прошлую броню");
                    }
                }

                else if (armor.IsMageArmor && player is Mage)
                {
                    if (armor.OnHead && headArmorSlot == null)
                    {
                        headArmorSlot = armor;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetArmorPoints(armor, (Mage)player);
                    }
                    else if (armor.OnBody && bodyArmorSlot == null)
                    {
                        bodyArmorSlot = armor;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetArmorPoints(armor, (Mage)player);
                    }
                    else if (armor.OnHands && handsArmorSlot == null)
                    {
                        handsArmorSlot = armor;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetArmorPoints(armor, (Mage)player);
                    }
                    else if (armor.OnLegs && legsArmorSlot == null)
                    {
                        legsArmorSlot = armor;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetArmorPoints(armor, (Mage)player);
                    }
                    else if (armor.OnBoots && bootsArmorSlot == null)
                    {
                        bootsArmorSlot = armor;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetArmorPoints(armor, (Mage)player);
                    }
                    else
                    {
                        Console.WriteLine("Слот заполнен. Сначала снимите прошлую броню");
                    }
                }
                else
                {
                    Console.WriteLine("Невозможно экипировать выбранный предмет для данного персонажа");
                }
            }
            else
            {
                Console.WriteLine("Не удалось экипировать. Это не броня");
            }
        }

        public void EquipRing(Item item, Player player)
        {
            if (item is Ring)
            {
                Ring ring = (Ring)item;

                if (ringsSlot.Count < maxRingsAmount)
                {
                    if (ring.IsMageRing && player is Mage)
                    {
                        ringsSlot.Add(ring);

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetRingsPoints(ring, (Mage)player);
                    }
                    else if (ring.IsWarriorRing && player is Warrior)
                    {
                        ringsSlot.Add(ring);

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetRingsPoints(ring, (Warrior)player);
                    }
                    else
                    {
                        Console.WriteLine("Невозможно экипировать выбранный предмет для данного персонажа");
                    }
                }
                else
                {
                    Console.WriteLine("Нет свободных слотов. Снимите хотя бы одно кольцо");
                }
            }
            else
            {
                Console.WriteLine("Не удалось экипировать. Это не кольцо");
            }
        }

        public void EquipNecklace(Item item, Player player)
        {
            if (item is Necklace)
            {
                Necklace necklace = (Necklace)item;

                if (necklaceSlot == null)
                {
                    if (necklace.IsMageNecklace && player is Mage)
                    {
                        necklaceSlot = (Necklace)item;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetNecklacePoints(necklace, (Mage)player);
                    }
                    else if (necklace.IsWarriorNecklace && player is Warrior)
                    {
                        necklaceSlot = (Necklace)item;

                        Console.WriteLine($"Предмет {item.Name} успешно экипирован");

                        GetNecklacePoints(necklace, (Warrior)player);
                    }
                    else
                    {
                        Console.WriteLine("Невозможно экипировать выбранный предмет для данного персонажа");
                    }
                }
                else
                {
                    Console.WriteLine("Слот заполнен. Сначала снимите ожерелье");
                }
                            
            }
            else
            {
                Console.WriteLine("Не удалось экипировать. Это не ожерелье");
            }
        }


        public void GetWeaponPoints(Weapon weapon, Player player)
        {
            extraBaseDamage = weapon.BaseDamage;
            extraIntelligence = weapon.Intelligence;
            extraStrength = weapon.Strength;

            if (player is Mage)
            {
                Mage mage = (Mage)player;

                mage.BaseDamage += extraBaseDamage;
                mage.Intelligence += extraIntelligence;
            }
            else
            {
                Warrior warrior = (Warrior)player;

                warrior.BaseDamage += extraBaseDamage;
                warrior.Strength += extraStrength;
            }
        }

        public void GetArmorPoints(Armor armor, Player player)
        {
            extraDefence = armor.Defence;
            extraHealth = armor.Health;

            if (player is Mage)
            {
                Mage mage = (Mage)player;

                mage.Defence += extraDefence;
                mage.Health += extraHealth;
            }
            else
            {
                Warrior warrior = (Warrior)player;

                warrior.Defence += extraDefence;
                warrior.Health += extraHealth;
            }
        }

        public void GetRingsPoints(Ring ring, Player player)
        {
            extraMana = ring.Mana;
            extraRage = ring.Rage;

            if (player is Mage)
            {
                Mage mage = (Mage)player;

                mage.Mana += extraMana;
            }
            else
            {
                Warrior warrior = (Warrior)player;

                warrior.Rage += extraRage;
            }
        }

        public void GetNecklacePoints(Necklace necklace, Player player)
        {
            extraMana = necklace.Mana;
            extraRage = necklace.Rage;

            if (player is Mage)
            {
                Mage mage = (Mage)player;

                mage.Mana += extraMana;
            }
            else
            {
                Warrior warrior = (Warrior)player;

                warrior.Rage += extraRage;
            }
        }

        public void UnequipWeapon(Item item, Player player)
        {
            if (item is Weapon)
            {
                Weapon weapon = (Weapon)item;

                if (weaponSlot != null)
                {
                    if (weapon.IsMageWeapon && player is Mage)
                    {
                        weaponSlot = null;

                        Console.WriteLine($"Предмет {weapon.Name} успешно снят");

                        RemoveWeaponBonus(weapon, (Mage)player);
                    }
                    else if (weapon.IsWarriorWeapon && player is Warrior) 
                    {
                        weaponSlot = null;

                        Console.WriteLine($"Предмет {weapon.Name} успешно снят");

                        RemoveWeaponBonus(weapon, (Warrior)player);
                    }
                    else
                    {
                        Console.WriteLine("Невозможно снять выбранный предмет для данного персонажа");
                    }
                }
                else
                {
                    Console.WriteLine("Слот пуст. Нельзя ничего снять");
                }
            }
            else
            {
                Console.WriteLine("Невозможно снять предмет. Это не оружие");
            }
        }


        public void UnequipArmor(Item item, Player player)
        {
            if (item is Armor)
            {
                Armor armor = (Armor)item;

                if (armor.IsMageArmor && player is Mage)
                {
                    if (headArmorSlot != null && armor.OnHead && headArmorSlot.Name == armor.Name)
                    {
                        headArmorSlot = null;

                        Console.WriteLine($"Предмет {armor.Name} успешно снят");

                        RemoveArmorBonus(armor, (Mage)player);
                    }
                    else if (bodyArmorSlot != null && armor.OnBody && bodyArmorSlot.Name == armor.Name)
                    {
                        bodyArmorSlot = null;

                        Console.WriteLine($"Предмет {armor.Name} успешно снят");

                        RemoveArmorBonus(armor, (Mage)player);
                    }
                    else if (handsArmorSlot != null && armor.OnHands && handsArmorSlot.Name == armor.Name)
                    {
                        handsArmorSlot = null;

                        Console.WriteLine($"Предмет {armor.Name} успешно снят");

                        RemoveArmorBonus(armor, (Mage)player);
                    }
                    else if (legsArmorSlot != null && armor.OnLegs && legsArmorSlot.Name == armor.Name)
                    {
                        legsArmorSlot = null;

                        Console.WriteLine($"Предмет {armor.Name} успешно снят");

                        RemoveArmorBonus(armor, (Mage)player);
                    }
                    else if (bootsArmorSlot != null && armor.OnBoots && bootsArmorSlot.Name == armor.Name)
                    {
                        bootsArmorSlot = null;

                        Console.WriteLine($"Предмет {armor.Name} успешно снят");

                        RemoveArmorBonus(armor, (Mage)player);
                    }
                    else
                    {
                        Console.WriteLine("Слот пуст. Нельзя ничего снять");
                    }
                }
                else if (armor.IsWarriorArmor &&  player is Warrior)
                {
                    if (headArmorSlot != null && armor.OnHead && headArmorSlot.Name == armor.Name)
                    {
                        headArmorSlot = null;

                        Console.WriteLine($"Предмет {armor.Name} успешно снят");

                        RemoveArmorBonus(armor, (Warrior)player);
                    }
                    else if (bodyArmorSlot != null && armor.OnBody && bodyArmorSlot.Name == armor.Name)
                    {
                        bodyArmorSlot = null;

                        Console.WriteLine($"Предмет {armor.Name} успешно снят");

                        RemoveArmorBonus(armor, (Warrior)player);
                    }
                    else if (handsArmorSlot != null && armor.OnHands && handsArmorSlot.Name == armor.Name)
                    {
                        handsArmorSlot = null;

                        Console.WriteLine($"Предмет {armor.Name} успешно снят");

                        RemoveArmorBonus(armor, (Warrior)player);
                    }
                    else if (legsArmorSlot != null && armor.OnLegs && legsArmorSlot.Name == armor.Name)
                    {
                        legsArmorSlot = null;

                        Console.WriteLine($"Предмет {armor.Name} успешно снят");

                        RemoveArmorBonus(armor, (Warrior)player);
                    }
                    else if (bootsArmorSlot != null && armor.OnBoots && bootsArmorSlot.Name == armor.Name)
                    {
                        bootsArmorSlot = null;

                        Console.WriteLine($"Предмет {armor.Name} успешно снят");

                        RemoveArmorBonus(armor, (Warrior)player);
                    }
                    else
                    {
                        Console.WriteLine("Слот пуст. Нельзя ничего снять");
                    }
                }
                else
                {
                    Console.WriteLine("Невозможно снять выбранный предмет для данного персонажа");
                }
            }
            else
            {
                Console.WriteLine("Невозможно снять предмет. Это не броня");
            }
        }

        public void UnequipRing(Item item, Player player)
        {
            if (item is Ring)
            {
                Ring ring = (Ring)item;

                if (ringsSlot.Count > 0)
                {
                    if ((ring.IsMageRing && player is Mage) || (ring.IsWarriorRing && player is Warrior))
                    {
                        Ring ringToRemove = null;

                        foreach (Ring equippedRing in ringsSlot)
                        {
                            if (equippedRing.Name == ring.Name)
                            {
                                ringToRemove = equippedRing;
                                break;
                            }
                        }

                        if (ringToRemove != null)
                        {
                            ringsSlot.Remove(ringToRemove);

                            Console.WriteLine($"Предмет {ringToRemove.Name} успешно снят");

                            RemoveRingBonus(ringToRemove, player);
                        }
                        else
                        {
                            Console.WriteLine($"Такое кольцо не экипировано");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Невозможно снять выбранный предмет для данного персонажа");
                    }
                }
                else
                {
                    Console.WriteLine("Слоты пусты. Нельзя ничего снять");
                }

            }
            else
            {
                Console.WriteLine("Невозможно снять предмет. Это не кольцо");
            }
        }

        public void UnequipNecklace(Item item, Player player)
        {
            if (item is Necklace)
            {
                Necklace necklace = (Necklace)item;

                if (necklaceSlot != null)
                {
                    if (necklace.IsMageNecklace && player is Mage)
                    {
                        necklaceSlot = null;

                        Console.WriteLine($"Предмет {necklace.Name} успешно снят");

                        RemoveNecklaceBonus(necklace, (Mage)player);
                    }
                    else if (necklace.IsWarriorNecklace && player is Warrior)
                    {
                        necklaceSlot = null;

                        Console.WriteLine($"Предмет {necklace.Name} успешно снят");

                        RemoveNecklaceBonus(necklace, (Warrior)player);
                    }
                    else
                    {
                        Console.WriteLine("Невозможно снять выбранный предмет для данного персонажа");
                    }
                }
                else
                {
                    Console.WriteLine("Слот пуст. Нельзя ничего снять");
                }
            }
            else
            {
                Console.WriteLine("Невозможно снять предмет. Это не ожерелье");
            }
        }

        public void RemoveWeaponBonus(Weapon weapon, Player player)
        {
            extraBaseDamage = weapon.BaseDamage;
            extraIntelligence = weapon.Intelligence;
            extraStrength = weapon.Strength;

            if (player is Mage)
            {
                Mage mage = (Mage)player;

                mage.BaseDamage -= extraBaseDamage;
                mage.Intelligence -= extraIntelligence;
            }
            else
            {
                Warrior warrior = (Warrior)player;

                warrior.BaseDamage -= extraBaseDamage;
                warrior.Strength -= extraStrength;
            }
        }

        public void RemoveArmorBonus(Armor armor, Player player)
        {
            extraDefence = armor.Defence;
            extraHealth = armor.Health;

            if (player is Mage)
            {
                Mage mage = (Mage)player;

                mage.Defence -= extraDefence;
                mage.Health -= extraHealth;
            }
            else
            {
                Warrior warrior = (Warrior)player;

                warrior.Defence -= extraDefence;
                warrior.Health -= extraHealth;
            }
        }

        public void RemoveRingBonus(Ring ring, Player player)
        {
            extraMana = ring.Mana;
            extraRage = ring.Rage;

            if (player is Mage)
            {
                Mage mage = (Mage)player;

                mage.Mana -= extraMana;
            }
            else
            {
                Warrior warrior = (Warrior)player;

                warrior.Rage -= extraRage;
            }
        }

        public void RemoveNecklaceBonus(Necklace necklace, Player player)
        {
            extraMana = necklace.Mana;
            extraRage = necklace.Rage;

            if (player is Mage)
            {
                Mage mage = (Mage)player;

                mage.Mana -= extraMana;
            }
            else
            {
                Warrior warrior = (Warrior)player;

                warrior.Rage -= extraRage;
            }
        }
    }
}
