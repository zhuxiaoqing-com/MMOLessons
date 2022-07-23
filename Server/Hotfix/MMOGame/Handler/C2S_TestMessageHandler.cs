using System;
using System.IO;
using System.Collections.Generic;
using ProtoBuf;

namespace ET
{
	[MessageHandler]
	public class C2S_TestMessageHandler : AMRpcHandler<TestMessage_C2S, TestMessage_S2C>
	{
		protected override async ETTask Run(Session session, TestMessage_C2S request, TestMessage_S2C response, Action reply)
		{
			response.Message = "你好客户端，C2S_TestMessage，Good Luck...";
			reply();
			await ETTask.CompletedTask;
		}
	}
}
