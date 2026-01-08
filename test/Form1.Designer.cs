using System.Drawing;
using System.Drawing.Text;

namespace test
{
    partial class ParticleLife
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ParticleLife));
            this.trackBar4 = new System.Windows.Forms.TrackBar();
            this.closeBtn = new System.Windows.Forms.Button();
            this.trackBar1 = new System.Windows.Forms.TrackBar();
            this.trackBar2 = new System.Windows.Forms.TrackBar();
            this.trackBar3 = new System.Windows.Forms.TrackBar();
            this.trackBar5 = new System.Windows.Forms.TrackBar();
            this.trackBar6 = new System.Windows.Forms.TrackBar();
            this.trackBar7 = new System.Windows.Forms.TrackBar();
            this.trackBar8 = new System.Windows.Forms.TrackBar();
            this.trackBar9 = new System.Windows.Forms.TrackBar();
            this.trackBar10 = new System.Windows.Forms.TrackBar();
            this.trackBar11 = new System.Windows.Forms.TrackBar();
            this.trackBar12 = new System.Windows.Forms.TrackBar();
            this.trackBar13 = new System.Windows.Forms.TrackBar();
            this.trackBar14 = new System.Windows.Forms.TrackBar();
            this.trackBar15 = new System.Windows.Forms.TrackBar();
            this.trackBar16 = new System.Windows.Forms.TrackBar();
            this.trackBar17 = new System.Windows.Forms.TrackBar();
            this.mixer = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar6)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar7)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar8)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar9)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar10)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar11)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar12)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar13)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar14)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar15)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar16)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar17)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // trackBar4
            // 
            this.trackBar4.Location = new System.Drawing.Point(1106, 181);
            this.trackBar4.Maximum = 100;
            this.trackBar4.Minimum = -100;
            this.trackBar4.Name = "trackBar4";
            this.trackBar4.Size = new System.Drawing.Size(85, 45);
            this.trackBar4.TabIndex = 3;
            this.trackBar4.TabStop = false;
            this.trackBar4.TickFrequency = 0;
            this.trackBar4.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar4.Value = 100;
            this.trackBar4.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // closeBtn
            // 
            this.closeBtn.BackColor = System.Drawing.Color.Red;
            this.closeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.closeBtn.Location = new System.Drawing.Point(1162, 12);
            this.closeBtn.Name = "closeBtn";
            this.closeBtn.Size = new System.Drawing.Size(26, 23);
            this.closeBtn.TabIndex = 16;
            this.closeBtn.Text = "X";
            this.closeBtn.UseVisualStyleBackColor = false;
            this.closeBtn.Click += new System.EventHandler(this.button1_Click);
            // 
            // trackBar1
            // 
            this.trackBar1.Location = new System.Drawing.Point(833, 181);
            this.trackBar1.Maximum = 100;
            this.trackBar1.Minimum = -100;
            this.trackBar1.Name = "trackBar1";
            this.trackBar1.Size = new System.Drawing.Size(85, 45);
            this.trackBar1.TabIndex = 17;
            this.trackBar1.TabStop = false;
            this.trackBar1.TickFrequency = 0;
            this.trackBar1.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar1.Value = 100;
            this.trackBar1.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar2
            // 
            this.trackBar2.Location = new System.Drawing.Point(924, 181);
            this.trackBar2.Maximum = 100;
            this.trackBar2.Minimum = -100;
            this.trackBar2.Name = "trackBar2";
            this.trackBar2.Size = new System.Drawing.Size(85, 45);
            this.trackBar2.TabIndex = 18;
            this.trackBar2.TabStop = false;
            this.trackBar2.TickFrequency = 0;
            this.trackBar2.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar2.Value = -100;
            this.trackBar2.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar3
            // 
            this.trackBar3.Location = new System.Drawing.Point(1015, 181);
            this.trackBar3.Maximum = 100;
            this.trackBar3.Minimum = -100;
            this.trackBar3.Name = "trackBar3";
            this.trackBar3.Size = new System.Drawing.Size(85, 45);
            this.trackBar3.TabIndex = 19;
            this.trackBar3.TabStop = false;
            this.trackBar3.TickFrequency = 0;
            this.trackBar3.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar3.Value = -100;
            this.trackBar3.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar5
            // 
            this.trackBar5.Location = new System.Drawing.Point(833, 232);
            this.trackBar5.Maximum = 100;
            this.trackBar5.Minimum = -100;
            this.trackBar5.Name = "trackBar5";
            this.trackBar5.Size = new System.Drawing.Size(85, 45);
            this.trackBar5.TabIndex = 23;
            this.trackBar5.TabStop = false;
            this.trackBar5.TickFrequency = 0;
            this.trackBar5.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar5.Value = -100;
            this.trackBar5.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar6
            // 
            this.trackBar6.Location = new System.Drawing.Point(924, 232);
            this.trackBar6.Maximum = 100;
            this.trackBar6.Minimum = -100;
            this.trackBar6.Name = "trackBar6";
            this.trackBar6.Size = new System.Drawing.Size(85, 45);
            this.trackBar6.TabIndex = 22;
            this.trackBar6.TabStop = false;
            this.trackBar6.TickFrequency = 0;
            this.trackBar6.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar6.Value = 100;
            this.trackBar6.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar7
            // 
            this.trackBar7.Location = new System.Drawing.Point(1015, 232);
            this.trackBar7.Maximum = 100;
            this.trackBar7.Minimum = -100;
            this.trackBar7.Name = "trackBar7";
            this.trackBar7.Size = new System.Drawing.Size(85, 45);
            this.trackBar7.TabIndex = 21;
            this.trackBar7.TabStop = false;
            this.trackBar7.TickFrequency = 0;
            this.trackBar7.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar7.Value = 100;
            this.trackBar7.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar8
            // 
            this.trackBar8.Location = new System.Drawing.Point(1106, 232);
            this.trackBar8.Maximum = 100;
            this.trackBar8.Minimum = -100;
            this.trackBar8.Name = "trackBar8";
            this.trackBar8.Size = new System.Drawing.Size(85, 45);
            this.trackBar8.TabIndex = 20;
            this.trackBar8.TabStop = false;
            this.trackBar8.TickFrequency = 0;
            this.trackBar8.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar8.Value = -100;
            this.trackBar8.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar9
            // 
            this.trackBar9.Location = new System.Drawing.Point(833, 283);
            this.trackBar9.Maximum = 100;
            this.trackBar9.Minimum = -100;
            this.trackBar9.Name = "trackBar9";
            this.trackBar9.Size = new System.Drawing.Size(85, 45);
            this.trackBar9.TabIndex = 27;
            this.trackBar9.TabStop = false;
            this.trackBar9.TickFrequency = 0;
            this.trackBar9.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar9.Value = -100;
            this.trackBar9.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar10
            // 
            this.trackBar10.Location = new System.Drawing.Point(924, 283);
            this.trackBar10.Maximum = 100;
            this.trackBar10.Minimum = -100;
            this.trackBar10.Name = "trackBar10";
            this.trackBar10.Size = new System.Drawing.Size(85, 45);
            this.trackBar10.TabIndex = 26;
            this.trackBar10.TabStop = false;
            this.trackBar10.TickFrequency = 0;
            this.trackBar10.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar10.Value = 100;
            this.trackBar10.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar11
            // 
            this.trackBar11.Location = new System.Drawing.Point(1015, 283);
            this.trackBar11.Maximum = 100;
            this.trackBar11.Minimum = -100;
            this.trackBar11.Name = "trackBar11";
            this.trackBar11.Size = new System.Drawing.Size(85, 45);
            this.trackBar11.TabIndex = 25;
            this.trackBar11.TabStop = false;
            this.trackBar11.TickFrequency = 0;
            this.trackBar11.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar11.Value = 100;
            this.trackBar11.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar12
            // 
            this.trackBar12.Location = new System.Drawing.Point(1106, 283);
            this.trackBar12.Maximum = 100;
            this.trackBar12.Minimum = -100;
            this.trackBar12.Name = "trackBar12";
            this.trackBar12.Size = new System.Drawing.Size(85, 45);
            this.trackBar12.TabIndex = 24;
            this.trackBar12.TabStop = false;
            this.trackBar12.TickFrequency = 0;
            this.trackBar12.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar12.Value = -100;
            this.trackBar12.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar13
            // 
            this.trackBar13.Location = new System.Drawing.Point(833, 334);
            this.trackBar13.Maximum = 100;
            this.trackBar13.Minimum = -100;
            this.trackBar13.Name = "trackBar13";
            this.trackBar13.Size = new System.Drawing.Size(85, 45);
            this.trackBar13.TabIndex = 31;
            this.trackBar13.TabStop = false;
            this.trackBar13.TickFrequency = 0;
            this.trackBar13.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar13.Value = 100;
            this.trackBar13.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar14
            // 
            this.trackBar14.Location = new System.Drawing.Point(924, 334);
            this.trackBar14.Maximum = 100;
            this.trackBar14.Minimum = -100;
            this.trackBar14.Name = "trackBar14";
            this.trackBar14.Size = new System.Drawing.Size(85, 45);
            this.trackBar14.TabIndex = 30;
            this.trackBar14.TabStop = false;
            this.trackBar14.TickFrequency = 0;
            this.trackBar14.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar14.Value = -100;
            this.trackBar14.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar15
            // 
            this.trackBar15.Location = new System.Drawing.Point(1015, 334);
            this.trackBar15.Maximum = 100;
            this.trackBar15.Minimum = -100;
            this.trackBar15.Name = "trackBar15";
            this.trackBar15.Size = new System.Drawing.Size(85, 45);
            this.trackBar15.TabIndex = 29;
            this.trackBar15.TabStop = false;
            this.trackBar15.TickFrequency = 0;
            this.trackBar15.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar15.Value = -100;
            this.trackBar15.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar16
            // 
            this.trackBar16.Location = new System.Drawing.Point(1106, 334);
            this.trackBar16.Maximum = 100;
            this.trackBar16.Minimum = -100;
            this.trackBar16.Name = "trackBar16";
            this.trackBar16.Size = new System.Drawing.Size(85, 45);
            this.trackBar16.TabIndex = 28;
            this.trackBar16.TabStop = false;
            this.trackBar16.TickFrequency = 0;
            this.trackBar16.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar16.Value = 100;
            this.trackBar16.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // trackBar17
            // 
            this.trackBar17.Location = new System.Drawing.Point(1015, 94);
            this.trackBar17.Maximum = 100;
            this.trackBar17.Name = "trackBar17";
            this.trackBar17.Size = new System.Drawing.Size(85, 45);
            this.trackBar17.TabIndex = 32;
            this.trackBar17.TabStop = false;
            this.trackBar17.TickFrequency = 0;
            this.trackBar17.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar17.Value = 100;
            this.trackBar17.Scroll += new System.EventHandler(this.trackBar_Scroll);
            // 
            // mixer
            // 
            this.mixer.BackColor = System.Drawing.Color.White;
            this.mixer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.mixer.Location = new System.Drawing.Point(1113, 94);
            this.mixer.Name = "mixer";
            this.mixer.Size = new System.Drawing.Size(75, 23);
            this.mixer.TabIndex = 33;
            this.mixer.Text = "Mix";
            this.mixer.UseVisualStyleBackColor = false;
            this.mixer.Click += new System.EventHandler(this.button1_Click_1);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.label1.Location = new System.Drawing.Point(849, 99);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(143, 13);
            this.label1.TabIndex = 35;
            this.label1.Text = "Created by Brian Dean Ullery";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(823, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(323, 54);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBox1.TabIndex = 34;
            this.pictureBox1.TabStop = false;
            // 
            // ParticleLife
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.mixer);
            this.Controls.Add(this.trackBar17);
            this.Controls.Add(this.trackBar13);
            this.Controls.Add(this.trackBar14);
            this.Controls.Add(this.trackBar15);
            this.Controls.Add(this.trackBar16);
            this.Controls.Add(this.trackBar9);
            this.Controls.Add(this.trackBar10);
            this.Controls.Add(this.trackBar11);
            this.Controls.Add(this.trackBar12);
            this.Controls.Add(this.trackBar5);
            this.Controls.Add(this.trackBar6);
            this.Controls.Add(this.trackBar7);
            this.Controls.Add(this.trackBar8);
            this.Controls.Add(this.trackBar3);
            this.Controls.Add(this.trackBar2);
            this.Controls.Add(this.trackBar1);
            this.Controls.Add(this.closeBtn);
            this.Controls.Add(this.trackBar4);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "ParticleLife";
            this.Text = "Particle Life v1";
            ((System.ComponentModel.ISupportInitialize)(this.trackBar4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar6)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar7)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar8)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar9)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar10)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar11)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar12)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar13)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar14)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar15)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar16)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar17)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TrackBar trackBar4;
        private System.Windows.Forms.Button closeBtn;
        private System.Windows.Forms.TrackBar trackBar1;
        private System.Windows.Forms.TrackBar trackBar2;
        private System.Windows.Forms.TrackBar trackBar3;
        private System.Windows.Forms.TrackBar trackBar5;
        private System.Windows.Forms.TrackBar trackBar6;
        private System.Windows.Forms.TrackBar trackBar7;
        private System.Windows.Forms.TrackBar trackBar8;
        private System.Windows.Forms.TrackBar trackBar9;
        private System.Windows.Forms.TrackBar trackBar10;
        private System.Windows.Forms.TrackBar trackBar11;
        private System.Windows.Forms.TrackBar trackBar12;
        private System.Windows.Forms.TrackBar trackBar13;
        private System.Windows.Forms.TrackBar trackBar14;
        private System.Windows.Forms.TrackBar trackBar15;
        private System.Windows.Forms.TrackBar trackBar16;
        private System.Windows.Forms.TrackBar trackBar17;
        private System.Windows.Forms.Button mixer;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label label1;
    }
}

