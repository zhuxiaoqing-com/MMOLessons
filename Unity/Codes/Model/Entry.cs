using System;

namespace ET
{
	public static class Entry
	{
		public static void Awake() {
			CodeLoader.Instance.Update += Game.Update;
			CodeLoader.Instance.FixedUpdate += Game.FixedUpdate;
			CodeLoader.Instance.LateUpdate += Game.LateUpdate;
			CodeLoader.Instance.OnApplicationQuit += Game.Close;
		}
		public static void Start()
		{
			try
			{
				Game.EventSystem.Add(CodeLoader.Instance.GetTypes());

				ProtobufHelper.Init();

				Game.EventSystem.Publish(new EventType.AppStart());
			}
			catch (Exception e)
			{
				Log.Error(e);
			}
		}
	}
}