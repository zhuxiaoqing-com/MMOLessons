using ET;
namespace ET
{
	public static partial class OuterOpcode
	{
		 public const ushort TestMessage_C2R = 101;
		 public const ushort TestMessage_R2C = 102;
		 public const ushort C2M_TestRequest = 103;
		 public const ushort M2C_TestResponse = 104;
		 public const ushort Actor_TransferRequest = 105;
		 public const ushort Actor_TransferResponse = 106;
		 public const ushort C2G_EnterMap = 107;
		 public const ushort G2C_EnterMap = 108;
		 public const ushort UnitInfo = 109;
		 public const ushort M2C_CreateUnits = 110;
		 public const ushort C2M_PathfindingResult = 111;
		 public const ushort C2M_Stop = 112;
		 public const ushort M2C_PathfindingResult = 113;
		 public const ushort M2C_Stop = 114;
		 public const ushort C2G_Ping = 115;
		 public const ushort G2C_Ping = 116;
		 public const ushort G2C_Test = 117;
		 public const ushort C2M_Reload = 118;
		 public const ushort M2C_Reload = 119;
		 public const ushort C2R_Login = 120;
		 public const ushort R2C_Login = 121;
		 public const ushort C2G_LoginGate = 122;
		 public const ushort G2C_LoginGate = 123;
		 public const ushort G2C_TestHotfixMessage = 124;
		 public const ushort C2M_TestRobotCase = 125;
		 public const ushort M2C_TestRobotCase = 126;
	}
}
