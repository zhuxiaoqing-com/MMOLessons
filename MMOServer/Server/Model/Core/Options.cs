
#if SERVER
using CommandLine;
#endif
using System;
using System.Collections.Generic;

namespace ET
{
    public enum AppType
    {
        Server,
        Robot,
        Watcher, // 每台物理机一个守护进程，用来启动该物理机上的所有进程
        GameTool,
    }
    
    public class Options
    {
#if SERVER
        [Option("AppType", Required = false, Default = AppType.Server, HelpText = "serverType enum")]
#endif
        public AppType AppType { get; set; }
#if SERVER
        [Option("Process", Required = false, Default = 1)]
#endif
        public int Process { get; set; } = 1;
#if SERVER        
        [Option("Develop", Required = false, Default = 0, HelpText = "develop mode, 0正式 1开发 2压测")]
#endif
        public int Develop { get; set; } = 0;
#if SERVER
        [Option("LogLevel", Required = false, Default = 2)]
#endif
        public int LogLevel { get; set; } = 2;
#if SERVER        
        [Option("Console", Required = false, Default = 0)]
#endif
        public int Console { get; set; } = 0;
        
        // 进程启动是否创建该进程的scenes
#if SERVER
        [Option("CreateScenes", Required = false, Default = 1)]
#endif
        public int CreateScenes { get; set; } = 1;

    }
}