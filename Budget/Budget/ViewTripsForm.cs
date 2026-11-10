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
    public partial class ViewTripsForm : Form
    {
        public ViewTripsForm()
        {
            InitializeComponent();
        }

        private void ViewTripsForm_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'mainDataSet.ViewBudget' table. You can move, or remove it, as needed.
            this.viewBudgetTableAdapter.Fill(this.mainDataSet.ViewBudget);
            // TODO: This line of code loads data into the 'mainDataSet.ViewTotalsByType' table. You can move, or remove it, as needed.
            this.viewTotalsByTypeTableAdapter.FillTrips(this.mainDataSet.ViewTotalsByType);

        }

        private void grid1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == ColItemize.Index && e.RowIndex >= 0)
            {
                DataRowView dataRowView = viewTotalsByTypeBindingSource[e.RowIndex] as DataRowView;
                string trType = ((MainDataSet.ViewTotalsByTypeRow)dataRowView.Row).TrType;

                ViewTripItemizedForm subForm = new ViewTripItemizedForm();
                subForm.Initialize(trType);
                subForm.ShowDialog();
            }
        }
    }
}
