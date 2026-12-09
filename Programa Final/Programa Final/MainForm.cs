/*
 * Creado por SharpDevelop.
 * Usuario: oscar
 * Fecha: 08/12/2026
 * Hora: 07:17 a. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Programa_Final
{
	/// <summary>
	/// Description of MainForm.
	/// </summary>
	public partial class MainForm : Form
	{
		private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\Usuarios.mdb;";
		public MainForm()
		{
			//
			// The InitializeComponent() call is required for Windows Forms designer support.
			//
			InitializeComponent();
			
			//
			// TODO: Add constructor code after the InitializeComponent() call.
			//
		}
		
		void BtnIngresarClick(object sender, EventArgs e)
		{
			if(string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContraseña.Text))
			{
				MessageBox.Show("Por favor, ingresa el Usuario y Contraseña.","Aviso",MessageBoxButtons.OK,MessageBoxIcon.Warning);
				return;
			}
			using (OleDbConnection conn=new OleDbConnection(cadenaConexion))
			{
				try {
					conn.Open();
					string query = "SELECT COUNT(*) FROM Usuarios WHERE Usuario=? AND Clave=?";	
					using (OleDbCommand cmd=new OleDbCommand(query, conn))
					{
						cmd.Parameters.AddWithValue("@p1",txtUsuario.Text.Trim());
						cmd.Parameters.AddWithValue("@p2",txtContraseña.Text.Trim());
						int coincidencias=Convert.ToInt32(cmd.ExecuteScalar());
						if(coincidencias > 0)
						{
							MessageBox.Show("¡Bienvenido al menu, " + txtUsuario.Text +"!", "Acceso Correcto",MessageBoxButtons.OK, MessageBoxIcon.Information);
							Menu menu = new Menu();
							menu.Show();
							this.Hide();
						}
						else
						{
							MessageBox.Show("Usuario o contraseña incorrectos ", "Error de Acceso", MessageBoxButtons.OK, MessageBoxIcon.Error);
						}
					}
				} 
				catch (Exception ex)
				{
					MessageBox.Show("Error de conexion con la base de datos:\n" + ex.Message,"Error Critico", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
	}
}