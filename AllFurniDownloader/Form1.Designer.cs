
namespace ClothesUpdater
{
	partial class Form1
	{
		/// <summary>
		///  Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		///  Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing && (components != null))
			{
				components.Dispose();
			}
			base.Dispose(disposing);
		}

		#region Windows Form Designer generated code

		/// <summary>
		///  Required method for Designer support - do not modify
		///  the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabFlash = new System.Windows.Forms.TabPage();
            this.iconUrl = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.swfUrl = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.furnidataUrl = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.buttonFlash = new System.Windows.Forms.Button();
            this.tabNitro = new System.Windows.Forms.TabPage();
            this.button1 = new System.Windows.Forms.Button();
            this.buttonNitro = new System.Windows.Forms.Button();
            this.configurl = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tabLog = new System.Windows.Forms.TabPage();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.tabAbout = new System.Windows.Forms.TabPage();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabFlash.SuspendLayout();
            this.tabNitro.SuspendLayout();
            this.tabLog.SuspendLayout();
            this.tabAbout.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabFlash);
            this.tabControl1.Controls.Add(this.tabNitro);
            this.tabControl1.Controls.Add(this.tabLog);
            this.tabControl1.Controls.Add(this.tabAbout);
            this.tabControl1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.tabControl1.Location = new System.Drawing.Point(2, 2);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(532, 277);
            this.tabControl1.TabIndex = 0;
            this.tabControl1.SelectedIndexChanged += new System.EventHandler(this.tabControl1_SelectedIndexChanged);
            // 
            // tabFlash
            // 
            this.tabFlash.Controls.Add(this.iconUrl);
            this.tabFlash.Controls.Add(this.label5);
            this.tabFlash.Controls.Add(this.swfUrl);
            this.tabFlash.Controls.Add(this.label4);
            this.tabFlash.Controls.Add(this.furnidataUrl);
            this.tabFlash.Controls.Add(this.label3);
            this.tabFlash.Controls.Add(this.button2);
            this.tabFlash.Controls.Add(this.buttonFlash);
            this.tabFlash.Location = new System.Drawing.Point(4, 24);
            this.tabFlash.Name = "tabFlash";
            this.tabFlash.Padding = new System.Windows.Forms.Padding(3);
            this.tabFlash.Size = new System.Drawing.Size(524, 249);
            this.tabFlash.TabIndex = 0;
            this.tabFlash.Text = "Flash";
            this.tabFlash.UseVisualStyleBackColor = true;
            this.tabFlash.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // iconUrl
            // 
            this.iconUrl.Location = new System.Drawing.Point(126, 127);
            this.iconUrl.Name = "iconUrl";
            this.iconUrl.Size = new System.Drawing.Size(291, 23);
            this.iconUrl.TabIndex = 13;
            this.iconUrl.Text = "https://swf.habbo.st/dcr/hof_furni/%class%_icon.png";
            this.iconUrl.TextChanged += new System.EventHandler(this.textBox3_TextChanged_1);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(239, 109);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(54, 15);
            this.label5.TabIndex = 12;
            this.label5.Text = "Icon URL";
            this.label5.Click += new System.EventHandler(this.label5_Click_1);
            // 
            // swfUrl
            // 
            this.swfUrl.Location = new System.Drawing.Point(133, 78);
            this.swfUrl.Name = "swfUrl";
            this.swfUrl.Size = new System.Drawing.Size(275, 23);
            this.swfUrl.TabIndex = 11;
            this.swfUrl.Text = "https://swf.habbo.st/dcr/hof_furni/%class%.swf";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(239, 60);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 15);
            this.label4.TabIndex = 10;
            this.label4.Text = "SWF URL";
            this.label4.Click += new System.EventHandler(this.label4_Click_1);
            // 
            // furnidataUrl
            // 
            this.furnidataUrl.Location = new System.Drawing.Point(133, 30);
            this.furnidataUrl.Name = "furnidataUrl";
            this.furnidataUrl.Size = new System.Drawing.Size(275, 23);
            this.furnidataUrl.TabIndex = 9;
            this.furnidataUrl.Text = "https://swf.habbo.st/gamedata/furnidata.xml";
            this.furnidataUrl.TextChanged += new System.EventHandler(this.textBox1_TextChanged_2);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(214, 12);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(104, 15);
            this.label3.TabIndex = 8;
            this.label3.Text = "Furnidata.xml URL";
            this.label3.Click += new System.EventHandler(this.label3_Click_1);
            // 
            // button2
            // 
            this.button2.Location = new System.Drawing.Point(229, 215);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(75, 23);
            this.button2.TabIndex = 7;
            this.button2.Text = "Downloads";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // buttonFlash
            // 
            this.buttonFlash.Location = new System.Drawing.Point(197, 167);
            this.buttonFlash.Name = "buttonFlash";
            this.buttonFlash.Size = new System.Drawing.Size(139, 42);
            this.buttonFlash.TabIndex = 0;
            this.buttonFlash.Text = "Start Download";
            this.buttonFlash.UseVisualStyleBackColor = true;
            this.buttonFlash.Click += new System.EventHandler(this.button1_Click);
            // 
            // tabNitro
            // 
            this.tabNitro.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.tabNitro.Controls.Add(this.button1);
            this.tabNitro.Controls.Add(this.buttonNitro);
            this.tabNitro.Controls.Add(this.configurl);
            this.tabNitro.Controls.Add(this.label6);
            this.tabNitro.Location = new System.Drawing.Point(4, 24);
            this.tabNitro.Name = "tabNitro";
            this.tabNitro.Padding = new System.Windows.Forms.Padding(3);
            this.tabNitro.Size = new System.Drawing.Size(524, 249);
            this.tabNitro.TabIndex = 3;
            this.tabNitro.Text = "Nitro";
            this.tabNitro.UseVisualStyleBackColor = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(215, 180);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 9;
            this.button1.Text = "Downloads";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // buttonNitro
            // 
            this.buttonNitro.Location = new System.Drawing.Point(183, 132);
            this.buttonNitro.Name = "buttonNitro";
            this.buttonNitro.Size = new System.Drawing.Size(139, 42);
            this.buttonNitro.TabIndex = 8;
            this.buttonNitro.Text = "Start Download";
            this.buttonNitro.UseVisualStyleBackColor = true;
            this.buttonNitro.Click += new System.EventHandler(this.button3_Click);
            // 
            // configurl
            // 
            this.configurl.Location = new System.Drawing.Point(115, 92);
            this.configurl.Name = "configurl";
            this.configurl.Size = new System.Drawing.Size(272, 23);
            this.configurl.TabIndex = 1;
            this.configurl.TextChanged += new System.EventHandler(this.configurationTextBox_TextChanged);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(183, 74);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(139, 15);
            this.label6.TabIndex = 0;
            this.label6.Text = "renderer-config.json URL";
            this.label6.Click += new System.EventHandler(this.label6_Click);
            // 
            // tabLog
            // 
            this.tabLog.Controls.Add(this.richTextBox1);
            this.tabLog.Location = new System.Drawing.Point(4, 24);
            this.tabLog.Name = "tabLog";
            this.tabLog.Padding = new System.Windows.Forms.Padding(3);
            this.tabLog.Size = new System.Drawing.Size(524, 249);
            this.tabLog.TabIndex = 1;
            this.tabLog.Text = "Log\'s";
            this.tabLog.UseVisualStyleBackColor = true;
            this.tabLog.Click += new System.EventHandler(this.tabPage2_Click);
            // 
            // richTextBox1
            // 
            this.richTextBox1.BackColor = System.Drawing.SystemColors.MenuText;
            this.richTextBox1.ForeColor = System.Drawing.Color.White;
            this.richTextBox1.Location = new System.Drawing.Point(2, 3);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(518, 246);
            this.richTextBox1.TabIndex = 0;
            this.richTextBox1.Text = "";
            this.richTextBox1.TextChanged += new System.EventHandler(this.richTextBox1_TextChanged);
            // 
            // tabAbout
            // 
            this.tabAbout.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.tabAbout.Controls.Add(this.label2);
            this.tabAbout.Controls.Add(this.label1);
            this.tabAbout.Location = new System.Drawing.Point(4, 24);
            this.tabAbout.Name = "tabAbout";
            this.tabAbout.Padding = new System.Windows.Forms.Padding(3);
            this.tabAbout.Size = new System.Drawing.Size(524, 249);
            this.tabAbout.TabIndex = 2;
            this.tabAbout.Text = "About";
            this.tabAbout.UseVisualStyleBackColor = true;
            this.tabAbout.Click += new System.EventHandler(this.tabPage3_Click);
            // 
            // label2
            // 
            this.label2.AutoEllipsis = true;
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.749999F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(152, 201);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(200, 16);
            this.label2.TabIndex = 1;
            this.label2.Text = "https://discord.gg/GZY3EQ3hEH";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(120, 30);
            this.label1.Name = "label1";
            this.label1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.label1.Size = new System.Drawing.Size(243, 24);
            this.label1.TabIndex = 0;
            this.label1.Text = "Powered by PedroHB#9569";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(533, 279);
            this.Controls.Add(this.tabControl1);
            this.Name = "Form1";
            this.Text = "All Furni Downloader";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabFlash.ResumeLayout(false);
            this.tabFlash.PerformLayout();
            this.tabNitro.ResumeLayout(false);
            this.tabNitro.PerformLayout();
            this.tabLog.ResumeLayout(false);
            this.tabAbout.ResumeLayout(false);
            this.tabAbout.PerformLayout();
            this.ResumeLayout(false);

		}

		#endregion

		private System.Windows.Forms.TabControl tabControl1;
		private System.Windows.Forms.TabPage tabLog;
		private System.Windows.Forms.TabPage tabAbout;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label label2;
		private System.Windows.Forms.RichTextBox richTextBox1;
		private System.Windows.Forms.TabPage tabFlash;
		private System.Windows.Forms.Button button2;
		private System.Windows.Forms.Button buttonFlash;
		private System.Windows.Forms.Label label3;
		private System.Windows.Forms.Label label4;
		private System.Windows.Forms.TextBox furnidataUrl;
		private System.Windows.Forms.Label label5;
		private System.Windows.Forms.TextBox swfUrl;
		private System.Windows.Forms.TextBox iconUrl;
		private System.Windows.Forms.TabPage tabNitro;
		private System.Windows.Forms.Label label6;
		private System.Windows.Forms.TextBox configurl;
		private System.Windows.Forms.Button button1;
		private System.Windows.Forms.Button buttonNitro;
	}
}

