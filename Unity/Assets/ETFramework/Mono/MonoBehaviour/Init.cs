using System.Threading;
using UnityEngine;

namespace ET
{
	// 1 mono模式 2 ILRuntime模式 3 mono热重载模式
	public enum CodeMode
	{
		Mono = 1,
		ILRuntime = 2,
		Reload = 3,
	}
	
	public class Init: MonoBehaviour
	{
		public CodeMode CodeMode = CodeMode.Mono;

		/// <summary>
        /// 来自Xenko的固定时间间隔刷新器
        /// </summary>
        private FixedUpdate m_FixedUpdate;
		
		private void Awake()
		{
#if ENABLE_IL2CPP
			this.CodeMode = CodeMode.ILRuntime;
#endif
			
			System.AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
			{
				Log.Error(e.ExceptionObject.ToString());
			};
			
			SynchronizationContext.SetSynchronizationContext(ThreadSynchronizationContext.Instance);
			
			DontDestroyOnLoad(gameObject);

			ETTask.ExceptionHandler += Log.Error;

			Log.ILog = new UnityLogger();

			Options.Instance = new Options();

			CodeLoader.Instance.CodeMode = this.CodeMode;
			CodeLoader.Instance.Awake();

			// 注册FixedUpdate，注意必须是在这实例化，否则会因为初始化时间与下一个Tick时间间隔过长而产生追帧操作，造成大量的重复执行后果
            m_FixedUpdate = new FixedUpdate(){UpdateCallback = CodeLoader.Instance.FixedUpdate};
		}

		private void Start()
		{
			CodeLoader.Instance.Start();
		}

		private void Update()
		{
			CodeLoader.Instance.Update();
			//让Update去驱动固定间隔定时器(FxiedUpdate)，更加准确
            m_FixedUpdate?.Tick();
		}

		private void LateUpdate()
		{
			CodeLoader.Instance.LateUpdate();
		}

		private void OnApplicationQuit()
		{
			CodeLoader.Instance.OnApplicationQuit();
			CodeLoader.Instance.Dispose();
		}
	}
}