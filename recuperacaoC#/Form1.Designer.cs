/*
 * Created by SharpDevelop.
 * User: samua
 * Date: 22/04/2026
 * Time: 17:59
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
namespace recuperacaoC_
{
	partial class Form1
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		private System.Windows.Forms.Label lblTitulo;
		private System.Windows.Forms.Label lblNome;
		private System.Windows.Forms.Label lblCPF;
		private System.Windows.Forms.Button btnSair;
		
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
			this.lblTitulo = new System.Windows.Forms.Label();
			this.lblNome = new System.Windows.Forms.Label();
			this.lblCPF = new System.Windows.Forms.Label();
			this.btnSair = new System.Windows.Forms.Button();
			this.SuspendLayout();
			// 
			// lblTitulo
			// 
			this.lblTitulo.Anchor = System.Windows.Forms.AnchorStyles.Top;
			this.lblTitulo.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblTitulo.Location = new System.Drawing.Point(339, 59);
			this.lblTitulo.Name = "lblTitulo";
			this.lblTitulo.Size = new System.Drawing.Size(97, 41);
			this.lblTitulo.TabIndex = 0;
			this.lblTitulo.Text = "Perfil";
			this.lblTitulo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblNome
			// 
			this.lblNome.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lblNome.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNome.Location = new System.Drawing.Point(232, 177);
			this.lblNome.Name = "lblNome";
			this.lblNome.Size = new System.Drawing.Size(319, 30);
			this.lblNome.TabIndex = 1;
			this.lblNome.Text = "Nome:";
			this.lblNome.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblCPF
			// 
			this.lblCPF.Anchor = System.Windows.Forms.AnchorStyles.None;
			this.lblCPF.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblCPF.Location = new System.Drawing.Point(232, 248);
			this.lblCPF.Name = "lblCPF";
			this.lblCPF.Size = new System.Drawing.Size(319, 30);
			this.lblCPF.TabIndex = 1;
			this.lblCPF.Text = "CPF:";
			this.lblCPF.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// btnSair
			// 
			this.btnSair.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
			this.btnSair.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
			this.btnSair.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.btnSair.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
			this.btnSair.Location = new System.Drawing.Point(232, 386);
			this.btnSair.Name = "btnSair";
			this.btnSair.Size = new System.Drawing.Size(327, 46);
			this.btnSair.TabIndex = 2;
			this.btnSair.Text = "Sair";
			this.btnSair.UseVisualStyleBackColor = true;
			this.btnSair.Click += new System.EventHandler(this.BtnSairClick);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(780, 525);
			this.Controls.Add(this.btnSair);
			this.Controls.Add(this.lblCPF);
			this.Controls.Add(this.lblNome);
			this.Controls.Add(this.lblTitulo);
			this.Name = "Form1";
			this.Text = "Form1";
			this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
			this.ResumeLayout(false);

		}
	}
}
