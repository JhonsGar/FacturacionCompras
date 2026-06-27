using System;
using System.Drawing;
using System.Windows.Forms;
using FacturacionCompras.Controls;
using FacturacionCompras.Forms;

namespace FacturacionCompras
{
    public partial class Form1 : Form
    {
        private Form? formularioActivo;

        public Form1()
        {
            InitializeComponent();
            MostrarDashboard();
            this.AcceptButton = btnSalir;
        }

        public void MostrarDashboard()
        {
            CerrarFormularioActivo();
            var dashboard = new DashboardControl
            {
                Dock = DockStyle.Fill
            };
            panelContenido.Controls.Clear();
            panelContenido.Controls.Add(dashboard);
            formularioActivo = null;
        }

        private void CargarFormulario(Form form)
        {
            CerrarFormularioActivo();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            form.Visible = true;
            panelContenido.Controls.Clear();
            panelContenido.Controls.Add(form);
            formularioActivo = form;
            form.Resize += (s, e) => { form.Refresh(); };
        }

        private void CerrarFormularioActivo()
        {
            if (formularioActivo != null)
            {
                panelContenido.Controls.Remove(formularioActivo);
                formularioActivo.Dispose();
                formularioActivo = null;
            }
        }

        // ========== EVENTOS DE LOS BOTONES DEL MENÚ ==========

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            MostrarDashboard();
            ResaltarBoton(btnDashboard);
        }

        private void btnProductos_Click(object sender, EventArgs e)
        {
            var frm = new FrmProductos
            {
                OnSalir = MostrarDashboard
            };
            CargarFormulario(frm);
            ResaltarBoton(btnProductos);
        }

        private void btnPrecios_Click(object sender, EventArgs e)
        {
            var frm = new FrmPrecios
            {
                OnSalir = MostrarDashboard
            };
            CargarFormulario(frm);
            ResaltarBoton(btnPrecios);
        }

        private void btnProveedores_Click(object sender, EventArgs e)
        {
            var frm = new FrmProveedores
            {
                OnSalir = MostrarDashboard
            };
            CargarFormulario(frm);
            ResaltarBoton(btnProveedores);
        }

        private void btnInventarioGeneral_Click(object sender, EventArgs e)
        {
            var frm = new FrmProductos
            {
                OnSalir = MostrarDashboard
            };
            CargarFormulario(frm);
            ResaltarBoton(btnInventarioGeneral);
            frm.CargarProductos(soloInventario: true);
        }

        private void btnRRHH_Click(object sender, EventArgs e)
        {
            var frm = new FrmEmpleados();
            frm.OnSalir = MostrarDashboard;
            CargarFormulario(frm);
            ResaltarBoton(btnRRHH);
        }

        private void btnPresupuesto_Click(object sender, EventArgs e)
        {
            var frm = new FrmProyectos();
            frm.OnSalir = MostrarDashboard;
            CargarFormulario(frm);
            ResaltarBoton(btnPresupuesto);
        }

        private void btnAvanceObra_Click(object sender, EventArgs e)
        {
            var frm = new FrmAvanceObra();
            frm.OnSalir = MostrarDashboard;
            CargarFormulario(frm);
            ResaltarBoton(btnAvanceObra);
        }

        private void btnEquipos_Click(object sender, EventArgs e)
        {
            var frm = new FrmEquipos();
            frm.OnSalir = MostrarDashboard;
            CargarFormulario(frm);
            ResaltarBoton(btnEquipos);
        }

        private void btnHerramientas_Click(object sender, EventArgs e)
        {
            var frm = new FrmHerramientas();
            frm.OnSalir = MostrarDashboard;
            CargarFormulario(frm);
            ResaltarBoton(btnHerramientas);
        }

        private void btnCompras_Click(object sender, EventArgs e)
        {
            var frm = new FrmListadoFacturas();
            frm.OnSalir = MostrarDashboard;
            frm.AbrirPagos = (facturaId, numeroFactura) =>
            {
                var frmPagos = new FrmPagos(facturaId, numeroFactura);
                frmPagos.OnSalir = MostrarDashboard;
                CargarFormulario(frmPagos);
            };
            CargarFormulario(frm);
            ResaltarBoton(btnCompras);
        }

        private void btnPagos_Click(object sender, EventArgs e)
        {
            var frm = new FrmPagos();
            frm.OnSalir = MostrarDashboard;
            CargarFormulario(frm);
            ResaltarBoton(btnPagos);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ResaltarBoton(Button botonSeleccionado)
        {
            foreach (Control ctrl in panelLateral.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.BackColor = Color.Transparent;
                    btn.ForeColor = Color.White;
                    btn.Font = new Font("Segoe UI", 10, FontStyle.Regular);
                }
            }
            botonSeleccionado.BackColor = Color.SteelBlue;
            botonSeleccionado.ForeColor = Color.White;
            botonSeleccionado.Font = new Font("Segoe UI", 10, FontStyle.Bold);
        }
    }
}