using System.Windows.Forms;
using System.Drawing;

namespace Lift_System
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
            UpRightDecor = new PictureBox();
            pictureBox2 = new PictureBox();
            UpLeftDecor = new PictureBox();
            pictureBox4 = new PictureBox();
            DownRightDecor = new PictureBox();
            DownLeftDecor = new PictureBox();
            DownRightLift = new PictureBox();
            DownleftLift = new PictureBox();
            Upbtn = new PictureBox();
            Downbtn = new PictureBox();
            InsideLift = new PictureBox();
            groupBox1 = new GroupBox();
            ControlDisplay = new PictureBox();
            FloorOnebtn = new PictureBox();
            FloorZerobtn = new PictureBox();
            pictureBox13 = new PictureBox();
            logbox = new ListBox();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            label1 = new Label();
            label2 = new Label();
            UpLeftLift = new PictureBox();
            UpRightLift = new PictureBox();
            DownDisplay = new PictureBox();
            upDisplay = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)UpRightDecor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UpLeftDecor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DownRightDecor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DownLeftDecor).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DownRightLift).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DownleftLift).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Upbtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)Downbtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InsideLift).BeginInit();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)ControlDisplay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FloorOnebtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)FloorZerobtn).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UpLeftLift).BeginInit();
            ((System.ComponentModel.ISupportInitialize)UpRightLift).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DownDisplay).BeginInit();
            ((System.ComponentModel.ISupportInitialize)upDisplay).BeginInit();
            SuspendLayout();
            // 
            // UpRightDecor
            // 
            UpRightDecor.Image = Properties.Resources.Decoration;
            UpRightDecor.Location = new Point(3, 1);
            UpRightDecor.Name = "UpRightDecor";
            UpRightDecor.Size = new Size(80, 320);
            UpRightDecor.TabIndex = 0;
            UpRightDecor.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Image = Properties.Resources.OpenLift;
            pictureBox2.Location = new Point(80, 12);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(197, 320);
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // UpLeftDecor
            // 
            UpLeftDecor.Image = Properties.Resources.Decoration;
            UpLeftDecor.Location = new Point(273, 1);
            UpLeftDecor.Name = "UpLeftDecor";
            UpLeftDecor.Size = new Size(146, 320);
            UpLeftDecor.TabIndex = 2;
            UpLeftDecor.TabStop = false;
            // 
            // pictureBox4
            // 
            pictureBox4.Image = Properties.Resources.Divider;
            pictureBox4.Location = new Point(3, 318);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(416, 44);
            pictureBox4.TabIndex = 3;
            pictureBox4.TabStop = false;
            // 
            // DownRightDecor
            // 
            DownRightDecor.Image = Properties.Resources.Decoration;
            DownRightDecor.Location = new Point(3, 358);
            DownRightDecor.Name = "DownRightDecor";
            DownRightDecor.Size = new Size(80, 308);
            DownRightDecor.TabIndex = 4;
            DownRightDecor.TabStop = false;
            // 
            // DownLeftDecor
            // 
            DownLeftDecor.Image = Properties.Resources.Decoration;
            DownLeftDecor.Location = new Point(273, 358);
            DownLeftDecor.Name = "DownLeftDecor";
            DownLeftDecor.Size = new Size(146, 308);
            DownLeftDecor.TabIndex = 5;
            DownLeftDecor.TabStop = false;
            // 
            // DownRightLift
            // 
            DownRightLift.Image = Properties.Resources.LeftLift;
            DownRightLift.Location = new Point(184, 358);
            DownRightLift.Name = "DownRightLift";
            DownRightLift.Size = new Size(93, 308);
            DownRightLift.TabIndex = 7;
            DownRightLift.TabStop = false;
            // 
            // DownleftLift
            // 
            DownleftLift.Image = Properties.Resources.RightLift;
            DownleftLift.Location = new Point(71, 358);
            DownleftLift.Name = "DownleftLift";
            DownleftLift.Size = new Size(97, 308);
            DownleftLift.TabIndex = 8;
            DownleftLift.TabStop = false;
            // 
            // Upbtn
            // 
            Upbtn.Image = Properties.Resources.UpbtnClick;
            Upbtn.Location = new Point(343, 481);
            Upbtn.Name = "Upbtn";
            Upbtn.Size = new Size(34, 36);
            Upbtn.SizeMode = PictureBoxSizeMode.Zoom;
            Upbtn.TabIndex = 9;
            Upbtn.TabStop = false;
            Upbtn.Click += pictureBox10_Click;
            // 
            // Downbtn
            // 
            Downbtn.Image = Properties.Resources.DownbtnClick;
            Downbtn.Location = new Point(331, 131);
            Downbtn.Name = "Downbtn";
            Downbtn.Size = new Size(46, 46);
            Downbtn.SizeMode = PictureBoxSizeMode.Zoom;
            Downbtn.TabIndex = 10;
            Downbtn.TabStop = false;
            Downbtn.Click += pictureBox11_Click;
            // 
            // InsideLift
            // 
            InsideLift.Image = Properties.Resources.OpenLift;
            InsideLift.Location = new Point(80, 358);
            InsideLift.Name = "InsideLift";
            InsideLift.Size = new Size(197, 308);
            InsideLift.TabIndex = 11;
            InsideLift.TabStop = false;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ControlDisplay);
            groupBox1.Controls.Add(FloorOnebtn);
            groupBox1.Controls.Add(FloorZerobtn);
            groupBox1.Controls.Add(pictureBox13);
            groupBox1.Location = new Point(455, 150);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(250, 429);
            groupBox1.TabIndex = 12;
            groupBox1.TabStop = false;
            groupBox1.Text = "Elavator Controller";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // ControlDisplay
            // 
            ControlDisplay.Image = Properties.Resources.DisplayZero1;
            ControlDisplay.Location = new Point(58, 41);
            ControlDisplay.Name = "ControlDisplay";
            ControlDisplay.Size = new Size(125, 62);
            ControlDisplay.SizeMode = PictureBoxSizeMode.Zoom;
            ControlDisplay.TabIndex = 13;
            ControlDisplay.TabStop = false;
            // 
            // FloorOnebtn
            // 
            FloorOnebtn.Image = Properties.Resources.GoFirstFloor1;
            FloorOnebtn.Location = new Point(58, 109);
            FloorOnebtn.Name = "FloorOnebtn";
            FloorOnebtn.Size = new Size(125, 62);
            FloorOnebtn.SizeMode = PictureBoxSizeMode.Zoom;
            FloorOnebtn.TabIndex = 13;
            FloorOnebtn.TabStop = false;
            FloorOnebtn.Click += FloorOnebtn_Click;
            // 
            // FloorZerobtn
            // 
            FloorZerobtn.Image = Properties.Resources.GoZeroFloor1;
            FloorZerobtn.Location = new Point(97, 192);
            FloorZerobtn.Name = "FloorZerobtn";
            FloorZerobtn.Size = new Size(56, 64);
            FloorZerobtn.SizeMode = PictureBoxSizeMode.Zoom;
            FloorZerobtn.TabIndex = 13;
            FloorZerobtn.TabStop = false;
            FloorZerobtn.Click += FloorZerobtn_Click;
            // 
            // pictureBox13
            // 
            pictureBox13.Location = new Point(32, 26);
            pictureBox13.Name = "pictureBox13";
            pictureBox13.Size = new Size(186, 386);
            pictureBox13.TabIndex = 0;
            pictureBox13.TabStop = false;
            // 
            // logbox
            // 
            logbox.FormattingEnabled = true;
            logbox.Location = new Point(754, 97);
            logbox.Name = "logbox";
            logbox.Size = new Size(389, 444);
            logbox.TabIndex = 16;
            // 
            // button1
            // 
            button1.Location = new Point(788, 582);
            button1.Name = "button1";
            button1.Size = new Size(94, 29);
            button1.TabIndex = 17;
            button1.Text = "insert log";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(967, 582);
            button2.Name = "button2";
            button2.Size = new Size(94, 29);
            button2.TabIndex = 18;
            button2.Text = "Display Log";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(1068, 582);
            button3.Name = "button3";
            button3.Size = new Size(94, 29);
            button3.TabIndex = 21;
            button3.Text = "Delete All";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(772, 53);
            label1.Name = "label1";
            label1.Size = new Size(107, 20);
            label1.TabIndex = 19;
            label1.Text = "Date and Time";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(986, 53);
            label2.Name = "label2";
            label2.Size = new Size(52, 20);
            label2.TabIndex = 20;
            label2.Text = "Action";
            // 
            // UpLeftLift
            // 
            UpLeftLift.Image = Properties.Resources.RightLift;
            UpLeftLift.Location = new Point(80, 12);
            UpLeftLift.Name = "UpLeftLift";
            UpLeftLift.Size = new Size(97, 308);
            UpLeftLift.TabIndex = 21;
            UpLeftLift.TabStop = false;
            // 
            // UpRightLift
            // 
            UpRightLift.Image = Properties.Resources.LeftLift;
            UpRightLift.Location = new Point(184, 12);
            UpRightLift.Name = "UpRightLift";
            UpRightLift.Size = new Size(93, 308);
            UpRightLift.TabIndex = 22;
            UpRightLift.TabStop = false;
            // 
            // DownDisplay
            // 
            DownDisplay.BackColor = SystemColors.ButtonHighlight;
            DownDisplay.Image = Properties.Resources.DisplayZero1;
            DownDisplay.Location = new Point(331, 413);
            DownDisplay.Name = "DownDisplay";
            DownDisplay.Size = new Size(48, 62);
            DownDisplay.SizeMode = PictureBoxSizeMode.Zoom;
            DownDisplay.TabIndex = 15;
            DownDisplay.TabStop = false;
            // 
            // upDisplay
            // 
            upDisplay.BackColor = SystemColors.ButtonHighlight;
            upDisplay.Image = Properties.Resources.DisplayZero1;
            upDisplay.Location = new Point(329, 63);
            upDisplay.Name = "upDisplay";
            upDisplay.Size = new Size(48, 62);
            upDisplay.SizeMode = PictureBoxSizeMode.Zoom;
            upDisplay.TabIndex = 14;
            upDisplay.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlDark;
            ClientSize = new Size(1170, 667);
            Controls.Add(UpRightLift);
            Controls.Add(UpLeftLift);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(logbox);
            Controls.Add(DownDisplay);
            Controls.Add(upDisplay);
            Controls.Add(groupBox1);
            Controls.Add(DownleftLift);
            Controls.Add(Downbtn);
            Controls.Add(Upbtn);
            Controls.Add(DownRightLift);
            Controls.Add(DownLeftDecor);
            Controls.Add(DownRightDecor);
            Controls.Add(pictureBox4);
            Controls.Add(UpLeftDecor);
            Controls.Add(UpRightDecor);
            Controls.Add(InsideLift);
            Controls.Add(pictureBox2);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Lift System";
            ((System.ComponentModel.ISupportInitialize)UpRightDecor).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)UpLeftDecor).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ((System.ComponentModel.ISupportInitialize)DownRightDecor).EndInit();
            ((System.ComponentModel.ISupportInitialize)DownLeftDecor).EndInit();
            ((System.ComponentModel.ISupportInitialize)DownRightLift).EndInit();
            ((System.ComponentModel.ISupportInitialize)DownleftLift).EndInit();
            ((System.ComponentModel.ISupportInitialize)Upbtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)Downbtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)InsideLift).EndInit();
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)ControlDisplay).EndInit();
            ((System.ComponentModel.ISupportInitialize)FloorOnebtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)FloorZerobtn).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox13).EndInit();
            ((System.ComponentModel.ISupportInitialize)UpLeftLift).EndInit();
            ((System.ComponentModel.ISupportInitialize)UpRightLift).EndInit();
            ((System.ComponentModel.ISupportInitialize)DownDisplay).EndInit();
            ((System.ComponentModel.ISupportInitialize)upDisplay).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox UpRightDecor;
        private PictureBox pictureBox2;
        private PictureBox UpLeftDecor;
        private PictureBox pictureBox4;
        private PictureBox DownRightDecor;
        private PictureBox DownLeftDecor;
        private PictureBox DownRightLift;
        private PictureBox DownleftLift;
        private PictureBox Upbtn;
        private PictureBox Downbtn;
        private PictureBox InsideLift;
        private GroupBox groupBox1;
        private PictureBox pictureBox13;
        private PictureBox ControlDisplay;
        private PictureBox FloorOnebtn;
        private PictureBox FloorZerobtn;
        private ListBox logbox;
        private Button button1;
        private Button button2;
        private Button button3;
        private Label label1;
        private Label label2;
        private PictureBox UpLeftLift;
        private PictureBox UpRightLift;
        private PictureBox DownDisplay;
        private PictureBox upDisplay;
    }
}
