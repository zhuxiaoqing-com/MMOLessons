using System;
using System.IO;
using System.Collections.Generic;
using ProtoBuf;

namespace ET
{
	[MessageHandler]
	public class C2R_TestMessageHandler : AMRpcHandler<TestMessage_C2R, TestMessage_R2C>
	{
		protected override async ETTask Run(Session session, TestMessage_C2R request, TestMessage_R2C response, Action reply)
		{
			response.Message = "你好客户端，收到你的消息，Good Luck...";
			reply();
			await ETTask.CompletedTask;
		}
	}
}
