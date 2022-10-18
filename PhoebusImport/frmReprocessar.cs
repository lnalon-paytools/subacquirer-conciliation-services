using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoebusImport
{
    public partial class frmReprocessar : Form
    {
     
        public DateTime _dtIni { get; set; }
        public DateTime _dtFim { get; set; }

        public bool _valid { get; set; }

        public frmReprocessar()
        {
            InitializeComponent();
            dtIni.Value = DateTime.Now.AddDays(-1);
            dtIni.MaxDate = DateTime.Now.AddDays(-1);
            dtFim.Value = DateTime.Now;
            dtFim.MaxDate = DateTime.Now;

            _valid = false;
        }

        private void dtFim_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dtIni_ValueChanged(object sender, EventArgs e)
        {

        }

        private void btnReprocessar_Click(object sender, EventArgs e)
        {
            var today = DateTime.Now.Date;
            if (dtFim.Value.Date <= dtIni.Value.Date)
            {
                MessageBox.Show("Data Final não pode ser menor ou igual a Data Inicial", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (dtIni.Value.Date >= today)
            {
                MessageBox.Show("Data Inicial não pode ser maior ou igual a hoje", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }



            _dtIni = dtIni.Value.Date;
            _dtFim = dtFim.Value.Date;
            _valid = true;

            this.Close();



        }

       
    }
}
