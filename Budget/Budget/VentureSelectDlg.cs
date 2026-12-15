using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Budget
{
    public partial class VentureSelectDlg : Form
    {
        public string SelectedVenture => comboVenture.SelectedValue as string;

        public VentureSelectDlg()
        {
            InitializeComponent();

            // In Design mode?
            if (System.Diagnostics.Process.GetCurrentProcess().ProcessName == "devenv")
                return;

            comboVenture.DataSource = Program.LookupTableSet.MainDataSet.Venture;
            comboVenture.ValueMember = "VentureID";
            comboVenture.DisplayMember = "CodeAndName";
        }

        private void VentureSelectDlg_Shown(object sender, EventArgs e)
        {
            comboVenture.Select();
            comboVenture.DroppedDown = true;
        }
    }
}
