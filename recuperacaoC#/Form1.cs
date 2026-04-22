/*
 * Created by SharpDevelop.
 * User: samua
 * Date: 22/04/2026
 * Time: 17:59
 * 
 * To change this template use Tools | Options | Coding | Edit Standard Headers.
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace recuperacaoC_
{
	/// <summary>
	/// Description of Form1.
	/// </summary>
	public partial class Form1 : Form
	{
		string nomeRecebido;
		string cpfRecebido;
		string temaRecebido;
		
		public Form1(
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
			nomeRecebido = nome;
			cpfRecebido = cpf;
			temaRecebido = tema;
			
			lblNome.Text = "Nome   " + nomeRecebido;
			lblCPF.Text = "CPF   " + cpfRecebido;
			if(temaRecebido == "Escuro")
			{
				BackColor = Color.DarkGray;
				ForeColor = Color.White;
				btnSair.BackColor = SystemColors.ControlDarkDark;
				btnSair.ForeColor = Color.White;
			}
			else
			{
				BackColor = Color.White;
				ForeColor = Color.Black;
			}
		}
		void BtnSairClick(object sender, EventArgs e)
		{
			MainForm janela = new MainForm(nomeRecebido, cpfRecebido, temaRecebido);
			janela.Show();
			this.Hide();
		}
	}
}
