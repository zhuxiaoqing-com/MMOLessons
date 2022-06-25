using ProtoBuf;
using UnityEngine;
namespace ET
{
    [ProtoContract]
    public class Vector3Info: System.Object
	{
        [ProtoMember(1)]
		public float X { get; set; }
        [ProtoMember(2)]
		public float Y { get; set; }
        [ProtoMember(3)]
		public float Z { get; set; }

	}
    
    public static class NetworkDataConvert
{
        public static Vector3Info ToV3Info(this Vector3 vector3)
        {
            return new Vector3Info()
            {
                X = vector3.x,
                Y = vector3.y,
                Z = vector3.z
            };
        }
        public static Vector3 ToV3(this Vector3Info vector3)
        {
            return new Vector3()
            {
                x = vector3.X,
                y = vector3.Y,
                z = vector3.Z
            };
        }
    }
}