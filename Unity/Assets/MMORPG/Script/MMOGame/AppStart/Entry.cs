using System;
using System.IO;
using System.Linq;
using System.Reflection;
using ET;
using EventType = ET.EventType;

// Entry 对象决定ET程序前端的生命周期调用和需要加载哪些程序集
namespace MMOGame
{
	public interface IEntry
	{
		void Start();
		void Update();
		void LateUpdate();
		void OnApplicationQuit();
	}
	public class Entry : IEntry
	{
		public void Start()
		{
			try
			{
				string CurrentAssembly = Path.GetFileName(Assembly.GetExecutingAssembly().Location);
				// 这个入口对象,需要加载哪些程序集
				string[] assemblyNames = { 
					"ET.Model.Core.dll", "ET.Model.Client.dll", CurrentAssembly,
					// more assembly...
				};
				
				foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
				{
					string assemblyName = $"{assembly.GetName().Name}.dll";
					
					if (!assemblyNames.Contains(assemblyName))
					{
						continue;
					}
					// Log.Info($"{assembly.GetName().Name}");
					Game.EventSystem.Add(assembly);
				}
				
				ProtobufHelper.Init();
				
				Game.Options = new Options();
				
				StartApp().Coroutine();
			}
			catch (Exception e)
			{
				Log.Error(e);
			}
		}
		private async ETVoid StartApp(){
			await Game.EventSystem.Publish(new EventType.AppStart());
		}

		public void Update()
		{
			ThreadSynchronizationContext.Instance.Update();
			Game.EventSystem.Update();
		}

		public void LateUpdate()
		{
			Game.EventSystem.LateUpdate();
		}

		public void OnApplicationQuit()
		{
			Game.Close();
		}
	}
}