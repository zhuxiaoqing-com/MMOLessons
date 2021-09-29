using ET;
namespace ET
{
	public static partial class TestOpcode
	{
		 public const ushort TestMessage_C2S = 2001;
		 public const ushort TestMessage_S2C = 2002;
		 public const ushort PhoneNumber = 2003;
		 public const ushort TestGetCharacter_C2G = 2004;
		 public const ushort TestCharacter_G2C = 2005;
		 public const ushort Login_C2R = 2006;
		 public const ushort Login_R2C = 2007;
		 public const ushort GetLoginKey_R2G = 2008;
		 public const ushort GetLoginKey_G2R = 2009;
		 public const ushort EnterMap_C2G = 2010;
		 public const ushort EnterMap_G2C = 2011;
		 public const ushort CreateUnit_G2M = 2012;
		 public const ushort CreateUnit_M2G = 2013;
		 public const ushort Actor_TransferRequest_C2M = 2014;
		 public const ushort Actor_TransferResponse_M2C = 2015;
		 public const ushort TrasferUnitRequest_M2M = 2016;
		 public const ushort TrasferUnitResponse_M2M = 2017;
		 public const ushort CharacterInfo = 2018;
		 public const ushort EquipInfo = 2019;
	}
}
