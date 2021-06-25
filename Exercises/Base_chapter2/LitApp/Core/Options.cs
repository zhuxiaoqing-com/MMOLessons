using CommandLine;

namespace Core
{
    public class Options
	{
		[Option('i', "appId", Required = false, Default = 1, HelpText = "区分进程")]
		public int AppId { get; set; }

		[Option('c',"config", Required = false, Default = "../Config/StartConfig/LocalAllServer.txt")]
		public string Config { get; set; }
	}
}
