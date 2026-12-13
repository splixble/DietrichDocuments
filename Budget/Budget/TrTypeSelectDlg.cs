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
    public partial class TrTypeSelectDlg : Form
    {
        public string SelectedTrType => comboTrType.SelectedValue as string;

        public TrTypeSelectDlg()
        {
            InitializeComponent();

            // In Design mode?
            if (System.Diagnostics.Process.GetCurrentProcess().ProcessName == "devenv")
                return;

            comboTrType.DataSource = Program.LookupTableSet.MainDataSet.TransacType;
            comboTrType.ValueMember = "TrTypeID";
            comboTrType.DisplayMember = "CodeAndName";
        }

        private void TrTypeSelectDlg_Shown(object sender, EventArgs e)
        {
            comboTrType.Select();
            comboTrType.DroppedDown = true;
        }
    }
}
