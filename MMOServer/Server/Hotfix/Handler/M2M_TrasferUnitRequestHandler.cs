using System;
using ET;
namespace MMOGame
{
	[ActorMessageHandler]
	public class M2M_TrasferUnitRequestHandler : AMActorRpcHandler<Scene, TrasferUnitRequest_M2M, TrasferUnitResponse_M2M>
	{
		protected override async ETTask Run(Scene scene, TrasferUnitRequest_M2M request, TrasferUnitResponse_M2M response, Action reply)
		{
			Unit unit = request.Unit;
			// 将unit加入事件系统
			Log.Debug(MongoHelper.ToJson(request.Unit));
			// 这里不需要注册location，因为unlock会更新位置
			unit.AddComponent<MailBoxComponent>();
			scene.GetComponent<UnitComponent>().Add(unit);
			response.InstanceId = unit.InstanceId;
			reply();
			await ETTask.CompletedTask;
		}
	}
}