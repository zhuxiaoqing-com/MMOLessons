using System.Collections.Generic;
using ET;
namespace MMOGame
{
	public static class RealmGateAddressHelper
	{
		// 获取此区随机网关,只可在realm分配网关时使用
		// 其它情况只可根据网关名,或User.GateApp信息获取网关Scene
		public static StartSceneConfig GetGate(int zone)
		{
			List<StartSceneConfig> zoneGates = StartSceneConfigCategory.Instance.Gates[zone];
			
			int n = RandomHelper.RandomNumber(0, zoneGates.Count);

			return zoneGates[n];
		}

		// 获取此区指定编号网关

		public static StartSceneConfig GetGate(int zone,int gateId)
		{
			List<StartSceneConfig> zoneGates = StartSceneConfigCategory.Instance.Gates[zone];
			return zoneGates[gateId];
		}
		
		public static StartSceneConfig GetGate(int zone, string gateName)
		{
			List<StartSceneConfig> zoneGates = StartSceneConfigCategory.Instance.Gates[zone];
			return zoneGates.Find(a => a.Name == gateName);
		}

		// 获取此区随机realm
		public static StartSceneConfig GetRealm(int zone)
		{
			List<StartSceneConfig> zoneRealms = StartSceneConfigCategory.Instance.Realms[zone];
			
			int n = RandomHelper.RandomNumber(0, zoneRealms.Count);

			return zoneRealms[0];
		}

		// 获取此区指定编号realm

		public static StartSceneConfig GetRealm(int zone,int reamlId)
		{
			List<StartSceneConfig> zoneRealms = StartSceneConfigCategory.Instance.Realms[zone];
			return zoneRealms[reamlId];
		}
		
	}
}
