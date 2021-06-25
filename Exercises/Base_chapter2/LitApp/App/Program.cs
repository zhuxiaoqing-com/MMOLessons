using System;
using System.Threading;
using CommandLine;
using Core;

namespace App
{
    class Program
    {
        static void Main(string[] args)
        {
            try{
                Parser.Default.ParseArguments<Options>(args).WithParsed(Start);

                // 扫描Core程序集
                // EventSystem.instance.Add(typeof(GameCore).Assembly);

                //加载hotfix程序集
                EventSystem.instance.Add(DllHelper.GetHotfixAssembly());

                MMOComponent mmoCom = new MMOComponent();
                EventSystem.instance.Start(mmoCom);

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
