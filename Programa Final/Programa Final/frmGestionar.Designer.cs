/*
 * Creado por SharpDevelop.
 * Usuario: lopza
 * Fecha: 08/12/2026
 * Hora: 05:39 p. m.
 * 
 * Para cambiar esta plantilla use Herramientas | Opciones | Codificación | Editar Encabezados Estándar
 */
namespace Programa_Final
{
	partial class frmGestionar
	{
		/// <summary>
		/// Designer variable used to keep track of non-visual components.
		/// </summary>
		private System.ComponentModel.IContainer components = null;
		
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
			this.lblId = new System.Windows.Forms.Label();
			this.lblNombre = new System.Windows.Forms.Label();
			this.lblUsuario = new System.Windows.Forms.Label();
			this.lblContraseña = new System.Windows.Forms.Label();
			this.lblBuscar = new System.Windows.Forms.Label();
			this.txtID = new System.Windows.Forms.TextBox();
			this.txtEspecialidad = new System.Windows.Forms.TextBox();
			this.txtUsuario = new System.Windows.Forms.TextBox();
			this.txtContrasena = new System.Windows.Forms.TextBox();
			this.txtBuscar = new System.Windows.Forms.TextBox();
			this.dgvDatos = new System.Windows.Forms.DataGridView();
			this.btnGuardar = new System.Windows.Forms.Button();
			this.btnActualizar = new System.Windows.Forms.Button();
			this.btnEliminar = new System.Windows.Forms.Button();
			this.btnLimpiar = new System.Windows.Forms.Button();
			this.btnBuscar = new System.Windows.Forms.Button();
			this.btnAgregar = new System.Windows.Forms.Button();
			((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
			this.SuspendLayout();
			// 
			// lblId
			// 
			this.lblId.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblId.Location = new System.Drawing.Point(9, 22);
			this.lblId.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblId.Name = "lblId";
			this.lblId.Size = new System.Drawing.Size(75, 19);
			this.lblId.TabIndex = 0;
			this.lblId.Text = "ID:";
			// 
			// lblNombre
			// 
			this.lblNombre.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNombre.Location = new System.Drawing.Point(150, 24);
			this.lblNombre.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(92, 19);
			this.lblNombre.TabIndex = 1;
			this.lblNombre.Text = "especialidad:";
			this.lblNombre.Click += new System.EventHandler(this.LblNombreClick);
			// 
			// lblUsuario
			// 
			this.lblUsuario.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblUsuario.Location = new System.Drawing.Point(333, 22);
			this.lblUsuario.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblUsuario.Name = "lblUsuario";
			this.lblUsuario.Size = new System.Drawing.Size(75, 19);
			this.lblUsuario.TabIndex = 2;
			this.lblUsuario.Text = "Usuario:";
			// 
			// lblContraseña
			// 
			this.lblContraseña.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblContraseña.Location = new System.Drawing.Point(9, 71);
			this.lblContraseña.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblContraseña.Name = "lblContraseña";
			this.lblContraseña.Size = new System.Drawing.Size(75, 19);
			this.lblContraseña.TabIndex = 3;
			this.lblContraseña.Text = "Contraseña:";
			// 
			// lblBuscar
			// 
			this.lblBuscar.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblBuscar.Location = new System.Drawing.Point(237, 70);
			this.lblBuscar.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
			this.lblBuscar.Name = "lblBuscar";
			this.lblBuscar.Size = new System.Drawing.Size(75, 19);
			this.lblBuscar.TabIndex = 4;
			this.lblBuscar.Text = "Buscar:";
			// 
			// txtID
			// 
			this.txtID.BackColor = System.Drawing.Color.White;
			this.txtID.Location = new System.Drawing.Point(60, 22);
			this.txtID.Margin = new System.Windows.Forms.Padding(2);
			this.txtID.Name = "txtID";
			this.txtID.ReadOnly = true;
			this.txtID.Size = new System.Drawing.Size(76, 20);
			this.txtID.TabIndex = 5;
			// 
			// txtEspecialidad
			// 
			this.txtEspecialidad.BackColor = System.Drawing.Color.White;
			this.txtEspecialidad.Location = new System.Drawing.Point(236, 23);
			this.txtEspecialidad.Margin = new System.Windows.Forms.Padding(2);
			this.txtEspecialidad.Name = "txtEspecialidad";
			this.txtEspecialidad.Size = new System.Drawing.Size(76, 20);
			this.txtEspecialidad.TabIndex = 6;
			// 
			// txtUsuario
			// 
			this.txtUsuario.BackColor = System.Drawing.Color.White;
			this.txtUsuario.Location = new System.Drawing.Point(412, 21);
			this.txtUsuario.Margin = new System.Windows.Forms.Padding(2);
			this.txtUsuario.Name = "txtUsuario";
			this.txtUsuario.Size = new System.Drawing.Size(76, 20);
			this.txtUsuario.TabIndex = 7;
			// 
			// txtContrasena
			// 
			this.txtContrasena.BackColor = System.Drawing.Color.White;
			this.txtContrasena.Location = new System.Drawing.Point(89, 70);
			this.txtContrasena.Margin = new System.Windows.Forms.Padding(2);
			this.txtContrasena.Name = "txtContrasena";
			this.txtContrasena.Size = new System.Drawing.Size(88, 20);
			this.txtContrasena.TabIndex = 8;
			this.txtContrasena.UseSystemPasswordChar = true;
			// 
			// txtBuscar
			// 
			this.txtBuscar.BackColor = System.Drawing.Color.White;
			this.txtBuscar.Location = new System.Drawing.Point(306, 71);
			this.txtBuscar.Margin = new System.Windows.Forms.Padding(2);
			this.txtBuscar.Name = "txtBuscar";
			this.txtBuscar.Size = new System.Drawing.Size(97, 20);
			this.txtBuscar.TabIndex = 9;
			// 
			// dgvDatos
			// 
			this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvDatos.Location = new System.Drawing.Point(14, 170);
			this.dgvDatos.Margin = new System.Windows.Forms.Padding(2);
			this.dgvDatos.Name = "dgvDatos";
			this.dgvDatos.RowTemplate.Height = 24;
			this.dgvDatos.Size = new System.Drawing.Size(524, 150);
			this.dgvDatos.TabIndex = 10;
			this.dgvDatos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvDatosCellClick);
			// 
			// btnGuardar
			// 
			this.btnGuardar.BackColor = System.Drawing.Color.OliveDrab;
			this.btnGuardar.Location = new System.Drawing.Point(14, 121);
			this.btnGuardar.Margin = new System.Windows.Forms.Padding(2);
			this.btnGuardar.Name = "btnGuardar";
			this.btnGuardar.Size = new System.Drawing.Size(70, 30);
			this.btnGuardar.TabIndex = 11;
			this.btnGuardar.Text = "guardar";
			this.btnGuardar.UseVisualStyleBackColor = false;
			this.btnGuardar.Click += new System.EventHandler(this.BtnGuardarClick);
			// 
			// btnActualizar
			// 
			this.btnActualizar.BackColor = System.Drawing.Color.OliveDrab;
			this.btnActualizar.Location = new System.Drawing.Point(347, 122);
			this.btnActualizar.Margin = new System.Windows.Forms.Padding(2);
			this.btnActualizar.Name = "btnActualizar";
			this.btnActualizar.Size = new System.Drawing.Size(70, 31);
			this.btnActualizar.TabIndex = 12;
			this.btnActualizar.Text = "Actualizar";
			this.btnActualizar.UseVisualStyleBackColor = false;
			this.btnActualizar.Click += new System.EventHandler(this.BtnActualizarClick);
			// 
			// btnEliminar
			// 
			this.btnEliminar.BackColor = System.Drawing.Color.OliveDrab;
			this.btnEliminar.Location = new System.Drawing.Point(130, 121);
			this.btnEliminar.Margin = new System.Windows.Forms.Padding(2);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(76, 30);
			this.btnEliminar.TabIndex = 13;
			this.btnEliminar.Text = "Eliminar";
			this.btnEliminar.UseVisualStyleBackColor = false;
			this.btnEliminar.Click += new System.EventHandler(this.BtnEliminarClick);
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.BackColor = System.Drawing.Color.OliveDrab;
			this.btnLimpiar.Location = new System.Drawing.Point(237, 122);
			this.btnLimpiar.Margin = new System.Windows.Forms.Padding(2);
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.Size = new System.Drawing.Size(76, 30);
			this.btnLimpiar.TabIndex = 14;
			this.btnLimpiar.Text = "Limpiar";
			this.btnLimpiar.UseVisualStyleBackColor = false;
			this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiarClick);
			// 
			// btnBuscar
			// 
			this.btnBuscar.BackColor = System.Drawing.Color.White;
			this.btnBuscar.Location = new System.Drawing.Point(419, 65);
			this.btnBuscar.Margin = new System.Windows.Forms.Padding(2);
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.Size = new System.Drawing.Size(69, 28);
			this.btnBuscar.TabIndex = 15;
			this.btnBuscar.Text = "Buscar";
			this.btnBuscar.UseVisualStyleBackColor = false;
			this.btnBuscar.Click += new System.EventHandler(this.BtnBuscarClick);
			// 
			// btnAgregar
			// 
			this.btnAgregar.BackColor = System.Drawing.Color.OliveDrab;
			this.btnAgregar.Location = new System.Drawing.Point(450, 120);
			this.btnAgregar.Margin = new System.Windows.Forms.Padding(2);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(70, 31);
			this.btnAgregar.TabIndex = 16;
			this.btnAgregar.Text = "agregar";
			this.btnAgregar.UseVisualStyleBackColor = false;
			this.btnAgregar.Click += new System.EventHandler(this.BtnAgregarClick);
			// 
			// frmGestionar
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.DarkKhaki;
			this.ClientSize = new System.Drawing.Size(597, 345);
			this.Controls.Add(this.btnAgregar);
			this.Controls.Add(this.btnBuscar);
			this.Controls.Add(this.btnLimpiar);
			this.Controls.Add(this.btnEliminar);
			this.Controls.Add(this.btnActualizar);
			this.Controls.Add(this.btnGuardar);
			this.Controls.Add(this.dgvDatos);
			this.Controls.Add(this.txtBuscar);
			this.Controls.Add(this.txtContrasena);
			this.Controls.Add(this.txtUsuario);
			this.Controls.Add(this.txtEspecialidad);
			this.Controls.Add(this.txtID);
			this.Controls.Add(this.lblBuscar);
			this.Controls.Add(this.lblContraseña);
			this.Controls.Add(this.lblUsuario);
			this.Controls.Add(this.lblNombre);
			this.Controls.Add(this.lblId);
			this.Margin = new System.Windows.Forms.Padding(2);
			this.Name = "frmGestionar";
			this.Text = "frmGestionar";
			this.Load += new System.EventHandler(this.FrmGestionarLoad);
			((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.Button btnAgregar;
		private System.Windows.Forms.Button btnBuscar;
		private System.Windows.Forms.Button btnLimpiar;
		private System.Windows.Forms.Button btnEliminar;
		private System.Windows.Forms.Button btnActualizar;
		private System.Windows.Forms.Button btnGuardar;
		private System.Windows.Forms.DataGridView dgvDatos;
		private System.Windows.Forms.TextBox txtBuscar;
		private System.Windows.Forms.TextBox txtContrasena;
		private System.Windows.Forms.TextBox txtUsuario;
		private System.Windows.Forms.TextBox txtEspecialidad;
		private System.Windows.Forms.TextBox txtID;
		private System.Windows.Forms.Label lblBuscar;
		private System.Windows.Forms.Label lblContraseña;
		private System.Windows.Forms.Label lblUsuario;
		private System.Windows.Forms.Label lblNombre;
		private System.Windows.Forms.Label lblId;
	}
}
