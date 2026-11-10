namespace Budget
{
    partial class ViewTripsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.grid1 = new System.Windows.Forms.DataGridView();
            this.viewTotalsByTypeBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mainDataSetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mainDataSet = new Budget.MainDataSet();
            this.viewTotalsByTypeTableAdapter = new Budget.MainDataSetTableAdapters.ViewTotalsByTypeTableAdapter();
            this.viewBudgetBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.viewBudgetTableAdapter = new Budget.MainDataSetTableAdapters.ViewBudgetTableAdapter();
            this.trTypeDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.typeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amtDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amtAdjustedDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ColItemize = new System.Windows.Forms.DataGridViewButtonColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewTotalsByTypeBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainDataSetBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainDataSet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewBudgetBindingSource)).BeginInit();
            this.SuspendLayout();
            // 
            // grid1
            // 
            this.grid1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grid1.AutoGenerateColumns = false;
            this.grid1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.grid1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.trTypeDataGridViewTextBoxColumn,
            this.typeNameDataGridViewTextBoxColumn,
            this.amtDataGridViewTextBoxColumn,
            this.amtAdjustedDataGridViewTextBoxColumn,
            this.ColItemize});
            this.grid1.DataSource = this.viewTotalsByTypeBindingSource;
            this.grid1.Location = new System.Drawing.Point(15, 15);
            this.grid1.Margin = new System.Windows.Forms.Padding(6);
            this.grid1.Name = "grid1";
            this.grid1.RowHeadersWidth = 72;
            this.grid1.Size = new System.Drawing.Size(1216, 738);
            this.grid1.TabIndex = 1;
            this.grid1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.grid1_CellClick);
            // 
            // viewTotalsByTypeBindingSource
            // 
            this.viewTotalsByTypeBindingSource.DataMember = "ViewTotalsByType";
            this.viewTotalsByTypeBindingSource.DataSource = this.mainDataSetBindingSource;
            // 
            // mainDataSetBindingSource
            // 
            this.mainDataSetBindingSource.DataSource = this.mainDataSet;
            this.mainDataSetBindingSource.Position = 0;
            // 
            // mainDataSet
            // 
            this.mainDataSet.DataSetName = "MainDataSet";
            this.mainDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // viewTotalsByTypeTableAdapter
            // 
            this.viewTotalsByTypeTableAdapter.ClearBeforeFill = true;
            // 
            // viewBudgetBindingSource
            // 
            this.viewBudgetBindingSource.DataMember = "ViewBudget";
            this.viewBudgetBindingSource.DataSource = this.mainDataSet;
            // 
            // viewBudgetTableAdapter
            // 
            this.viewBudgetTableAdapter.ClearBeforeFill = true;
            // 
            // trTypeDataGridViewTextBoxColumn
            // 
            this.trTypeDataGridViewTextBoxColumn.DataPropertyName = "TrType";
            this.trTypeDataGridViewTextBoxColumn.HeaderText = "Trip Type Code";
            this.trTypeDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.trTypeDataGridViewTextBoxColumn.Name = "trTypeDataGridViewTextBoxColumn";
            this.trTypeDataGridViewTextBoxColumn.Width = 175;
            // 
            // typeNameDataGridViewTextBoxColumn
            // 
            this.typeNameDataGridViewTextBoxColumn.DataPropertyName = "TypeName";
            this.typeNameDataGridViewTextBoxColumn.HeaderText = "Trip Name";
            this.typeNameDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.typeNameDataGridViewTextBoxColumn.Name = "typeNameDataGridViewTextBoxColumn";
            this.typeNameDataGridViewTextBoxColumn.Width = 275;
            // 
            // amtDataGridViewTextBoxColumn
            // 
            this.amtDataGridViewTextBoxColumn.DataPropertyName = "Amt";
            dataGridViewCellStyle1.Format = "C2";
            dataGridViewCellStyle1.NullValue = null;
            this.amtDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle1;
            this.amtDataGridViewTextBoxColumn.HeaderText = "Total";
            this.amtDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.amtDataGridViewTextBoxColumn.Name = "amtDataGridViewTextBoxColumn";
            this.amtDataGridViewTextBoxColumn.Width = 175;
            // 
            // amtAdjustedDataGridViewTextBoxColumn
            // 
            this.amtAdjustedDataGridViewTextBoxColumn.DataPropertyName = "AmtAdjusted";
            dataGridViewCellStyle2.Format = "C2";
            dataGridViewCellStyle2.NullValue = null;
            this.amtAdjustedDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle2;
            this.amtAdjustedDataGridViewTextBoxColumn.HeaderText = "Total adj. for refund, credit";
            this.amtAdjustedDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.amtAdjustedDataGridViewTextBoxColumn.Name = "amtAdjustedDataGridViewTextBoxColumn";
            this.amtAdjustedDataGridViewTextBoxColumn.Width = 175;
            // 
            // ColItemize
            // 
            this.ColItemize.DataPropertyName = "TrType";
            this.ColItemize.HeaderText = "Itemized";
            this.ColItemize.MinimumWidth = 9;
            this.ColItemize.Name = "ColItemize";
            this.ColItemize.Text = "Itemized";
            this.ColItemize.Width = 175;
            // 
            // ViewTripsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1246, 768);
            this.Controls.Add(this.grid1);
            this.Name = "ViewTripsForm";
            this.Text = "Trips";
            this.Load += new System.EventHandler(this.ViewTripsForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.grid1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewTotalsByTypeBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainDataSetBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainDataSet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.viewBudgetBindingSource)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView grid1;
        private System.Windows.Forms.BindingSource mainDataSetBindingSource;
        private MainDataSet mainDataSet;
        private System.Windows.Forms.BindingSource viewTotalsByTypeBindingSource;
        private MainDataSetTableAdapters.ViewTotalsByTypeTableAdapter viewTotalsByTypeTableAdapter;
        private System.Windows.Forms.BindingSource viewBudgetBindingSource;
        private MainDataSetTableAdapters.ViewBudgetTableAdapter viewBudgetTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn trTypeDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn typeNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amtDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amtAdjustedDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewButtonColumn ColItemize;
    }
}