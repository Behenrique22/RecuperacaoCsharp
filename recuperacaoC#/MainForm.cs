/*
 * Created by SharpDevelop.
 * User: samua
 * Date: 22/04/2026
 * Time: 17:47
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace recuperacaoC_
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		public MainForm(
			string nome,
			string cpf, 
			string tema
		)
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
			txtNome.Text = nome;
			txtCPF.Text = cpf;
			cbTema.Text = tema;
		}
		void BtnVerifyClick(object sender, EventArgs e)
		{
			int credencial = 0;
			string tema = "default";
			
			string nome = txtNome.Text;
			string cpf = txtCPF.Text;
			
			if(nome == "" || nome.Length < 4)
			{
				lblNome.ForeColor = Color.Red;
				lblNome.Text = "O nome deve conter pelo menos 5 caracteres";
			}
			else
			{
				lblNome.ForeColor = SystemColors.ControlText;
				lblNome.Text = "Nome";
				credencial++;
			}
			if(!txtCPF.MaskFull)
			{
				lblCPF.ForeColor = Color.Red;
				lblCPF.Text = "Digite o CPF completo";
			}
			else
			{
				lblCPF.ForeColor = SystemColors.ControlText;
				lblCPF.Text = "CPF";
				credencial++;
			}
			if(cbTema.SelectedIndex == -1)
			{
				lblTema.ForeColor = Color.Red;
				lblTema.Text = "Selecione um tema";
			}
			else
			{
				lblTema.ForeColor = SystemColors.ControlText;
				lblTema.Text = "Tema";
				credencial++;
				tema = cbTema.Text;
			}
			if(credencial == 3)
			{
				Form1 janela = new Form1(nome, cpf, tema);
				janela.Show();
				this.Hide();
			}
		}
	}
}
