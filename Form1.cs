using ConsumoEnergiaCondominio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ConsumoEnergia
{
    public partial class FormConsumo : Form
    {
        private IList<Leitura> leituras =
        new BindingList<Leitura>();
        private BindingSource leituraSource =
        new BindingSource();
        public FormConsumo()
        {
            InitializeComponent();
            leituraSource.DataSource = leituras;
            dgvLeituras.DataSource = leituraSource;
        }
        private void BtnRegistrar_Click(object sender,
        EventArgs e)
        {
            RegistraConsumo(txtCasa.Text,
            Convert.ToDouble(txtConsumo.Text));
        }
        private void RegistraConsumo(string casa,
        double consumo)
        {
