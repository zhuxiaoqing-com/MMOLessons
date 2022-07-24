using ET;
namespace ET
{
	public static partial class OuterOpcode
	{
		 public const ushort LoginGate_C2G = 10001;
		 public const ushort LoginGate_G2C = 10002;
		 public const ushort Login_C2R = 10003;
		 public const ushort Login_R2C = 10004;
		 public const ushort Logout_C2G = 10005;
		 public const ushort KickOutPlayer_R2C = 10006;
		 public const ushort Register_C2R = 10007;
		 public const ushort Register_R2C = 10008;
		 public const ushort EnterMap_C2G = 10009;
		 public const ushort EnterMap_G2C = 10010;
		 public const ushort Actor_TransferRequest_C2M = 10011;
		 public const ushort Actor_TransferResponse_M2C = 10012;
		 public const ushort C2M_Ping = 10013;
		 public const ushort M2C_Ping = 10014;
		 public const ushort C2M_TestRequest = 10015;
		 public const ushort M2C_TestResponse = 10016;
		 public const ushort Actor_TransferRequest = 10017;
		 public const ushort Actor_TransferResponse = 10018;
		 public const ushort C2G_EnterMap = 10019;
		 public const ushort G2C_EnterMap = 10020;
		 public const ushort MoveInfo = 10021;
		 public const ushort UnitInfo = 10022;
		 public const ushort M2C_CreateUnits = 10023;
		 public const ushort M2C_CreateMyUnit = 10024;
		 public const ushort M2C_StartSceneChange = 10025;
		 public const ushort M2C_RemoveUnits = 10026;
		 public const ushort C2M_PathfindingResult = 10027;
		 public const ushort C2M_Stop = 10028;
		 public const ushort M2C_PathfindingResult = 10029;
		 public const ushort M2C_Stop = 10030;
		 public const ushort C2G_Ping = 10031;
		 public const ushort G2C_Ping = 10032;
		 public const ushort G2C_Test = 10033;
		 public const ushort C2M_Reload = 10034;
		 public const ushort M2C_Reload = 10035;
		 public const ushort C2R_Login = 10036;
		 public const ushort R2C_Login = 10037;
		 public const ushort C2G_LoginGate = 10038;
		 public const ushort G2C_LoginGate = 10039;
		 public const ushort G2C_TestHotfixMessage = 10040;
		 public const ushort C2M_TestRobotCase = 10041;
		 public const ushort M2C_TestRobotCase = 10042;
		 public const ushort C2M_TransferMap = 10043;
		 public const ushort M2C_TransferMap = 10044;
	}
}
