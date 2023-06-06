
using Newtonsoft.Json.Linq;
using System;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace ClothesUpdater
{
	class DownloaderNitro
	{
		public static Form1 _main;
		public DownloaderNitro(Form1 main)
		{
			_main = main;
		}

		public static string configuration, furnituredata, furniUrl, iconUrl;

		public static async void startDownloader(string configurationUrl)
		{

			_main.SendLog("Starting Download...");
			
			if (!Directory.Exists("downloads"))
			{
				_main.SendLog("Creating \"downloads\" folder...");
				Directory.CreateDirectory("downloads");
			}

			if (!Directory.Exists("downloads/nitro/"))
			{
				_main.SendLog("Creating \"nitro\" folder...");
				Directory.CreateDirectory("downloads/nitro/");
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
					_main.SendLog("Downloading \"configuration.json\"...");
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					configuration = await client.DownloadStringTaskAsync(configurationUrl);
				}
			}
			catch
			{
				_main.SendLog("Error on \"configuration.json\" download!");
				return;
			}

			
			_main.SendLog("Parsing configuration.json...");
			dynamic configurationParsed = JObject.Parse(configuration);
			string assetUrl = Convert.ToString(configurationParsed["asset.url"]);
			string gamedataUrl = Convert.ToString(configurationParsed["gamedata.url"]).Replace("${asset.url}", assetUrl);
			furniUrl = Convert.ToString(configurationParsed["furni.asset.url"]).Replace("${asset.url}", assetUrl);
			string furnidataUrl = Convert.ToString(configurationParsed["furnidata.url"]).Replace("${gamedata.url}", gamedataUrl);
			iconUrl = Convert.ToString(configurationParsed["furni.asset.icon.url"]).Replace("${asset.url}", assetUrl);

			if (furnidataUrl.StartsWith("//"))
				furnidataUrl = "http:"+furnidataUrl;

            try
			{
				using (var client = new WebClient())
				{
					_main.SendLog("Downloading FurnitureData.json from "+ furnidataUrl + "...");
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					furnituredata = await client.DownloadStringTaskAsync(furnidataUrl);
				}
			}
			catch
			{
				_main.SendLog("Error on \"FurnitureData.json\" download!");
				return;
			}

			_main.SendLog("Parsing FurnitureData.json...");
			dynamic furnitureDataParsed = JObject.Parse(furnituredata);
			
			foreach(var item in furnitureDataParsed.roomitemtypes.furnitype)
			{

				if (File.Exists($"downloads/nitro/{Convert.ToString(item.classname).Split("*")[0]}.nitro")) continue;

				Task taskNitro = new Task(() => downloadNitroFile(Convert.ToString(item.classname)));
				taskNitro.Start();

				Task taskIcon = new Task(() => downloadIconFile(Convert.ToString(item.classname)));
				taskIcon.Start();
			}
		}

		public static void downloadNitroFile(string classname)
		{
			if (File.Exists($"downloads/nitro/{classname.Split("*")[0]}.nitro")) return;

			using (var client = new WebClient())
			{
				try
				{
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					_main.SendLog($"Downloading {classname.Split("*")[0]}.nitro");
					client.DownloadFile(furniUrl.Replace("%libname%", classname.Split("*")[0]), $"downloads/nitro/{classname.Split("*")[0]}.nitro");
					Debug.WriteLine(classname.Split("*")[0]);
                }
				catch
				{
					_main.SendLog($"Erro downloading file {classname.Split("*")[0]}.nitro");
				}
			}
		}

		public static void downloadIconFile(string classname)
		{
			using (var client = new WebClient())
			{
				try
				{
					client.Headers.Add("user-agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/90.0.4430.212 Safari/537.36 OPR/76.0.4017.227");
					_main.SendLog($"Downloading {classname.Replace("*", "_")}_icon.png");
					client.DownloadFile(iconUrl.Replace("%libname%", classname.Replace("*", "_")).Replace("%param%", ""), $"downloads/icons/{classname.Replace("*", "_")}_icon.png");
				}
				catch
				{
					_main.SendLog($"Erro downloading file {classname.Replace("*", "_")}_icon.png");
				}
			}
		}
	}

}