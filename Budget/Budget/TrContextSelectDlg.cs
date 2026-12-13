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
    public partial class TrContextSelectDlg : Form
    {
        public string SelectedTrContext => comboTrContext.SelectedValue as string;

        public TrContextSelectDlg()
        {
            InitializeComponent();

            // In Design mode?
            if (System.Diagnostics.Process.GetCurrentProcess().ProcessName == "devenv")
                return;

            comboTrContext.DataSource = Program.LookupTableSet.MainDataSet.TransacContext;
            comboTrContext.ValueMember = "ContextID";
            comboTrContext.DisplayMember = "CodeAndName";
        }

        private void TrContextSelectDlg_Shown(object sender, EventArgs e)
        {
            comboTrContext.Select();
            comboTrContext.DroppedDown = true;
        }
    }
}
