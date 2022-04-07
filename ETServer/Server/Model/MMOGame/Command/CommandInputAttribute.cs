using System;
using ET;
namespace MMOGame
{
    public class CommandInputAttribute : BaseAttribute
    {
        public Type Type;
        public CommandInputAttribute(Type type)
        {
            this.Type = type;
        }
    }
}