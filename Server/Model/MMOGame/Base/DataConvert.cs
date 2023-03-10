using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

using ET;
namespace MMOGame
{
    public static class DataConvert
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

        public static SpriteInfo ToRoleInfo(this RoleBase role)
        {
            return new SpriteInfo()
            {
                Class = role.Class,
                Name = role.Name,
                Type = role.type,
                Position = role.Position.ToV3Info(),
                Rotation = role.Rotation.ToYF(),
                MapId = role.mapId,
                TaskId = role.taskId,
                PickingsId = role.pickingsId,
                NetId =  (int)role.netId
            };
        }

        public static Quaternion ToYQ(this float rotation)
        {
            return Quaternion.Euler(new Vector3(0,rotation,0));
        }

        public static float ToYF(this Quaternion rotation)
        {
            return Quaternion.QuaternionToEuler(rotation).y;
        }

        public static RoleBase ToRole(this SpriteInfo info)
        {
            return new RoleBase()
            {
                Class = info.Class,
                Name = info.Name,
                type = info.Type,
                Position = info.Position.ToV3(),
                Rotation = info.Rotation.ToYQ(),
                mapId = info.MapId,
                taskId = info.TaskId,
                pickingsId = info.PickingsId,
                netId = (uint)info.NetId
            };
        }
    }
}
