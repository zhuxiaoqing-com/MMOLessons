using ET;
namespace ET
{
	public static partial class InnerOpcode
	{
		 public const ushort EnterMapSucess_M2G = 20001;
		 public const ushort GetLoginKey_R2G = 20002;
		 public const ushort GetLoginKey_G2R = 20003;
		 public const ushort PlayerOnline_G2R = 20004;
		 public const ushort PlayerOffline_G2R = 20005;
		 public const ushort KickOutPlayer_R2G = 20006;
		 public const ushort KickOutPlayer_G2R = 20007;
		 public const ushort CreateUnit_G2M = 20008;
		 public const ushort CreateUnit_M2G = 20009;
		 public const ushort TrasferUnitRequest_M2M = 20010;
		 public const ushort TrasferUnitResponse_M2M = 20011;
		 public const ushort ObjectQueryRequest = 20012;
		 public const ushort M2A_Reload = 20013;
		 public const ushort A2M_Reload = 20014;
		 public const ushort G2G_LockRequest = 20015;
		 public const ushort G2G_LockResponse = 20016;
		 public const ushort G2G_LockReleaseRequest = 20017;
		 public const ushort G2G_LockReleaseResponse = 20018;
		 public const ushort ObjectAddRequest = 20019;
		 public const ushort ObjectAddResponse = 20020;
		 public const ushort ObjectLockRequest = 20021;
		 public const ushort ObjectLockResponse = 20022;
		 public const ushort ObjectUnLockRequest = 20023;
		 public const ushort ObjectUnLockResponse = 20024;
		 public const ushort ObjectRemoveRequest = 20025;
		 public const ushort ObjectRemoveResponse = 20026;
		 public const ushort ObjectGetRequest = 20027;
		 public const ushort ObjectGetResponse = 20028;
		 public const ushort R2G_GetLoginKey = 20029;
		 public const ushort G2R_GetLoginKey = 20030;
		 public const ushort M2M_UnitTransferResponse = 20031;
		 public const ushort G2M_SessionDisconnect = 20032;
	}
}
