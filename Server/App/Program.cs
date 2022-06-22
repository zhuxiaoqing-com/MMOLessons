using System;
using System.Collections.Generic;
using System.Threading;
using CommandLine;
using NLog;

namespace ET
{
	internal static class Program
	{
		private static FixedUpdate m_FixedUpdate;

		private static void Main(string[] args)
		{
			AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
			{
				Log.Error(e.ExceptionObject.ToString());
			};
			
			ETTask.ExceptionHandler += Log.Error;

			// 异步方法全部会回掉到主线程
			SynchronizationContext.SetSynchronizationContext(ThreadSynchronizationContext.Instance);
			
			try
			{		
				Dictionary<string, Type> types = AssemblyHelper.GetAssemblyTypes(
					typeof (Game).Assembly, typeof(Unit).Assembly, DllHelper.GetHotfixAssembly());
				Game.EventSystem.Add(types);
				
				ProtobufHelper.Init();
				MongoRegister.Init();
				
				// 命令行参数
				Options options = null;
				Parser.Default.ParseArguments<Options>(args)
						.WithNotParsed(error => throw new Exception($"命令行格式错误!"))
						.WithParsed(o => { options = o; });

				Options.Instance = options;

				Log.ILog = new NLogger(Game.Options.AppType.ToString());
				LogManager.Configuration.Variables["appIdFormat"] = $"{Game.Options.Process:000000}";
				
				Log.Info($"server start........................ {Game.Scene.Id}");

				// 注册FixedUpdate，注意必须是在这实例化，否则会因为初始化时间与下一个Tick时间间隔过长而产生追帧操作，造成大量的重复执行后果
                m_FixedUpdate = new FixedUpdate() {UpdateCallback = Game.FixedUpdate};

				Game.EventSystem.Publish(new EventType.AppStart());
				
				while (true)
				{
					try
					{
						Thread.Sleep(1);
						m_FixedUpdate.Tick();
						Game.Update();
						Game.LateUpdate();
						Game.FrameFinish();
					}
					catch (Exception e)
					{
						Log.Error(e);
					}
				}
			}
			catch (Exception e)
			{
				Log.Error(e);
			}
		}
	}
}
