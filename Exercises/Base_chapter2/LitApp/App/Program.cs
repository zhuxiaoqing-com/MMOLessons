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


                // 练习2 理解继承,理解实例成员与静态成员
                // 静态成员，不随对象实例化而创建，在对象类加载时就产生了
                // 子类= 父子成员 + 父子静态成员
                Boss b1 = new Boss();
                Elite e1 = new Elite();
                Elite e2 = new Elite();

                foreach (var item in Monster.list)
                {
                    item.Atk();
                }
                // 子父类构造方法都会执行
                foreach (var item in Elite.list)
                {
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
