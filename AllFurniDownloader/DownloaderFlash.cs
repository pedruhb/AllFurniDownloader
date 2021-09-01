
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ClothesUpdater
{
	class DownloaderFlash
	{
		public static Form1 _main;
		public DownloaderFlash(Form1 main)
		{
			_main = main;
		}

		public static string furnidata_xml, swf_url, icon_url;

		public static async void startDownloader(string furnidata_url, string swf_urll, string icon_urll)
		{
			swf_url = swf_urll;
			icon_url = icon_urll;

			_main.SendLog("Starting Download...");

			if (!Directory.Exists("downloads"))
			{
				_main.SendLog("Creating \"downloads\" folder...");
				Directory.CreateDirectory("downloads");
			}

			if (!Directory.Exists("downloads/swf/"))
			{
				_main.SendLog("Creating \"swf\" folder...");
				Directory.CreateDirectory("downloads/swf/");
			}

			if (!Directory.Exists("downloads/icons/"))
			{
				_main.SendLog("Creating \"icons\" folder...");
				Directory.CreateDirectory("downloads/icons/");
			}

			try
			{
				using (var client = new WebClient())
				{
					_main.SendLog("Downloading \"furnidata.xml\"...");
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					furnidata_xml = await client.DownloadStringTaskAsync(furnidata_url);
					File.WriteAllTextAsync("downloads/furnidata.xml", furnidata_xml);
				}
			}
			catch {
				_main.SendLog("Error on \"furnidata.xml\" download!");
				return;
			}

			_main.SendLog("Parsing XML...");

			Regex rgx = new Regex("<furnitype id=\"(.+)\" classname=\"(.+)\">");
			int counter = 0;
			foreach (Match match in rgx.Matches(furnidata_xml))
			{

				if (File.Exists($"downloads/icons/{match.Groups[2].Value}_icon.png")) continue;

				counter++;

				Task taskSwf = new Task(() => downloadSwfFile(match.Groups[2].Value));
				taskSwf.Start();

				Task taskIcon = new Task(() => downloadIconFile(match.Groups[2].Value));
				taskIcon.Start();

			}

			_main.SendLog($"Download finished! {counter} files downloaded.");
			_main.EnableButtons();

		}

		public static void downloadSwfFile(string classname)
		{
			using (var client = new WebClient())
			{
				try
				{
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					_main.SendLog($"Downloading {classname.Split("*")[0]}.swf");
					client.DownloadFile(swf_url.Replace("%class%", classname.Split("*")[0]), $"downloads/swf/{classname.Split("*")[0]}.swf");
				}
				catch
				{
					_main.SendLog($"Erro downloading file {classname.Split("*")[0]}.swf");
				}
			}
		}

		public static void  downloadIconFile(string classname)
		{
			using (var client = new WebClient())
			{
				try
				{
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					_main.SendLog($"Downloading {classname.Replace("*", "_")}_icon.png");
					client.DownloadFile(icon_url.Replace("%class%", classname.Replace("*", "_")), $"downloads/icons/{classname.Replace("*", "_")}_icon.png");
				}
				catch
				{
					_main.SendLog($"Erro downloading file {classname.Replace("*", "_")}_icon.png");
				}
			}
		}
	}

}