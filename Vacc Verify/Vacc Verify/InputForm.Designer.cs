namespace Vacc_Verify
{
    partial class InputForm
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(InputForm));
            this.gunaGradientPanel1 = new Guna.UI.WinForms.GunaGradientPanel();
            this.label7 = new System.Windows.Forms.Label();
            this.lblVaccin = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lblQuanra = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblDisco = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lbldeath = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.gunaButton1 = new Guna.UI.WinForms.GunaButton();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtID = new Guna.UI.WinForms.GunaTextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.txtCellphone = new Guna.UI.WinForms.GunaTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.BtnVery = new Guna.UI.WinForms.GunaButton();
            this.errorProvider1 = new System.Windows.Forms.ErrorProvider(this.components);
            this.progree = new Guna.UI.WinForms.GunaProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.gunaGradientPanel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).BeginInit();
            this.SuspendLayout();
            // 
            // gunaGradientPanel1
            // 
            this.gunaGradientPanel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("gunaGradientPanel1.BackgroundImage")));
            this.gunaGradientPanel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.gunaGradientPanel1.Controls.Add(this.label7);
            this.gunaGradientPanel1.Controls.Add(this.lblVaccin);
            this.gunaGradientPanel1.Controls.Add(this.label2);
            this.gunaGradientPanel1.Controls.Add(this.lblQuanra);
            this.gunaGradientPanel1.Controls.Add(this.label5);
            this.gunaGradientPanel1.Controls.Add(this.lblDisco);
            this.gunaGradientPanel1.Controls.Add(this.label3);
            this.gunaGradientPanel1.Controls.Add(this.lbldeath);
            this.gunaGradientPanel1.Controls.Add(this.label1);
            this.gunaGradientPanel1.Dock = System.Windows.Forms.DockStyle.Right;
            this.gunaGradientPanel1.GradientColor1 = System.Drawing.SystemColors.Highlight;
            this.gunaGradientPanel1.GradientColor2 = System.Drawing.Color.White;
            this.gunaGradientPanel1.GradientColor3 = System.Drawing.Color.White;
            this.gunaGradientPanel1.GradientColor4 = System.Drawing.Color.White;
            this.gunaGradientPanel1.Location = new System.Drawing.Point(501, 0);
            this.gunaGradientPanel1.Name = "gunaGradientPanel1";
            this.gunaGradientPanel1.Size = new System.Drawing.Size(158, 344);
            this.gunaGradientPanel1.TabIndex = 0;
            this.gunaGradientPanel1.Text = "gunaGradientPanel1";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Bernard MT Condensed", 14.25F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(3, 26);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(155, 22);
            this.label7.TabIndex = 0;
            this.label7.Text = "Covid-19 Statistics";
            // 
            // lblVaccin
            // 
            this.lblVaccin.AutoSize = true;
            this.lblVaccin.BackColor = System.Drawing.Color.Transparent;
            this.lblVaccin.Font = new System.Drawing.Font("Bernard MT Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVaccin.Location = new System.Drawing.Point(72, 302);
            this.lblVaccin.Name = "lblVaccin";
            this.lblVaccin.Size = new System.Drawing.Size(37, 16);
            this.lblVaccin.TabIndex = 0;
            this.lblVaccin.Text = "00000";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Bernard MT Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(46, 283);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "No. of Vaccinated";
            // 
            // lblQuanra
            // 
            this.lblQuanra.AutoSize = true;
            this.lblQuanra.BackColor = System.Drawing.Color.Transparent;
            this.lblQuanra.Font = new System.Drawing.Font("Bernard MT Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQuanra.Location = new System.Drawing.Point(72, 245);
            this.lblQuanra.Name = "lblQuanra";
            this.lblQuanra.Size = new System.Drawing.Size(25, 16);
            this.lblQuanra.TabIndex = 0;
            this.lblQuanra.Text = "000";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Bernard MT Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(44, 219);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(94, 16);
            this.label5.TabIndex = 0;
            this.label5.Text = "Quarantined Rate";
            // 
            // lblDisco
            // 
            this.lblDisco.AutoSize = true;
            this.lblDisco.BackColor = System.Drawing.Color.Transparent;
            this.lblDisco.Font = new System.Drawing.Font("Bernard MT Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDisco.Location = new System.Drawing.Point(72, 184);
            this.lblDisco.Name = "lblDisco";
            this.lblDisco.Size = new System.Drawing.Size(25, 16);
            this.lblDisco.TabIndex = 0;
            this.lblDisco.Text = "000";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Bernard MT Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(44, 152);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(79, 16);
            this.label3.TabIndex = 0;
            this.label3.Text = "Discovery Rate";
            // 
            // lbldeath
            // 
            this.lbldeath.AutoSize = true;
            this.lbldeath.BackColor = System.Drawing.Color.Transparent;
            this.lbldeath.Font = new System.Drawing.Font("Bernard MT Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbldeath.Location = new System.Drawing.Point(72, 110);
            this.lbldeath.Name = "lbldeath";
            this.lbldeath.Size = new System.Drawing.Size(25, 16);
            this.lbldeath.TabIndex = 0;
            this.lbldeath.Text = "000";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Bernard MT Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(52, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Death Rate";
            // 
            // gunaButton1
            // 
            this.gunaButton1.AnimationHoverSpeed = 0.07F;
            this.gunaButton1.AnimationSpeed = 0.03F;
            this.gunaButton1.BackColor = System.Drawing.Color.Transparent;
            this.gunaButton1.BaseColor = System.Drawing.SystemColors.Highlight;
            this.gunaButton1.BorderColor = System.Drawing.Color.Black;
            this.gunaButton1.DialogResult = System.Windows.Forms.DialogResult.None;
            this.gunaButton1.FocusedColor = System.Drawing.Color.Empty;
            this.gunaButton1.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.gunaButton1.ForeColor = System.Drawing.Color.White;
            this.gunaButton1.Image = ((System.Drawing.Image)(resources.GetObject("gunaButton1.Image")));
            this.gunaButton1.ImageSize = new System.Drawing.Size(20, 20);
            this.gunaButton1.Location = new System.Drawing.Point(7, 302);
            this.gunaButton1.Name = "gunaButton1";
            this.gunaButton1.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.gunaButton1.OnHoverBorderColor = System.Drawing.Color.Black;
            this.gunaButton1.OnHoverForeColor = System.Drawing.Color.White;
            this.gunaButton1.OnHoverImage = null;
            this.gunaButton1.OnPressedColor = System.Drawing.Color.Black;
            this.gunaButton1.Radius = 10;
            this.gunaButton1.Size = new System.Drawing.Size(90, 30);
            this.gunaButton1.TabIndex = 1;
            this.gunaButton1.Text = "EXIT";
            this.gunaButton1.TextOffsetX = 5;
            this.gunaButton1.Click += new System.EventHandler(this.gunaButton1_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Location = new System.Drawing.Point(12, 26);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(483, 65);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "ID Information";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(6, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(316, 39);
            this.label4.TabIndex = 0;
            this.label4.Text = "Please make sure you input the correct Identity Number\r\nof Republic of South Afri" +
    "ca. \r\nIf your are not Permanet Citizen Please use your Passport Number\r\n";
            // 
            // txtID
            // 
            this.txtID.BackColor = System.Drawing.Color.Transparent;
            this.txtID.BaseColor = System.Drawing.Color.White;
            this.txtID.BorderColor = System.Drawing.SystemColors.Highlight;
            this.txtID.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtID.FocusedBaseColor = System.Drawing.Color.White;
            this.txtID.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtID.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtID.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtID.Location = new System.Drawing.Point(124, 123);
            this.txtID.Name = "txtID";
            this.txtID.PasswordChar = '\0';
            this.txtID.Radius = 8;
            this.txtID.SelectedText = "";
            this.txtID.Size = new System.Drawing.Size(189, 30);
            this.txtID.TabIndex = 3;
            this.txtID.TextChanged += new System.EventHandler(this.txtID_TextChanged);
            this.txtID.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtID_KeyPress);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Bernard MT Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label6.Location = new System.Drawing.Point(18, 130);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(59, 16);
            this.label6.TabIndex = 4;
            this.label6.Text = "ID Number";
            // 
            // txtCellphone
            // 
            this.txtCellphone.BackColor = System.Drawing.Color.Transparent;
            this.txtCellphone.BaseColor = System.Drawing.Color.White;
            this.txtCellphone.BorderColor = System.Drawing.SystemColors.Highlight;
            this.txtCellphone.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCellphone.FocusedBaseColor = System.Drawing.Color.White;
            this.txtCellphone.FocusedBorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.txtCellphone.FocusedForeColor = System.Drawing.SystemColors.ControlText;
            this.txtCellphone.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCellphone.Location = new System.Drawing.Point(124, 165);
            this.txtCellphone.Name = "txtCellphone";
            this.txtCellphone.PasswordChar = '\0';
            this.txtCellphone.Radius = 8;
            this.txtCellphone.SelectedText = "";
            this.txtCellphone.Size = new System.Drawing.Size(189, 30);
            this.txtCellphone.TabIndex = 3;
            this.txtCellphone.TextChanged += new System.EventHandler(this.txtCellphone_TextChanged);
            this.txtCellphone.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtCellphone_KeyPress);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Bernard MT Condensed", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.SystemColors.Highlight;
            this.label8.Location = new System.Drawing.Point(18, 172);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(95, 16);
            this.label8.TabIndex = 4;
            this.label8.Text = "Cellphone Number";
            // 
            // BtnVery
            // 
            this.BtnVery.Animated = true;
            this.BtnVery.AnimationHoverSpeed = 0.07F;
            this.BtnVery.AnimationSpeed = 0.03F;
            this.BtnVery.BackColor = System.Drawing.Color.Transparent;
            this.BtnVery.BaseColor = System.Drawing.SystemColors.Highlight;
            this.BtnVery.BorderColor = System.Drawing.Color.Black;
            this.BtnVery.DialogResult = System.Windows.Forms.DialogResult.None;
            this.BtnVery.FocusedColor = System.Drawing.Color.Empty;
            this.BtnVery.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.BtnVery.ForeColor = System.Drawing.Color.White;
            this.BtnVery.Image = ((System.Drawing.Image)(resources.GetObject("BtnVery.Image")));
            this.BtnVery.ImageSize = new System.Drawing.Size(20, 20);
            this.BtnVery.Location = new System.Drawing.Point(161, 204);
            this.BtnVery.Name = "BtnVery";
            this.BtnVery.OnHoverBaseColor = System.Drawing.Color.FromArgb(((int)(((byte)(151)))), ((int)(((byte)(143)))), ((int)(((byte)(255)))));
            this.BtnVery.OnHoverBorderColor = System.Drawing.Color.Black;
            this.BtnVery.OnHoverForeColor = System.Drawing.Color.White;
            this.BtnVery.OnHoverImage = null;
            this.BtnVery.OnPressedColor = System.Drawing.Color.Black;
            this.BtnVery.Radius = 10;
            this.BtnVery.Size = new System.Drawing.Size(111, 31);
            this.BtnVery.TabIndex = 5;
            this.BtnVery.Text = "Check...";
            this.BtnVery.TextOffsetX = 5;
            this.BtnVery.Click += new System.EventHandler(this.BtnVery_Click);
            // 
            // errorProvider1
            // 
            this.errorProvider1.BlinkStyle = System.Windows.Forms.ErrorBlinkStyle.AlwaysBlink;
            this.errorProvider1.ContainerControl = this;
            // 
            // progree
            // 
            this.progree.BackColor = System.Drawing.Color.Transparent;
            this.progree.BorderColor = System.Drawing.Color.Black;
            this.progree.ColorStyle = Guna.UI.WinForms.ColorStyle.Default;
            this.progree.IdleColor = System.Drawing.SystemColors.InactiveBorder;
            this.progree.Location = new System.Drawing.Point(124, 272);
            this.progree.Name = "progree";
            this.progree.ProgressMaxColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.progree.ProgressMinColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            this.progree.Radius = 8;
            this.progree.Size = new System.Drawing.Size(210, 15);
            this.progree.Style = Guna.UI.WinForms.ProgressBarStyle.Marquee;
            this.progree.TabIndex = 6;
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.LiveSetting = System.Windows.Forms.Automation.AutomationLiveSetting.Polite;
            this.lblStatus.Location = new System.Drawing.Point(171, 256);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(16, 13);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "...";
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // InputForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(659, 344);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.progree);
            this.Controls.Add(this.BtnVery);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.txtCellphone);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.gunaButton1);
            this.Controls.Add(this.gunaGradientPanel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.Name = "InputForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vacc Very Point";
            this.Load += new System.EventHandler(this.InputForm_Load);
            this.gunaGradientPanel1.ResumeLayout(false);
            this.gunaGradientPanel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.errorProvider1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI.WinForms.GunaGradientPanel gunaGradientPanel1;
        private Guna.UI.WinForms.GunaButton gunaButton1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label lblVaccin;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label lblQuanra;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblDisco;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lbldeath;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Label label4;
        private Guna.UI.WinForms.GunaTextBox txtID;
        private System.Windows.Forms.Label label6;
        private Guna.UI.WinForms.GunaTextBox txtCellphone;
        private System.Windows.Forms.Label label8;
        private Guna.UI.WinForms.GunaButton BtnVery;
        private System.Windows.Forms.ErrorProvider errorProvider1;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer timer1;
        public Guna.UI.WinForms.GunaProgressBar progree;
    }
}