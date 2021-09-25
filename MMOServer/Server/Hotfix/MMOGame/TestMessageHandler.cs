using System;
using System.IO;
using System.Collections.Generic;
using ProtoBuf;
using ET;
namespace MMOGame
{
	public enum PType{
		MOBILE,HOME,WORK
	}

	// 用来测试消息包含复杂类型，是否产生gc
	[MessageHandler]
	public class TestMessageHandler : AMRpcHandler<TestMessage_C2S, TestMessage_S2C>
	{
		protected override async ETTask Run(Session session, TestMessage_C2S request, TestMessage_S2C response, Action reply)
		{
			response.Message = "Hello, the message is back to you...";

			byte route = request.Route[0];                                      // netbuf bytes(byte[]) -> C# byte
			Log.Info(route.ToString());

			PhoneNumber[] phones =  request.Phones.ToArray();                   // netbuf repeated(List<T>) -> C# array 
			foreach(PhoneNumber phone in phones){
				PType pType = (PType)phone.Type;                                // enum类型强转
				Log.Info(pType.ToString());
			} 
			Dictionary<string, string> attributes = new Dictionary<string, string>();
			attributes =  new Dictionary<string, string>(request.Attributes);   // netbuf map(IDictionary) -> C# Dictionary
			Log.Info(attributes["created_by"]);
			Log.Info(attributes["last_sended"]);
			
			reply();
			await ETTask.CompletedTask;
		}
	}
}