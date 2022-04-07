using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using ET;
namespace MMOGame
{
    public class CommandSimulaterComponent : Component,ILoad
    {
        public Dictionary<Type, ICommandSimulater> commandSimulaters; //存储所有的Command模拟器
    }
}
