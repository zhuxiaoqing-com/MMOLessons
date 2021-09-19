using System;
using System.Reflection;
using System.Threading;
using UnityEngine;
using ET;
// Init对象是Mono脚本，用于挂到游戏的Global物体上
namespace MMOGame
{
	public class Init : MonoBehaviour
	{
		private IEntry entry;

		private void Awake()
		{
			SynchronizationContext.SetSynchronizationContext(ThreadSynchronizationContext.Instance);
			Time.fixedDeltaTime = 1f / 60;
			
			DontDestroyOnLoad(gameObject);
			
			// 获取指定程序集中的入口
			// Assembly netAssembly = NetMgr.GetEntry("XXX.dll");
			// Type initType = netAssembly.GetType("XXX.Entry");
			// this.entry = Activator.CreateInstance(initType) as IEntry;

			// 本程序集中的入口
			this.entry = new Entry();
		}
		public void Start()
        {
			this.entry.Start();
        }

		private void Update()
		{
			this.entry.Update();
		}

		private void LateUpdate()
		{
			this.entry.LateUpdate();
		}

		private void OnApplicationQuit()
		{
			this.entry.OnApplicationQuit();
		}
	}
}