/*
 * Creado por SharpDevelop.
 * Usuario: lopza
 * Fecha: 08/12/2026
 * Hora: 05:39 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace Programa_Final
{
	/// <summary>
	/// Description of frmGestionar.
	/// </summary>
	public partial class frmGestionar : Form
	{
		// Nombre exacto de mi base de datos en bin\Debug
	    private string cadenaConexion=@"Provider=Microsoft.Jet.OLEDB.4.0;Data Source=" + Application.StartupPath + @"\Usuarios.mdb;";
		public frmGestionar()
		{
			InitializeComponent();
			this.Load += FrmGestionarLoad;
		}
		
		void FrmGestionarLoad(object sender, EventArgs e)
		{
			CargarDatos();
		}

		// Mostrar todos los registros en el DataGridView
		private void CargarDatos()
		{
			string rutaArchivo = Application.StartupPath + @"\Usuarios.mdb;";
			
//			if (!System.IO.File.Exists(rutaArchivo))
//			{
//				MessageBox.Show("El programa busca el archivo aquí, pero NO está:\n\n" + rutaArchivo, "Falta el archivo");
//				return;
//			}

			try
			{
				using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
				{
					string consulta = "SELECT * FROM Usuarios";
					OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion);
					DataTable tabla = new DataTable();
					adaptador.Fill(tabla);
					
					dgvDatos.Visible = true;
					dgvDatos.AutoGenerateColumns = true;
					dgvDatos.DataSource = null;
					dgvDatos.DataSource = tabla;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al cargar datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		
		void BtnGuardarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtUsuario.Text) || string.IsNullOrWhiteSpace(txtContrasena.Text))
			{
				MessageBox.Show("Por favor, llena los campos Usuario y Contraseña.", "Campos vacíos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
				{
					conexion.Open();
					string consulta = "INSERT INTO Usuarios (Usuario, Clave, [Especialidad y Grado], Matricula) VALUES (@usu, @cla, @esp, @mat)";
					OleDbCommand comando = new OleDbCommand(consulta, conexion);
					comando.Parameters.AddWithValue("@usu", txtUsuario.Text);
					comando.Parameters.AddWithValue("@cla", txtContrasena.Text);
					comando.Parameters.AddWithValue("@esp", txtEspecialidad.Text);
					comando.Parameters.AddWithValue("@mat", txtMatricula.Text);

					comando.ExecuteNonQuery();
					MessageBox.Show("Usuario guardado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
					CargarDatos();
					LimpiarCampos();
				}
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error al guardar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
		}
		}
		void BtnActualizarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtID.Text))
			{
				MessageBox.Show("Selecciona un usuario de la tabla para actualizar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			try
			{
				using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
				{
					conexion.Open();
					string consulta = "INSERT INTO Usuarios (Usuario, Clave, [Especialidad y Grado], Matricula) VALUES (@usu, @cla, @esp, @mat)";
					OleDbCommand comando = new OleDbCommand(consulta, conexion);
					comando.Parameters.AddWithValue("@usu", txtUsuario.Text);
					comando.Parameters.AddWithValue("@cla", txtContrasena.Text);
					comando.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text));

					comando.ExecuteNonQuery();
					MessageBox.Show("Usuario actualizado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
					CargarDatos();
					LimpiarCampos();
				}
			}
		    catch (Exception ex)
			{
				MessageBox.Show("Error al actualizar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		
		void BtnEliminarClick(object sender, EventArgs e)
		{
			if (string.IsNullOrWhiteSpace(txtID.Text))
			{
				MessageBox.Show("Selecciona un usuario de la tabla para eliminar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
				return;
			}

			DialogResult confirmar = MessageBox.Show("¿Estás seguro de eliminar este usuario?", "Confirmar eliminación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
			if (confirmar == DialogResult.Yes)
			{
				try
				{
					using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
					{
						conexion.Open();
						string consulta = "DELETE FROM Usuarios WHERE IdUsuarios = @id";
						OleDbCommand comando = new OleDbCommand(consulta, conexion);
						comando.Parameters.AddWithValue("@id", Convert.ToInt32(txtID.Text));

						comando.ExecuteNonQuery();
						MessageBox.Show("Usuario eliminado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
						CargarDatos();
						LimpiarCampos();
					}
				}
				catch (Exception ex)
				{
					MessageBox.Show("Error al eliminar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
				}
			}
		}
		
		void BtnLimpiarClick(object sender, EventArgs e)
		{
			LimpiarCampos();
		}
		private void LimpiarCampos()
		{
			txtID.Clear();
			txtUsuario.Clear();
			txtContrasena.Clear();
			txtBuscar.Clear();
			txtEspecialidad.Clear();
			txtMatricula.Clear();
			
			MessageBox.Show("Campos limpiados exitosamente.", "Limpiar campos", MessageBoxButtons.OK, MessageBoxIcon.Information);
		}
		void BtnBuscarClick(object sender, EventArgs e)
		{
			try
			{
				using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
				{
					string consulta = "SELECT * FROM Usuarios WHERE Usuario LIKE @busqueda";
					OleDbDataAdapter adaptador = new OleDbDataAdapter(consulta, conexion);
					adaptador.SelectCommand.Parameters.AddWithValue("@busqueda", "%" + txtBuscar.Text + "%");

					DataTable tabla = new DataTable();
					adaptador.Fill(tabla);
					dgvDatos.DataSource = tabla;
				}
			}
			catch (Exception ex)
			{
				MessageBox.Show("Error al buscar: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
			}
		}
		
		private void DgvDatosCellClick(object sender, DataGridViewCellEventArgs e)
		{
		    try
		    {
		       if (e.RowIndex >= 0)
				{
				    DataGridViewRow fila = dgvDatos.Rows[e.RowIndex];
				
				    txtID.Text = (fila.Cells[0].Value != null && fila.Cells[0].Value != DBNull.Value)
				        ? fila.Cells[0].Value.ToString()
				        : string.Empty;
				
				    txtUsuario.Text = (fila.Cells[1].Value != null && fila.Cells[1].Value != DBNull.Value)
				        ? fila.Cells[1].Value.ToString()
				        : string.Empty;
				
				    txtContrasena.Text = (fila.Cells[2].Value != null && fila.Cells[2].Value != DBNull.Value)
				        ? fila.Cells[2].Value.ToString()
				        : string.Empty;
				    
				}

		    }
		    catch (Exception ex)
		    {
		        MessageBox.Show("Error al seleccionar fila: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
		    }

		}
		
		void BtnAgregarClick(object sender, EventArgs e)
		{
		    if (string.IsNullOrWhiteSpace(txtID.Text) || 
		        string.IsNullOrWhiteSpace(txtEspecialidad.Text) || 
		        string.IsNullOrWhiteSpace(txtUsuario.Text) || 
		        string.IsNullOrWhiteSpace(txtContrasena.Text) ||
		        string.IsNullOrWhiteSpace(txtMatricula.Text))
		    {
		        MessageBox.Show("Por favor, llena todos los campos antes de agregar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
		        return;
		    }
		

		    string cadenaConexion = @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=TuBaseDeDatos.accdb;";

		    string consulta = "INSERT INTO Alumnos (ID, Especialidad, Usuario, Contrasena, Matricula) VALUES (@id, @esp, @usu, @pass, @matr)";
		
		    try
		    {
		        using (OleDbConnection conexion = new OleDbConnection(cadenaConexion))
		        {
		            conexion.Open();
		            using (OleDbCommand comando = new OleDbCommand(consulta, conexion))
		            {

		                comando.Parameters.AddWithValue("@id", txtID.Text);
		                comando.Parameters.AddWithValue("@esp", txtEspecialidad.Text);
		                comando.Parameters.AddWithValue("@usu", txtUsuario.Text);
		                comando.Parameters.AddWithValue("@pass", txtContrasena.Text);
		                comando.Parameters.AddWithValue("@matr", txtMatricula.Text);
		
		     
		                comando.ExecuteNonQuery();
		            }
		        }
		
		        MessageBox.Show("Alumno agregado correctamente.", "Éxito", MessageBoxButtons.OK, MessageBoxIcon.Information);
		
		        txtID.Clear();
		        txtEspecialidad.Clear();
		        txtUsuario.Clear();
		        txtContrasena.Clear();
		        txtMatricula.Clear();
		        
		     
		    }
		    catch (Exception ex)
		    {
		        MessageBox.Show("Error al guardar en la base de datos: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
		    }
		}
	}
}
