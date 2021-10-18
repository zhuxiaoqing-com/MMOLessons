using ET;
namespace ET
{
	public static partial class InnerOpcode
	{
		 public const ushort EnterMapSucess_M2G = 5001;
		 public const ushort GetLoginKey_R2G = 5002;
		 public const ushort GetLoginKey_G2R = 5003;
		 public const ushort PlayerOnline_G2R = 5004;
		 public const ushort PlayerOffline_G2R = 5005;
		 public const ushort KickOutPlayer_R2G = 5006;
		 public const ushort KickOutPlayer_G2R = 5007;
		 public const ushort CreateUnit_G2M = 5008;
		 public const ushort CreateUnit_M2G = 5009;
		 public const ushort M2M_TrasferUnitRequest = 5010;
		 public const ushort M2M_TrasferUnitResponse = 5011;
		 public const ushort M2A_Reload = 5012;
		 public const ushort A2M_Reload = 5013;
		 public const ushort G2G_LockRequest = 5014;
		 public const ushort G2G_LockResponse = 5015;
		 public const ushort G2G_LockReleaseRequest = 5016;
		 public const ushort G2G_LockReleaseResponse = 5017;
		 public const ushort ObjectAddRequest = 5018;
		 public const ushort ObjectAddResponse = 5019;
		 public const ushort ObjectLockRequest = 5020;
		 public const ushort ObjectLockResponse = 5021;
		 public const ushort ObjectUnLockRequest = 5022;
		 public const ushort ObjectUnLockResponse = 5023;
		 public const ushort ObjectRemoveRequest = 5024;
		 public const ushort ObjectRemoveResponse = 5025;
		 public const ushort ObjectGetRequest = 5026;
		 public const ushort ObjectGetResponse = 5027;
		 public const ushort R2G_GetLoginKey = 5028;
		 public const ushort G2R_GetLoginKey = 5029;
		 public const ushort G2M_CreateUnit = 5030;
		 public const ushort M2G_CreateUnit = 5031;
		 public const ushort G2M_SessionDisconnect = 5032;
	}
}
