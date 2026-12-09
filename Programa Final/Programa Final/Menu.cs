/*
 * Creado por SharpDevelop.
 * Usuario: oscar
 * Fecha: 08/12/2026
 * Hora: 07:47 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Programa_Final
{
	/// <summary>
	/// Description of Menu.
	/// </summary>
	public partial class Menu : Form
	{
		public Menu()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void ToolStripButton1Click(object sender, EventArgs e)
		{
			frmGestionar ventanaGestionar = new frmGestionar();
			ventanaGestionar.MdiParent = this;
			ventanaGestionar.Show();
			
		}
		
		void ToolStripButton2Click(object sender, EventArgs e)
		{
			frmAcercaDe ventanaAcercaDe = new frmAcercaDe();
			ventanaAcercaDe.MdiParent = this;
			ventanaAcercaDe.Show();
		}
		
		void ToolStripButton3Click(object sender, EventArgs e)
		{
			MainForm ventanaLogin = new MainForm();
		    ventanaLogin.Show();
		    this.Close();
		}
		
		void ToolStripButton4Click(object sender, EventArgs e)
		{
			Application.Exit();
		}
	}
}
