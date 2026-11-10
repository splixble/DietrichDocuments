namespace Budget
{
    partial class Form1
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.reportViewer1 = new Microsoft.Reporting.WinForms.ReportViewer();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.loadSourceFileToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.printPreviewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.cashPurchasesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.applyTransactionTypesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.editGroupingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.calculateAccountBalancesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.investmentsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.accountsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.refundsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.monthlyAverageExpensesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.splitConInner = new System.Windows.Forms.SplitContainer();
            this.totalsGrid = new Budget.TotalsByGroupingGrid();
            this.splitContainerCharts = new System.Windows.Forms.SplitContainer();
            this.chart1 = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.tvGroupings = new System.Windows.Forms.TreeView();
            this.splitConOuter = new System.Windows.Forms.SplitContainer();
            this.SelectorCtrl = new Budget.TransacListSelector();
            this.viewToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tripsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitConInner)).BeginInit();
            this.splitConInner.Panel1.SuspendLayout();
            this.splitConInner.Panel2.SuspendLayout();
            this.splitConInner.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.totalsGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerCharts)).BeginInit();
            this.splitContainerCharts.Panel1.SuspendLayout();
            this.splitContainerCharts.Panel2.SuspendLayout();
            this.splitContainerCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitConOuter)).BeginInit();
            this.splitConOuter.Panel1.SuspendLayout();
            this.splitConOuter.Panel2.SuspendLayout();
            this.splitConOuter.SuspendLayout();
            this.SuspendLayout();
            // 
            // reportViewer1
            // 
            this.reportViewer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.reportViewer1.LocalReport.ReportEmbeddedResource = "Budget.ReportMonthly.rdlc";
            this.reportViewer1.Location = new System.Drawing.Point(0, 0);
            this.reportViewer1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.reportViewer1.Name = "reportViewer1";
            this.reportViewer1.ServerReport.BearerToken = null;
            this.reportViewer1.Size = new System.Drawing.Size(717, 185);
            this.reportViewer1.TabIndex = 0;
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(28, 28);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileToolStripMenuItem,
            this.editToolStripMenuItem,
            this.viewToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(11, 4, 0, 4);
            this.menuStrip1.Size = new System.Drawing.Size(2558, 42);
            this.menuStrip1.TabIndex = 2;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fileToolStripMenuItem
            // 
            this.fileToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.loadSourceFileToolStripMenuItem,
            this.printPreviewToolStripMenuItem});
            this.fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            this.fileToolStripMenuItem.Size = new System.Drawing.Size(62, 34);
            this.fileToolStripMenuItem.Text = "File";
            // 
            // loadSourceFileToolStripMenuItem
            // 
            this.loadSourceFileToolStripMenuItem.Name = "loadSourceFileToolStripMenuItem";
            this.loadSourceFileToolStripMenuItem.Size = new System.Drawing.Size(315, 40);
            this.loadSourceFileToolStripMenuItem.Text = "Load Source File";
            this.loadSourceFileToolStripMenuItem.Click += new System.EventHandler(this.loadSourceFileToolStripMenuItem_Click);
            // 
            // printPreviewToolStripMenuItem
            // 
            this.printPreviewToolStripMenuItem.Name = "printPreviewToolStripMenuItem";
            this.printPreviewToolStripMenuItem.Size = new System.Drawing.Size(315, 40);
            this.printPreviewToolStripMenuItem.Text = "Print Preview";
            this.printPreviewToolStripMenuItem.Click += new System.EventHandler(this.printPreviewToolStripMenuItem_Click);
            // 
            // editToolStripMenuItem
            // 
            this.editToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.cashPurchasesToolStripMenuItem,
            this.applyTransactionTypesToolStripMenuItem,
            this.editGroupingsToolStripMenuItem,
            this.calculateAccountBalancesToolStripMenuItem,
            this.investmentsToolStripMenuItem,
            this.accountsToolStripMenuItem,
            this.refundsToolStripMenuItem,
            this.monthlyAverageExpensesToolStripMenuItem});
            this.editToolStripMenuItem.Name = "editToolStripMenuItem";
            this.editToolStripMenuItem.Size = new System.Drawing.Size(66, 34);
            this.editToolStripMenuItem.Text = "Edit";
            // 
            // cashPurchasesToolStripMenuItem
            // 
            this.cashPurchasesToolStripMenuItem.Name = "cashPurchasesToolStripMenuItem";
            this.cashPurchasesToolStripMenuItem.Size = new System.Drawing.Size(386, 40);
            this.cashPurchasesToolStripMenuItem.Text = "Cash Purchases";
            this.cashPurchasesToolStripMenuItem.Click += new System.EventHandler(this.cashPurchasesToolStripMenuItem_Click);
            // 
            // applyTransactionTypesToolStripMenuItem
            // 
            this.applyTransactionTypesToolStripMenuItem.Name = "applyTransactionTypesToolStripMenuItem";
            this.applyTransactionTypesToolStripMenuItem.Size = new System.Drawing.Size(386, 40);
            this.applyTransactionTypesToolStripMenuItem.Text = "Apply Grouping Patterns";
            this.applyTransactionTypesToolStripMenuItem.Click += new System.EventHandler(this.applyTransactionTypesToolStripMenuItem_Click);
            // 
            // editGroupingsToolStripMenuItem
            // 
            this.editGroupingsToolStripMenuItem.Name = "editGroupingsToolStripMenuItem";
            this.editGroupingsToolStripMenuItem.Size = new System.Drawing.Size(386, 40);
            this.editGroupingsToolStripMenuItem.Text = "Edit Groupings";
            this.editGroupingsToolStripMenuItem.Click += new System.EventHandler(this.editGroupingsToolStripMenuItem_Click);
            // 
            // calculateAccountBalancesToolStripMenuItem
            // 
            this.calculateAccountBalancesToolStripMenuItem.Name = "calculateAccountBalancesToolStripMenuItem";
            this.calculateAccountBalancesToolStripMenuItem.Size = new System.Drawing.Size(386, 40);
            this.calculateAccountBalancesToolStripMenuItem.Text = "Calculate Account Balances";
            this.calculateAccountBalancesToolStripMenuItem.Click += new System.EventHandler(this.calculateAccountBalancesToolStripMenuItem_Click);
            // 
            // investmentsToolStripMenuItem
            // 
            this.investmentsToolStripMenuItem.Name = "investmentsToolStripMenuItem";
            this.investmentsToolStripMenuItem.Size = new System.Drawing.Size(386, 40);
            this.investmentsToolStripMenuItem.Text = "Investments";
            this.investmentsToolStripMenuItem.Click += new System.EventHandler(this.investmentsToolStripMenuItem_Click);
            // 
            // accountsToolStripMenuItem
            // 
            this.accountsToolStripMenuItem.Name = "accountsToolStripMenuItem";
            this.accountsToolStripMenuItem.Size = new System.Drawing.Size(386, 40);
            this.accountsToolStripMenuItem.Text = "Accounts";
            this.accountsToolStripMenuItem.Click += new System.EventHandler(this.accountsToolStripMenuItem_Click);
            // 
            // refundsToolStripMenuItem
            // 
            this.refundsToolStripMenuItem.Name = "refundsToolStripMenuItem";
            this.refundsToolStripMenuItem.Size = new System.Drawing.Size(386, 40);
            this.refundsToolStripMenuItem.Text = "&Refunds";
            this.refundsToolStripMenuItem.Click += new System.EventHandler(this.refundsToolStripMenuItem_Click);
            // 
            // monthlyAverageExpensesToolStripMenuItem
            // 
            this.monthlyAverageExpensesToolStripMenuItem.Name = "monthlyAverageExpensesToolStripMenuItem";
            this.monthlyAverageExpensesToolStripMenuItem.Size = new System.Drawing.Size(386, 40);
            this.monthlyAverageExpensesToolStripMenuItem.Text = "Monthly Average Expenses";
            this.monthlyAverageExpensesToolStripMenuItem.Click += new System.EventHandler(this.monthlyAverageExpensesToolStripMenuItem_Click);
            // 
            // splitConInner
            // 
            this.splitConInner.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitConInner.Location = new System.Drawing.Point(0, 0);
            this.splitConInner.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.splitConInner.Name = "splitConInner";
            this.splitConInner.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitConInner.Panel1
            // 
            this.splitConInner.Panel1.Controls.Add(this.totalsGrid);
            // 
            // splitConInner.Panel2
            // 
            this.splitConInner.Panel2.Controls.Add(this.splitContainerCharts);
            this.splitConInner.Size = new System.Drawing.Size(2155, 1156);
            this.splitConInner.SplitterDistance = 301;
            this.splitConInner.SplitterWidth = 7;
            this.splitConInner.TabIndex = 5;
            // 
            // totalsGrid
            // 
            this.totalsGrid.AllowUserToAddRows = false;
            this.totalsGrid.AllowUserToDeleteRows = false;
            this.totalsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.totalsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.totalsGrid.EnableHeadersVisualStyles = false;
            this.totalsGrid.Location = new System.Drawing.Point(0, 0);
            this.totalsGrid.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.totalsGrid.Name = "totalsGrid";
            this.totalsGrid.ReadOnly = true;
            this.totalsGrid.RowHeadersWidth = 72;
            this.totalsGrid.Size = new System.Drawing.Size(2155, 301);
            this.totalsGrid.TabIndex = 2;
            // 
            // splitContainerCharts
            // 
            this.splitContainerCharts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerCharts.Location = new System.Drawing.Point(0, 0);
            this.splitContainerCharts.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.splitContainerCharts.Name = "splitContainerCharts";
            // 
            // splitContainerCharts.Panel1
            // 
            this.splitContainerCharts.Panel1.Controls.Add(this.reportViewer1);
            this.splitContainerCharts.Panel1Collapsed = true;
            // 
            // splitContainerCharts.Panel2
            // 
            this.splitContainerCharts.Panel2.Controls.Add(this.chart1);
            this.splitContainerCharts.Size = new System.Drawing.Size(2155, 848);
            this.splitContainerCharts.SplitterDistance = 391;
            this.splitContainerCharts.SplitterWidth = 7;
            this.splitContainerCharts.TabIndex = 8;
            // 
            // chart1
            // 
            this.chart1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chart1.BorderlineColor = System.Drawing.Color.DimGray;
            this.chart1.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            chartArea2.Name = "ChartArea1";
            this.chart1.ChartAreas.Add(chartArea2);
            legend2.Name = "Legend1";
            this.chart1.Legends.Add(legend2);
            this.chart1.Location = new System.Drawing.Point(0, 0);
            this.chart1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.chart1.Name = "chart1";
            series2.ChartArea = "ChartArea1";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chart1.Series.Add(series2);
            this.chart1.Size = new System.Drawing.Size(2155, 848);
            this.chart1.TabIndex = 0;
            this.chart1.Text = "chart1";
            // 
            // tvGroupings
            // 
            this.tvGroupings.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tvGroupings.CheckBoxes = true;
            this.tvGroupings.Location = new System.Drawing.Point(0, 242);
            this.tvGroupings.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.tvGroupings.Name = "tvGroupings";
            this.tvGroupings.Size = new System.Drawing.Size(349, 909);
            this.tvGroupings.TabIndex = 6;
            this.tvGroupings.AfterCheck += new System.Windows.Forms.TreeViewEventHandler(this.tvGroupings_AfterCheck);
            // 
            // splitConOuter
            // 
            this.splitConOuter.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitConOuter.Location = new System.Drawing.Point(22, 50);
            this.splitConOuter.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.splitConOuter.Name = "splitConOuter";
            // 
            // splitConOuter.Panel1
            // 
            this.splitConOuter.Panel1.Controls.Add(this.SelectorCtrl);
            this.splitConOuter.Panel1.Controls.Add(this.tvGroupings);
            // 
            // splitConOuter.Panel2
            // 
            this.splitConOuter.Panel2.Controls.Add(this.splitConInner);
            this.splitConOuter.Size = new System.Drawing.Size(2514, 1156);
            this.splitConOuter.SplitterDistance = 352;
            this.splitConOuter.SplitterWidth = 7;
            this.splitConOuter.TabIndex = 7;
            // 
            // SelectorCtrl
            // 
            this.SelectorCtrl.AccountOwner = null;
            this.SelectorCtrl.AdjustForRefunds = true;
            this.SelectorCtrl.Location = new System.Drawing.Point(-2, 7);
            this.SelectorCtrl.Margin = new System.Windows.Forms.Padding(11, 11, 11, 11);
            this.SelectorCtrl.Name = "SelectorCtrl";
            this.SelectorCtrl.Size = new System.Drawing.Size(365, 223);
            this.SelectorCtrl.TabIndex = 7;
            this.SelectorCtrl.SelectionChanged += new Budget.TransacListSelector.SelectionChangedHandler(this.SelectorCtrl_SelectionChanged);
            // 
            // viewToolStripMenuItem
            // 
            this.viewToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tripsToolStripMenuItem});
            this.viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            this.viewToolStripMenuItem.Size = new System.Drawing.Size(75, 34);
            this.viewToolStripMenuItem.Text = "&View";
            // 
            // tripsToolStripMenuItem
            // 
            this.tripsToolStripMenuItem.Name = "tripsToolStripMenuItem";
            this.tripsToolStripMenuItem.Size = new System.Drawing.Size(315, 40);
            this.tripsToolStripMenuItem.Text = "&Trips";
            this.tripsToolStripMenuItem.Click += new System.EventHandler(this.tripsToolStripMenuItem_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2558, 1228);
            this.Controls.Add(this.splitConOuter);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.Name = "Form1";
            this.Text = "Form1";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.splitConInner.Panel1.ResumeLayout(false);
            this.splitConInner.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitConInner)).EndInit();
            this.splitConInner.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.totalsGrid)).EndInit();
            this.splitContainerCharts.Panel1.ResumeLayout(false);
            this.splitContainerCharts.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerCharts)).EndInit();
            this.splitContainerCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chart1)).EndInit();
            this.splitConOuter.Panel1.ResumeLayout(false);
            this.splitConOuter.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitConOuter)).EndInit();
            this.splitConOuter.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Microsoft.Reporting.WinForms.ReportViewer reportViewer1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fileToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem applyTransactionTypesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem editGroupingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem loadSourceFileToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitConInner;
        private System.Windows.Forms.TreeView tvGroupings;
        private System.Windows.Forms.ToolStripMenuItem calculateAccountBalancesToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitConOuter;
        private System.Windows.Forms.ToolStripMenuItem printPreviewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem investmentsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem accountsToolStripMenuItem;
        private System.Windows.Forms.SplitContainer splitContainerCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart1;
        private System.Windows.Forms.ToolStripMenuItem cashPurchasesToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem refundsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem monthlyAverageExpensesToolStripMenuItem;
        private TotalsByGroupingGrid totalsGrid;
        private TransacListSelector SelectorCtrl;
        private System.Windows.Forms.ToolStripMenuItem viewToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tripsToolStripMenuItem;
    }
}

