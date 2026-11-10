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
    public partial class ViewTripItemizedForm : Form
    {
        string _TrType;

        public ViewTripItemizedForm()
        {
            InitializeComponent();
        }

        public void Initialize(string trType)
        {
            _TrType = trType;
        }

        private void ViewTripItemizedForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mainDataSet.ViewBudget' table. You can move, or remove it, as needed.
            this.viewBudgetTableAdapter.FillBy(this.mainDataSet.ViewBudget, _TrType);

        }
    }
}
