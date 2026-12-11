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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmGestionar));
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
			this.label1 = new System.Windows.Forms.Label();
			this.txtMatricula = new System.Windows.Forms.TextBox();
			((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).BeginInit();
			this.SuspendLayout();
			// 
			// lblId
			// 
			this.lblId.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblId.Location = new System.Drawing.Point(22, 43);
			this.lblId.Name = "lblId";
			this.lblId.Size = new System.Drawing.Size(100, 23);
			this.lblId.TabIndex = 0;
			this.lblId.Text = "ID :";
			this.lblId.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblNombre
			// 
			this.lblNombre.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblNombre.Location = new System.Drawing.Point(12, 121);
			this.lblNombre.Name = "lblNombre";
			this.lblNombre.Size = new System.Drawing.Size(123, 23);
			this.lblNombre.TabIndex = 1;
			this.lblNombre.Text = "Especialidad :";
			this.lblNombre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblUsuario
			// 
			this.lblUsuario.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblUsuario.Location = new System.Drawing.Point(12, 80);
			this.lblUsuario.Name = "lblUsuario";
			this.lblUsuario.Size = new System.Drawing.Size(100, 23);
			this.lblUsuario.TabIndex = 2;
			this.lblUsuario.Text = "Usuario :";
			this.lblUsuario.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblContraseña
			// 
			this.lblContraseña.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblContraseña.Location = new System.Drawing.Point(12, 163);
			this.lblContraseña.Name = "lblContraseña";
			this.lblContraseña.Size = new System.Drawing.Size(110, 23);
			this.lblContraseña.TabIndex = 3;
			this.lblContraseña.Text = "Contraseña :";
			this.lblContraseña.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// lblBuscar
			// 
			this.lblBuscar.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.lblBuscar.Location = new System.Drawing.Point(467, 28);
			this.lblBuscar.Name = "lblBuscar";
			this.lblBuscar.Size = new System.Drawing.Size(147, 48);
			this.lblBuscar.TabIndex = 4;
			this.lblBuscar.Text = "Buscar usuario :";
			this.lblBuscar.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// txtID
			// 
			this.txtID.BackColor = System.Drawing.Color.White;
			this.txtID.Location = new System.Drawing.Point(141, 43);
			this.txtID.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtID.Name = "txtID";
			this.txtID.ReadOnly = true;
			this.txtID.Size = new System.Drawing.Size(183, 22);
			this.txtID.TabIndex = 5;
			// 
			// txtEspecialidad
			// 
			this.txtEspecialidad.BackColor = System.Drawing.Color.White;
			this.txtEspecialidad.Location = new System.Drawing.Point(141, 123);
			this.txtEspecialidad.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtEspecialidad.Name = "txtEspecialidad";
			this.txtEspecialidad.Size = new System.Drawing.Size(298, 22);
			this.txtEspecialidad.TabIndex = 6;
			// 
			// txtUsuario
			// 
			this.txtUsuario.BackColor = System.Drawing.Color.White;
			this.txtUsuario.Location = new System.Drawing.Point(141, 82);
			this.txtUsuario.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtUsuario.Name = "txtUsuario";
			this.txtUsuario.Size = new System.Drawing.Size(298, 22);
			this.txtUsuario.TabIndex = 7;
			// 
			// txtContrasena
			// 
			this.txtContrasena.BackColor = System.Drawing.Color.White;
			this.txtContrasena.Location = new System.Drawing.Point(141, 163);
			this.txtContrasena.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtContrasena.Name = "txtContrasena";
			this.txtContrasena.Size = new System.Drawing.Size(183, 22);
			this.txtContrasena.TabIndex = 8;
			// 
			// txtBuscar
			// 
			this.txtBuscar.BackColor = System.Drawing.Color.White;
			this.txtBuscar.Location = new System.Drawing.Point(620, 43);
			this.txtBuscar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtBuscar.Name = "txtBuscar";
			this.txtBuscar.Size = new System.Drawing.Size(257, 22);
			this.txtBuscar.TabIndex = 9;
			// 
			// dgvDatos
			// 
			this.dgvDatos.BackgroundColor = System.Drawing.Color.PaleGoldenrod;
			this.dgvDatos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
			this.dgvDatos.Location = new System.Drawing.Point(34, 331);
			this.dgvDatos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.dgvDatos.Name = "dgvDatos";
			this.dgvDatos.RowTemplate.Height = 24;
			this.dgvDatos.Size = new System.Drawing.Size(812, 222);
			this.dgvDatos.TabIndex = 10;
			this.dgvDatos.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvDatosCellClick);
			//this.dgvDatos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvDatosCellContentClick);
			// 
			// btnGuardar
			// 
			this.btnGuardar.BackColor = System.Drawing.Color.OliveDrab;
			this.btnGuardar.Image = ((System.Drawing.Image)(resources.GetObject("btnGuardar.Image")));
			this.btnGuardar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnGuardar.Location = new System.Drawing.Point(620, 163);
			this.btnGuardar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnGuardar.Name = "btnGuardar";
			this.btnGuardar.Size = new System.Drawing.Size(199, 65);
			this.btnGuardar.TabIndex = 11;
			this.btnGuardar.Text = "Guardar nuevo registro";
			this.btnGuardar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnGuardar.UseVisualStyleBackColor = false;
			this.btnGuardar.Click += new System.EventHandler(this.BtnGuardarClick);
			// 
			// btnActualizar
			// 
			this.btnActualizar.BackColor = System.Drawing.Color.OliveDrab;
			this.btnActualizar.Image = ((System.Drawing.Image)(resources.GetObject("btnActualizar.Image")));
			this.btnActualizar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnActualizar.Location = new System.Drawing.Point(211, 251);
			this.btnActualizar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnActualizar.Name = "btnActualizar";
			this.btnActualizar.Size = new System.Drawing.Size(154, 65);
			this.btnActualizar.TabIndex = 12;
			this.btnActualizar.Text = "Actualizar tabla";
			this.btnActualizar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnActualizar.UseVisualStyleBackColor = false;
			this.btnActualizar.Click += new System.EventHandler(this.BtnActualizarClick);
			// 
			// btnEliminar
			// 
			this.btnEliminar.BackColor = System.Drawing.Color.OliveDrab;
			this.btnEliminar.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
			this.btnEliminar.Image = ((System.Drawing.Image)(resources.GetObject("btnEliminar.Image")));
			this.btnEliminar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnEliminar.Location = new System.Drawing.Point(31, 251);
			this.btnEliminar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnEliminar.Name = "btnEliminar";
			this.btnEliminar.Size = new System.Drawing.Size(161, 65);
			this.btnEliminar.TabIndex = 13;
			this.btnEliminar.Text = "Eliminar usuario";
			this.btnEliminar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnEliminar.UseVisualStyleBackColor = false;
			this.btnEliminar.Click += new System.EventHandler(this.BtnEliminarClick);
			// 
			// btnLimpiar
			// 
			this.btnLimpiar.BackColor = System.Drawing.Color.OliveDrab;
			this.btnLimpiar.Image = ((System.Drawing.Image)(resources.GetObject("btnLimpiar.Image")));
			this.btnLimpiar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnLimpiar.Location = new System.Drawing.Point(385, 251);
			this.btnLimpiar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnLimpiar.Name = "btnLimpiar";
			this.btnLimpiar.Size = new System.Drawing.Size(153, 65);
			this.btnLimpiar.TabIndex = 14;
			this.btnLimpiar.Text = "Limpiar campos";
			this.btnLimpiar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnLimpiar.UseVisualStyleBackColor = false;
			this.btnLimpiar.Click += new System.EventHandler(this.BtnLimpiarClick);
			// 
			// btnBuscar
			// 
			this.btnBuscar.BackColor = System.Drawing.Color.White;
			this.btnBuscar.Location = new System.Drawing.Point(685, 82);
			this.btnBuscar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnBuscar.Name = "btnBuscar";
			this.btnBuscar.Size = new System.Drawing.Size(92, 34);
			this.btnBuscar.TabIndex = 15;
			this.btnBuscar.Text = "Buscar";
			this.btnBuscar.UseVisualStyleBackColor = false;
			this.btnBuscar.Click += new System.EventHandler(this.BtnBuscarClick);
			// 
			// btnAgregar
			// 
			this.btnAgregar.BackColor = System.Drawing.Color.OliveDrab;
			this.btnAgregar.Image = ((System.Drawing.Image)(resources.GetObject("btnAgregar.Image")));
			this.btnAgregar.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
			this.btnAgregar.Location = new System.Drawing.Point(555, 251);
			this.btnAgregar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.btnAgregar.Name = "btnAgregar";
			this.btnAgregar.Size = new System.Drawing.Size(114, 65);
			this.btnAgregar.TabIndex = 16;
			this.btnAgregar.Text = "Agregar ";
			this.btnAgregar.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
			this.btnAgregar.UseVisualStyleBackColor = false;
			this.btnAgregar.Click += new System.EventHandler(this.BtnAgregarClick);
			// 
			// label1
			// 
			this.label1.Font = new System.Drawing.Font("Modern No. 20", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
			this.label1.Location = new System.Drawing.Point(12, 207);
			this.label1.Name = "label1";
			this.label1.Size = new System.Drawing.Size(110, 23);
			this.label1.TabIndex = 17;
			this.label1.Text = "Matricula :";
			this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
			// 
			// txtMatricula
			// 
			this.txtMatricula.BackColor = System.Drawing.Color.White;
			this.txtMatricula.Location = new System.Drawing.Point(141, 207);
			this.txtMatricula.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.txtMatricula.Name = "txtMatricula";
			this.txtMatricula.Size = new System.Drawing.Size(183, 22);
			this.txtMatricula.TabIndex = 18;
			this.txtMatricula.UseSystemPasswordChar = true;
			// 
			// frmGestionar
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.BackColor = System.Drawing.Color.DarkKhaki;
			this.ClientSize = new System.Drawing.Size(889, 579);
			this.Controls.Add(this.txtMatricula);
			this.Controls.Add(this.label1);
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
			this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
			this.Name = "frmGestionar";
			this.Text = "Gestion - Programa";
			this.Load += new System.EventHandler(this.FrmGestionarLoad);
			((System.ComponentModel.ISupportInitialize)(this.dgvDatos)).EndInit();
			this.ResumeLayout(false);
			this.PerformLayout();
		}
		private System.Windows.Forms.TextBox txtMatricula;
		private System.Windows.Forms.Label label1;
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
