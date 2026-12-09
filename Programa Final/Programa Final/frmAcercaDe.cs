/*
 * Creado por SharpDevelop.
 * Usuario: lopza
 * Fecha: 08/12/2026
 * Hora: 05:39 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Drawing;
using System.Windows.Forms;

namespace Programa_Final
{
	/// <summary>
	/// Description of frmAcercaDe.
	/// </summary>
	public partial class frmAcercaDe : Form
	{
		public frmAcercaDe()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnCerrarClick(object sender, EventArgs e)
		{
			this.Close();
		}
	}
}
