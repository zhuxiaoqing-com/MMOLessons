using System;
using System.Threading;
using CommandLine;
using Core;
using System.Collections.Generic;
namespace App
{
    class Program
    {
        static void Main(string[] args)
        {
            try{
                Parser.Default.ParseArguments<Options>(args).WithParsed(Start);

                // 扫描引用程序集Core程序集
                EventSystem.instance.Add(typeof(GameCore).Assembly);

                // 加载hotfix程序集并扫描加载程序集
                EventSystem.instance.Add(DllHelper.GetHotfixAssembly());

                // 执行创建MMOComponent的实例时，会把所在程序集或引用或加载程序集中的，他的扩展方法聚合一起实例化
                MMOComponent mmoCom = new MMOComponent();
                EventSystem.instance.Start(mmoCom);


                // 理解继承,理解实例成员与静态成员
                // 继承的静态成员，在对象实例化前就产生了，是同指针调用，所以不实例化也能调用
                // 继承的实例成员，是复制了父类成员,实例化后产生
                Boss b1 = new Boss();
                Elite e1 = new Elite();
                People p1 = new People();

                foreach (var item in People.entities)
                {
                    item.Atk();
                }
                foreach (var item in Monster.entities)
                {
                    item.Atk();
                }
                // 所有子类都执行了父类构造方法（复制了父类成员方法：特殊成员）
                // 思考：对变量用GetType，对类型用typeof
                foreach (var item in Entity.entities)
                {
                    Console.WriteLine(item.GetType());
                    item.Atk();
                }
                

                // 进程长驻
                while (true)
				{
					try
					{
						Thread.Sleep(1);
						// ...
					}
					catch (Exception e)
					{
						Console.WriteLine(e);
					}
				}
            }catch(Exception e){
                Console.WriteLine(e);
            }
            
        }

        private static void Start(Options option) {
            Console.WriteLine($"Hello! Start LitApp........................AppId:{option.AppId} ");
            Console.WriteLine($"config in........................{option.Config} ");
        }
    }
}
