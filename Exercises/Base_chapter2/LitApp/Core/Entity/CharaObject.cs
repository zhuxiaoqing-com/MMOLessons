using System.Collections.Generic;
using System;
namespace Core{
    
    public abstract class Monster
    {
        public static List<Monster> list = new List<Monster>();
        
        public Monster()
        {
            list.Add(this);

            Console.WriteLine("M:增加一个monster.....");
            Console.WriteLine($"M:.....怪物数{list.Count}");
        }
        public abstract void Atk();
    }
    

    public class Boss : Monster
    {
        // 通过new关键字，子类也可以有与父类同名的静态成员
        public new static List<Monster> list = new List<Monster>();
        public Boss()
        {
            list.Add(this);
            Console.WriteLine("B:增加一个boss.....");
            Console.WriteLine($"B:.....boss数{list.Count}");
        }
        public override void Atk()
        {
            Console.WriteLine("Boss攻击");
        }
    }
    public class Elite : Monster
    {
        public new static List<Monster> list = new List<Monster>();
        public Elite()
        {
            list.Add(this);
            Console.WriteLine("E:增加一个elite.....");
            Console.WriteLine($"E:.....精英数{list.Count}");
        }
        public override void Atk()
        {
            Console.WriteLine("精英攻击");
        }
    }
}