using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClothesUpdater
{
	public partial class Form1 : Form
	{
		delegate void SetTextBoxCallback(string texto, TextBox box);
		delegate void EnableButtonCallback();
		delegate void SetTextCallback(string texto);

		public static string furnidata_url, swf_url, icon_url, configuration_url;

		public static RichTextBox log;

		public Form1()
		{
			InitializeComponent();
			DownloaderFlash downloaderFlash = new DownloaderFlash(this);
			DownloaderNitro downloaderNitro = new DownloaderNitro(this);
			log = richTextBox1;
			log.Text = "Welcome to PHB All Furniture Downloader!\n";
		}

		private void DefinirTexto(string texto, TextBox box)
		{
			box.Text = texto;
		}

		public void SendLog(string texto)
		{
			SetTextCallback d = new SetTextCallback(Log);
			Invoke(d, new object[] { texto });
		}

		public void EnableButtons()
		{
			Invoke(new EnableButtonCallback(EnableDownloadButton));
		}

		private void Log(string texto)
		{
			log.AppendText($"{texto}\n");
		}

		private void EnableDownloadButton()
		{
			buttonFlash.Enabled = true;
			buttonFlash.Text = "Start Download";
		}

		private void Escrever(string texto, TextBox box)
		{
			if (box.InvokeRequired)
			{
				SetTextBoxCallback d = new SetTextBoxCallback(DefinirTexto);
				Invoke(d, new object[] { texto, box });
			}
			else
			{
				box.Text = texto;
			}
		}

		private void tabPage2_Click(object sender, EventArgs e)
		{

		}

		private void label1_Click(object sender, EventArgs e)
		{

		}

		private void label2_Click(object sender, EventArgs e)
		{

		}

		private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
		{

		}

		private void textBox1_TextChanged(object sender, EventArgs e)
		{
		}

		private void label3_Click(object sender, EventArgs e)
		{

		}

		private void tabPage1_Click(object sender, EventArgs e)
		{

		}

		private void label5_Click(object sender, EventArgs e)
		{

		}

		private void button1_Click(object sender, EventArgs e)
		{
			buttonFlash.Enabled = false;
			furnidata_url = furnidataUrl.Text;
			swf_url = swfUrl.Text;
			icon_url = iconUrl.Text;
			Task.Run(StartDownFlash);
		}

		private void StartDownFlash()
		{
			DownloaderFlash.startDownloader(furnidata_url, swf_url, icon_url);
		}

		private void StartDownNitro()
		{
			Debug.WriteLine(configuration_url);
			DownloaderNitro.startDownloader(configuration_url);
		}


		private void textBox1_TextChanged_1(object sender, EventArgs e)
		{

		}

		private void label4_Click(object sender, EventArgs e)
		{

		}

		private void textBox2_TextChanged(object sender, EventArgs e)
		{

		}

		private void textBox3_TextChanged(object sender, EventArgs e)
		{

		}

		private void richTextBox1_TextChanged(object sender, EventArgs e)
		{
			richTextBox1.ScrollToCaret();
			richTextBox1.SelectionStart = richTextBox1.Text.Length;
		}

		private void Form1_Load(object sender, EventArgs e)
		{

		}

		private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
		{

		}

		private void tabPage3_Click(object sender, EventArgs e)
		{

		}

		private void button2_Click(object sender, EventArgs e)
		{
			if (!Directory.Exists("downloads"))
			{
				SendLog("Creating \"downloads\" folder...");
				Directory.CreateDirectory("downloads");
			}
			if (!Directory.Exists("downloads/swf/"))
			{
				SendLog("Creating \"swf\" folder...");
				Directory.CreateDirectory("downloads/swf/");
			}
			if (!Directory.Exists("downloads/nitro/"))
			{
				SendLog("Creating \"nitro\" folder...");
				Directory.CreateDirectory("downloads/nitro/");
			}
			if (!Directory.Exists("downloads/icons/"))
			{
				SendLog("Creating \"icons\" folder...");
				Directory.CreateDirectory("downloads/icons/");
			}
			Process.Start(new ProcessStartInfo()
			{
				FileName = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory.ToString()) + @"\downloads\",
				UseShellExecute = true,
				Verb = "open"
			});
		}

		private void label3_Click_1(object sender, EventArgs e)
		{

		}

		private void label4_Click_1(object sender, EventArgs e)
		{

		}

		private void label5_Click_1(object sender, EventArgs e)
		{

		}

		private void label6_Click(object sender, EventArgs e)
		{

		}

		private void button3_Click(object sender, EventArgs e)
		{
			Debug.WriteLine("OI");
			try
			{
				buttonNitro.Enabled = false;
				configuration_url = configurl.Text;
				Debug.WriteLine(configurl.Text);
				Task.Run(StartDownNitro);
			} catch(Exception ee) {
				Debug.WriteLine(ee);
			}
		}

		private void configurationTextBox_TextChanged(object sender, EventArgs e)
		{

		}

		private void button1_Click_1(object sender, EventArgs e)
		{
			if (!Directory.Exists("downloads"))
			{
				SendLog("Creating \"downloads\" folder...");
				Directory.CreateDirectory("downloads");
			}
			if (!Directory.Exists("downloads/swf/"))
			{
				SendLog("Creating \"swf\" folder...");
				Directory.CreateDirectory("downloads/swf/");
			}
			if (!Directory.Exists("downloads/nitro/"))
			{
				SendLog("Creating \"nitro\" folder...");
				Directory.CreateDirectory("downloads/nitro/");
			}
			if (!Directory.Exists("downloads/icons/"))
			{
				SendLog("Creating \"icons\" folder...");
				Directory.CreateDirectory("downloads/icons/");
			}
			Process.Start(new ProcessStartInfo()
			{
				FileName = Path.GetDirectoryName(AppDomain.CurrentDomain.BaseDirectory.ToString()) + @"\downloads\",
				UseShellExecute = true,
				Verb = "open"
			});
		}

		private void textBox3_TextChanged_1(object sender, EventArgs e)
		{

		}

		private void textBox1_TextChanged_2(object sender, EventArgs e)
		{

		}
	}
}
