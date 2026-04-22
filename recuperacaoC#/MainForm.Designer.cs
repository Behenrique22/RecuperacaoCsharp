/*
 * Created by SharpDevelop.
 * User: samua
 * Date: 22/04/2026
 * Time: 17:47
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace recuperacaoC_
{
	partial class MainForm
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.TextBox txtNome;
		private System.Windows.Forms.Label lblNome;
		private System.Windows.Forms.Label label1;
		private System.Windows.Forms.Label lblCPF;
		private System.Windows.Forms.MaskedTextBox txtCPF;
		private System.Windows.Forms.Button btnVerify;
		private System.Windows.Forms.ComboBox cbTema;
		private System.Windows.Forms.Label lblTema;
		private System.Windows.Forms.PictureBox pictureBox1;
		
		/// <summary>
		/// Disposes resources used by the form.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose(bool disposing)
		{
			if (disposing) {
				if (components != null) {
					components.Dispose();
				}
			}
			base.Dispose(disposing);
		}
		
		/// <summary>
		/// This method is required for Windows Forms designer support.
		/// Do not change the method contents inside the source code editor. The Forms designer might
		/// not be able to load this method if it was changed manually.
		/// </summary>
		private void InitializeComponent()
		{
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
			this.txtNome = new System.Windows.Forms.TextBox();
			this.lblNome = new System.Windows.Forms.Label();
			this.label1 = new System.Windows.Forms.Label();
			this.lblCPF = new System.Windows.Forms.Label();
			this.txtCPF = new System.Windows.Forms.MaskedTextBox();
			this.btnVerify = new System.Windows.Forms.Button();
			this.cbTema = new System.Windows.Forms.ComboBox();
			this.lblTema = new System.Windows.Forms.Label();
			this.pictureBox1 = new System.Windows.Forms.PictureBox();
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
			this.SuspendLayout();
			// 
			// txtNome
			// 
			this.txtNome.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtNome.Location = new System.Drawing.Point(377, 205);
			this.txtNome.Name = "txtNome";
			this.txtNome.Size = new System.Drawing.Size(236, 20);
			this.txtNome.TabIndex = 0;
			// 
			// lblNome
			// 
			this.lblNome.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lblNome.Location = new System.Drawing.Point(377, 179);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(100, 23);
			this.lblNome.TabIndex = 1;
			this.lblNome.Text = "Nome";
			this.lblNome.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// label1
			// 
			this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(377, 19);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(136, 44);
			this.label1.TabIndex = 2;
			this.label1.Text = "Configuração";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblCPF
			// 
			this.lblCPF.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lblCPF.Location = new System.Drawing.Point(377, 228);
			this.lblCPF.Name = "lblCPF";
			this.lblCPF.Size = new System.Drawing.Size(100, 23);
			this.lblCPF.TabIndex = 1;
			this.lblCPF.Text = "CPF";
			this.lblCPF.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// txtCPF
			// 
			this.txtCPF.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.txtCPF.Location = new System.Drawing.Point(377, 255);
			this.txtCPF.Mask = "999.999.999-99";
			this.txtCPF.Name = "txtCPF";
			this.txtCPF.Size = new System.Drawing.Size(236, 20);
			this.txtCPF.TabIndex = 3;
			// 
			// btnVerify
			// 
			this.btnVerify.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
			this.btnVerify.Location = new System.Drawing.Point(377, 426);
			this.btnVerify.Name = "btnVerify";
			this.btnVerify.Size = new System.Drawing.Size(236, 41);
			this.btnVerify.TabIndex = 5;
			this.btnVerify.Text = "Vizualizar Perfil";
			this.btnVerify.UseVisualStyleBackColor = true;
			this.btnVerify.Click += new System.EventHandler(this.BtnVerifyClick);
			// 
			// cbTema
			// 
			this.cbTema.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.cbTema.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
			this.cbTema.FormattingEnabled = true;
			this.cbTema.Items.AddRange(new object[] {
			"Claro",
			"Escuro"});
			this.cbTema.Location = new System.Drawing.Point(377, 304);
			this.cbTema.Name = "cbTema";
			this.cbTema.Size = new System.Drawing.Size(236, 21);
			this.cbTema.Sorted = true;
			this.cbTema.TabIndex = 4;
			this.cbTema.Tag = "";
			// 
			// lblTema
			// 
			this.lblTema.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lblTema.Location = new System.Drawing.Point(377, 278);
			this.lblTema.Name = "lblTema";
			this.lblTema.Size = new System.Drawing.Size(100, 23);
			this.lblTema.TabIndex = 1;
			this.lblTema.Text = "Tema";
			this.lblTema.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
			// 
			// pictureBox1
			// 
			this.pictureBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
			this.pictureBox1.InitialImage = ((System.Drawing.Image)(resources.GetObject("pictureBox1.InitialImage")));
			this.pictureBox1.Location = new System.Drawing.Point(571, 25);
			this.pictureBox1.Name = "pictureBox1";
			this.pictureBox1.Size = new System.Drawing.Size(32, 32);
			this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
			this.pictureBox1.TabIndex = 6;
			this.pictureBox1.TabStop = false;
			// 
			// MainForm
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(1000, 593);
			this.Controls.Add(this.pictureBox1);
			this.Controls.Add(this.cbTema);
			this.Controls.Add(this.btnVerify);
			this.Controls.Add(this.txtCPF);
			this.Controls.Add(this.label1);
			this.Controls.Add(this.lblTema);
			this.Controls.Add(this.lblCPF);
			this.Controls.Add(this.lblNome);
			this.Controls.Add(this.txtNome);
			this.Name = "MainForm";
			this.Text = "recuperacaoC#";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();

		}
	}
}
