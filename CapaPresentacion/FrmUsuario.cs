using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ComponentFactory.Krypton.Toolkit;
using CapaDatos;
using CapaLogica;

namespace CapaPresentacion
{
    public partial class FrmUsuario : KryptonForm
    {
        CD_Usuarios cd_usuarios = new CD_Usuarios();
        CL_Usuarios cl_Usuarios = new CL_Usuarios();

        public void MtdMuestraDatosDGV()
        {
            DataTable dtUsuarios = cd_usuarios.MtdConsultarUsuarios();
            dgvUsuarios.DataSource = dtUsuarios;
        }


        public FrmUsuario()
        {
            InitializeComponent();
        }

        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (
                string.IsNullOrEmpty(cboxCodigoRol.Text) ||
                string.IsNullOrEmpty(cboxCodigoEmpleado.Text) ||
                string.IsNullOrEmpty(txtNombreUsuario.Text) ||
                string.IsNullOrEmpty(txtClave.Text) ||
                string.IsNullOrEmpty(cboxEstado.Text)
                )
            {
                MessageBox.Show("Por favor, complete todos los campos requeridos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                //Capturar datos del formulario
                int CodigoRol = Convert.ToInt32(cboxCodigoRol.Text);
                int CodigoEmpleado = Convert.ToInt32(cboxCodigoEmpleado.Text);
                string NombreUsuario = txtNombreUsuario.Text;
                double Clave = Convert.ToInt32(txtClave.Text);
                string Estado = cboxEstado.Text;

                // Enviar datos a la capa de datos
                try
                {
                    cd_usuarios.MtdAgregarUsuarios(CodigoRol, CodigoEmpleado, NombreUsuario, Clave, Estado);
                    MessageBox.Show("Empleado agregado correctamente.", "Éxitooooo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MtdMuestraDatosDGV();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvUsuarios_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var FilaSeleccionada = dgvUsuarios.SelectedRows[0];

            if (FilaSeleccionada.Index == dgvUsuarios.Rows.Count - 1)
            {
                MessageBox.Show("Seleccione una fila valida, por favor,", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            else
            {
                txtCodigoUsuario.Text = FilaSeleccionada.Cells[0].Value.ToString();
                cboxCodigoRol.Text = FilaSeleccionada.Cells[1].Value.ToString();
                cboxCodigoEmpleado.Text = FilaSeleccionada.Cells[2].Value.ToString();
                txtNombreUsuario.Text = FilaSeleccionada.Cells[3].Value.ToString();
                txtClave.Text = FilaSeleccionada.Cells[4].Value.ToString();
                cboxEstado.Text = FilaSeleccionada.Cells[5].Value.ToString();
            }
        }

        private void FrmUsuario_Load(object sender, EventArgs e)
        {
            MtdMuestraDatosDGV();
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            if (
                string.IsNullOrEmpty(txtCodigoUsuario.Text) ||
                string.IsNullOrEmpty(cboxCodigoRol.Text) ||
                string.IsNullOrEmpty(cboxCodigoEmpleado.Text) ||
                string.IsNullOrEmpty(txtNombreUsuario.Text) ||
                string.IsNullOrEmpty(txtClave.Text) ||
                string.IsNullOrEmpty(cboxEstado.Text)
                )
            {
                MessageBox.Show("Por favor, complete todos los campos requeridos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                //Capturar datos del formulario
                int CodigoUsuario = Convert.ToInt32(txtCodigoUsuario.Text);
                int CodigoRol = Convert.ToInt32(cboxCodigoRol.Text);
                int CodigoEmpleado = Convert.ToInt32(cboxCodigoEmpleado.Text);
                string NombreUsuario = txtNombreUsuario.Text;
                double Clave = Convert.ToInt32(txtClave.Text);
                string Estado = cboxEstado.Text;

                // Enviar datos a la capa de datos
                try
                {
                    cd_usuarios.MtdEditarUsuarios(CodigoUsuario, CodigoRol, CodigoEmpleado, NombreUsuario, Clave, Estado);
                    MessageBox.Show("Empleado agregado correctamente.", "Éxitooooo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MtdMuestraDatosDGV();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }


            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (
                 string.IsNullOrEmpty(txtCodigoUsuario.Text)
                 )
            {
                MessageBox.Show("Por favor, seleccione un Empleado a eliminar", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                //Capturar datos del formulario
                int Codigo = Convert.ToInt32(txtCodigoUsuario.Text);

                // Enviar datos a la capa de datos
                try
                {
                    cd_usuarios.MtdEliminarUsuarios(Codigo);
                    MessageBox.Show("Empleado eliminado correctamente.", "Éxitooooo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    MtdMuestraDatosDGV();
                    LimpiarCampos();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void LimpiarCampos()
        {
            txtCodigoUsuario.Clear();
            cboxCodigoRol.SelectedIndex = -1;
            cboxCodigoEmpleado.SelectedIndex = -1;
            txtNombreUsuario.Clear();
            txtClave.Clear();
            cboxEstado.SelectedIndex = -1;
        }

    }
}
