using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace abm
{
    public partial class Form1 : Form
    {
        GestorUsuarios socios = new GestorUsuarios();
        public Form1()
        {
            InitializeComponent();
            this.dgvUsuarios.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            CargarDatos();
        }

        private void btnAlta_Click(object sender, EventArgs e)
        {
            if (socios.validarDatos(txtDNI.Text, txtNombre.Text, txtApellido.Text, txtCategoria.Text, txtDeuda.Text,dtNacimiento.Value,"A"))
            {
                Usuario nuevoUsuario = new Usuario($"{txtDNI.Text}, {txtNombre.Text}, {txtApellido.Text},{txtCategoria.Text},{txtDeuda.Text},{dtNacimiento.Text}");
                socios.alta( nuevoUsuario );
                CargarDatos();
            }
            else 
            {
                MessageBox.Show("Campos invalidos");
            }
            //LimpiarCampos();
        }

        private void CargarDatos()
        {
            this.dgvUsuarios.DataSource = null;
            this.dgvUsuarios.DataSource = socios.listar();
        }
        private void LimpiarCampos() 
        {
            txtDNI.Text = " ";
            txtNombre.Text = " ";
            txtApellido.Text = " ";
            txtCategoria.Text = " ";
            txtDeuda.Text = " ";
            dtNacimiento.Value = DateTime.Now;
            txtDNI.Focus();
        }

        private void btnBaja_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count != 1)
            {
                MessageBox.Show("debe elegir un registro");
            }
            else
            {
                Usuario usuarioBaja = (Usuario)dgvUsuarios.SelectedRows[0].DataBoundItem;
                Console.WriteLine(usuarioBaja);
                socios.baja(usuarioBaja);
                CargarDatos();
            }
            LimpiarCampos();
        }

        private void btnModif_Click(object sender, EventArgs e)
        {
            if (dgvUsuarios.SelectedRows.Count != 1 && socios.validarDatos(txtDNI.Text, txtNombre.Text, txtApellido.Text, txtCategoria.Text, txtDeuda.Text, dtNacimiento.Value, "M"))
            {
                MessageBox.Show("debe elegir un registro");
            }
            else
            {
                Usuario usuarioMod = new Usuario($"{txtDNI.Text}, {txtNombre.Text}, {txtApellido.Text},{txtCategoria.Text},{txtDeuda.Text},{dtNacimiento.Text}");
                Console.WriteLine(usuarioMod);
                socios.modificar(usuarioMod);
                CargarDatos();
            }
            LimpiarCampos();

        }

        private void btnOrdenar_Click(object sender, EventArgs e)
        {
            socios.ordenar("a");
            CargarDatos();

        }

        private void btnCorteControl_Click(object sender, EventArgs e)
        {
            socios.ordenar("b");
            CargarDatosControl();
        }

        private void CargarDatosControl() 
        {
            this.dgvUsuarios.DataSource = null;
            this.dgvUsuarios.DataSource = socios.corteControl();
        }
    }
}
