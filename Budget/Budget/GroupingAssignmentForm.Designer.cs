namespace Budget
{
    partial class GroupingAssignmentForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.btnApplyTypes = new System.Windows.Forms.Button();
            this.chBoxShowUntypedOnly = new System.Windows.Forms.CheckBox();
            this.btnSaveBudgetItems = new System.Windows.Forms.Button();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.btnSelectPatternMatches = new System.Windows.Forms.Button();
            this.btnSetTrContext = new System.Windows.Forms.Button();
            this.btnSetTrType = new System.Windows.Forms.Button();
            this.btnApplyToSelected = new System.Windows.Forms.Button();
            this.btnApplyOneTime = new System.Windows.Forms.Button();
            this.chBoxAcctTransfer = new System.Windows.Forms.CheckBox();
            this.label4 = new System.Windows.Forms.Label();
            this.comboTrType = new System.Windows.Forms.ComboBox();
            this.tbPattern = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.btnSaveGroupingPatterns = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            this.gridGroupingPatterns = new System.Windows.Forms.DataGridView();
            this.iDDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.patternDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TrTypeComboColumn = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.ForAcctXferColumn = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.ColumnApply = new System.Windows.Forms.DataGridViewButtonColumn();
            this.transacTypePatternBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.mainDataSet1 = new Budget.MainDataSet();
            this.transacCtrl = new Budget.TransacEditingGridCtrl();
            this.label1 = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.transacTypePatternTableAdapter = new Budget.MainDataSetTableAdapters.TransacTypePatternTableAdapter();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridGroupingPatterns)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.transacTypePatternBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainDataSet1)).BeginInit();
            this.SuspendLayout();
            // 
            // btnApplyTypes
            // 
            this.btnApplyTypes.Location = new System.Drawing.Point(257, 13);
            this.btnApplyTypes.Margin = new System.Windows.Forms.Padding(6);
            this.btnApplyTypes.Name = "btnApplyTypes";
            this.btnApplyTypes.Size = new System.Drawing.Size(207, 42);
            this.btnApplyTypes.TabIndex = 1;
            this.btnApplyTypes.Text = "Apply All Groupings";
            this.btnApplyTypes.UseVisualStyleBackColor = true;
            this.btnApplyTypes.Click += new System.EventHandler(this.btnApplyTypes_Click);
            // 
            // chBoxShowUntypedOnly
            // 
            this.chBoxShowUntypedOnly.AutoSize = true;
            this.chBoxShowUntypedOnly.Checked = true;
            this.chBoxShowUntypedOnly.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chBoxShowUntypedOnly.Location = new System.Drawing.Point(189, 33);
            this.chBoxShowUntypedOnly.Margin = new System.Windows.Forms.Padding(6);
            this.chBoxShowUntypedOnly.Name = "chBoxShowUntypedOnly";
            this.chBoxShowUntypedOnly.Size = new System.Drawing.Size(209, 29);
            this.chBoxShowUntypedOnly.TabIndex = 2;
            this.chBoxShowUntypedOnly.Text = "Untyped Items Only";
            this.chBoxShowUntypedOnly.UseVisualStyleBackColor = true;
            this.chBoxShowUntypedOnly.CheckStateChanged += new System.EventHandler(this.chBoxShowUntypedOnly_CheckStateChanged);
            // 
            // btnSaveBudgetItems
            // 
            this.btnSaveBudgetItems.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveBudgetItems.Location = new System.Drawing.Point(0, 748);
            this.btnSaveBudgetItems.Margin = new System.Windows.Forms.Padding(6);
            this.btnSaveBudgetItems.Name = "btnSaveBudgetItems";
            this.btnSaveBudgetItems.Size = new System.Drawing.Size(207, 42);
            this.btnSaveBudgetItems.TabIndex = 3;
            this.btnSaveBudgetItems.Text = "Save Changes";
            this.btnSaveBudgetItems.UseVisualStyleBackColor = true;
            this.btnSaveBudgetItems.Click += new System.EventHandler(this.btnSaveBudgetItems_Click);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.splitContainer1.Location = new System.Drawing.Point(22, 22);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(6);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.btnSelectPatternMatches);
            this.splitContainer1.Panel1.Controls.Add(this.btnSetTrContext);
            this.splitContainer1.Panel1.Controls.Add(this.btnSetTrType);
            this.splitContainer1.Panel1.Controls.Add(this.btnApplyToSelected);
            this.splitContainer1.Panel1.Controls.Add(this.btnApplyOneTime);
            this.splitContainer1.Panel1.Controls.Add(this.chBoxAcctTransfer);
            this.splitContainer1.Panel1.Controls.Add(this.label4);
            this.splitContainer1.Panel1.Controls.Add(this.comboTrType);
            this.splitContainer1.Panel1.Controls.Add(this.tbPattern);
            this.splitContainer1.Panel1.Controls.Add(this.label3);
            this.splitContainer1.Panel1.Controls.Add(this.button2);
            this.splitContainer1.Panel1.Controls.Add(this.btnSaveGroupingPatterns);
            this.splitContainer1.Panel1.Controls.Add(this.btnApplyTypes);
            this.splitContainer1.Panel1.Controls.Add(this.label2);
            this.splitContainer1.Panel1.Controls.Add(this.gridGroupingPatterns);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.transacCtrl);
            this.splitContainer1.Panel2.Controls.Add(this.label1);
            this.splitContainer1.Panel2.Controls.Add(this.chBoxShowUntypedOnly);
            this.splitContainer1.Panel2.Controls.Add(this.btnSaveBudgetItems);
            this.splitContainer1.Size = new System.Drawing.Size(2491, 1215);
            this.splitContainer1.SplitterDistance = 411;
            this.splitContainer1.SplitterWidth = 7;
            this.splitContainer1.TabIndex = 4;
            // 
            // btnSelectPatternMatches
            // 
            this.btnSelectPatternMatches.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSelectPatternMatches.Location = new System.Drawing.Point(1803, 7);
            this.btnSelectPatternMatches.Margin = new System.Windows.Forms.Padding(6);
            this.btnSelectPatternMatches.Name = "btnSelectPatternMatches";
            this.btnSelectPatternMatches.Size = new System.Drawing.Size(251, 42);
            this.btnSelectPatternMatches.TabIndex = 18;
            this.btnSelectPatternMatches.Text = "Select Pattern Matches";
            this.btnSelectPatternMatches.UseVisualStyleBackColor = true;
            this.btnSelectPatternMatches.Click += new System.EventHandler(this.btnSelectPatternMatches_Click);
            // 
            // btnSetTrContext
            // 
            this.btnSetTrContext.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetTrContext.Location = new System.Drawing.Point(2304, 7);
            this.btnSetTrContext.Margin = new System.Windows.Forms.Padding(6);
            this.btnSetTrContext.Name = "btnSetTrContext";
            this.btnSetTrContext.Size = new System.Drawing.Size(181, 42);
            this.btnSetTrContext.TabIndex = 17;
            this.btnSetTrContext.Text = "Set Context";
            this.btnSetTrContext.UseVisualStyleBackColor = true;
            this.btnSetTrContext.Click += new System.EventHandler(this.btnSetTrContext_Click);
            // 
            // btnSetTrType
            // 
            this.btnSetTrType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSetTrType.Location = new System.Drawing.Point(2110, 7);
            this.btnSetTrType.Margin = new System.Windows.Forms.Padding(6);
            this.btnSetTrType.Name = "btnSetTrType";
            this.btnSetTrType.Size = new System.Drawing.Size(181, 42);
            this.btnSetTrType.TabIndex = 16;
            this.btnSetTrType.Text = "Set Type";
            this.btnSetTrType.UseVisualStyleBackColor = true;
            this.btnSetTrType.Click += new System.EventHandler(this.btnSetTrType_Click);
            // 
            // btnApplyToSelected
            // 
            this.btnApplyToSelected.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApplyToSelected.Location = new System.Drawing.Point(2294, 49);
            this.btnApplyToSelected.Margin = new System.Windows.Forms.Padding(6);
            this.btnApplyToSelected.Name = "btnApplyToSelected";
            this.btnApplyToSelected.Size = new System.Drawing.Size(196, 42);
            this.btnApplyToSelected.TabIndex = 15;
            this.btnApplyToSelected.Text = "Apply to Selected";
            this.btnApplyToSelected.UseVisualStyleBackColor = true;
            this.btnApplyToSelected.Visible = false;
            this.btnApplyToSelected.Click += new System.EventHandler(this.btnApplyToSelected_Click);
            // 
            // btnApplyOneTime
            // 
            this.btnApplyOneTime.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnApplyOneTime.Location = new System.Drawing.Point(2193, 49);
            this.btnApplyOneTime.Margin = new System.Windows.Forms.Padding(6);
            this.btnApplyOneTime.Name = "btnApplyOneTime";
            this.btnApplyOneTime.Size = new System.Drawing.Size(90, 42);
            this.btnApplyOneTime.TabIndex = 14;
            this.btnApplyOneTime.Text = "Apply";
            this.btnApplyOneTime.UseVisualStyleBackColor = true;
            this.btnApplyOneTime.Visible = false;
            this.btnApplyOneTime.Click += new System.EventHandler(this.btnApplyOneTime_Click);
            // 
            // chBoxAcctTransfer
            // 
            this.chBoxAcctTransfer.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.chBoxAcctTransfer.AutoSize = true;
            this.chBoxAcctTransfer.Location = new System.Drawing.Point(2071, 56);
            this.chBoxAcctTransfer.Margin = new System.Windows.Forms.Padding(6);
            this.chBoxAcctTransfer.Name = "chBoxAcctTransfer";
            this.chBoxAcctTransfer.Size = new System.Drawing.Size(118, 29);
            this.chBoxAcctTransfer.TabIndex = 13;
            this.chBoxAcctTransfer.Text = "Acct Xfer";
            this.chBoxAcctTransfer.UseVisualStyleBackColor = true;
            this.chBoxAcctTransfer.Visible = false;
            // 
            // label4
            // 
            this.label4.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(1546, 55);
            this.label4.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 25);
            this.label4.TabIndex = 11;
            this.label4.Text = "TrType:";
            this.label4.Visible = false;
            // 
            // comboTrType
            // 
            this.comboTrType.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.comboTrType.FormattingEnabled = true;
            this.comboTrType.Location = new System.Drawing.Point(1637, 49);
            this.comboTrType.Margin = new System.Windows.Forms.Padding(6);
            this.comboTrType.Name = "comboTrType";
            this.comboTrType.Size = new System.Drawing.Size(402, 32);
            this.comboTrType.TabIndex = 10;
            this.comboTrType.Visible = false;
            // 
            // tbPattern
            // 
            this.tbPattern.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.tbPattern.Location = new System.Drawing.Point(1255, 13);
            this.tbPattern.Margin = new System.Windows.Forms.Padding(6);
            this.tbPattern.Name = "tbPattern";
            this.tbPattern.Size = new System.Drawing.Size(536, 29);
            this.tbPattern.TabIndex = 9;
            // 
            // label3
            // 
            this.label3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(1082, 18);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(164, 25);
            this.label3.TabIndex = 8;
            this.label3.Text = "One-time pattern:";
            // 
            // button2
            // 
            this.button2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button2.Location = new System.Drawing.Point(218, 363);
            this.button2.Margin = new System.Windows.Forms.Padding(6);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(207, 42);
            this.button2.TabIndex = 7;
            this.button2.Text = "Cancel Changes";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // btnSaveGroupingPatterns
            // 
            this.btnSaveGroupingPatterns.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSaveGroupingPatterns.Location = new System.Drawing.Point(0, 363);
            this.btnSaveGroupingPatterns.Margin = new System.Windows.Forms.Padding(6);
            this.btnSaveGroupingPatterns.Name = "btnSaveGroupingPatterns";
            this.btnSaveGroupingPatterns.Size = new System.Drawing.Size(207, 42);
            this.btnSaveGroupingPatterns.TabIndex = 6;
            this.btnSaveGroupingPatterns.Text = "Save Changes";
            this.btnSaveGroupingPatterns.UseVisualStyleBackColor = true;
            this.btnSaveGroupingPatterns.Click += new System.EventHandler(this.btnSaveGroupingPatterns_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.DarkBlue;
            this.label2.Location = new System.Drawing.Point(0, 18);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(224, 29);
            this.label2.TabIndex = 5;
            this.label2.Text = "Grouping Patterns";
            // 
            // gridGroupingPatterns
            // 
            this.gridGroupingPatterns.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.gridGroupingPatterns.AutoGenerateColumns = false;
            this.gridGroupingPatterns.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.gridGroupingPatterns.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.iDDataGridViewTextBoxColumn1,
            this.patternDataGridViewTextBoxColumn,
            this.TrTypeComboColumn,
            this.ForAcctXferColumn,
            this.ColumnApply});
            this.gridGroupingPatterns.DataSource = this.transacTypePatternBindingSource;
            dataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.gridGroupingPatterns.DefaultCellStyle = dataGridViewCellStyle4;
            this.gridGroupingPatterns.Location = new System.Drawing.Point(0, 59);
            this.gridGroupingPatterns.Margin = new System.Windows.Forms.Padding(6);
            this.gridGroupingPatterns.Name = "gridGroupingPatterns";
            this.gridGroupingPatterns.RowHeadersWidth = 72;
            this.gridGroupingPatterns.Size = new System.Drawing.Size(2491, 293);
            this.gridGroupingPatterns.TabIndex = 0;
            this.gridGroupingPatterns.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.gridGroupingPatterns_CellContentClick);
            // 
            // iDDataGridViewTextBoxColumn1
            // 
            this.iDDataGridViewTextBoxColumn1.DataPropertyName = "ID";
            this.iDDataGridViewTextBoxColumn1.HeaderText = "ID";
            this.iDDataGridViewTextBoxColumn1.MinimumWidth = 9;
            this.iDDataGridViewTextBoxColumn1.Name = "iDDataGridViewTextBoxColumn1";
            this.iDDataGridViewTextBoxColumn1.ReadOnly = true;
            this.iDDataGridViewTextBoxColumn1.Width = 40;
            // 
            // patternDataGridViewTextBoxColumn
            // 
            this.patternDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.patternDataGridViewTextBoxColumn.DataPropertyName = "Pattern";
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Lucida Console", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.patternDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.patternDataGridViewTextBoxColumn.HeaderText = "Pattern";
            this.patternDataGridViewTextBoxColumn.MinimumWidth = 9;
            this.patternDataGridViewTextBoxColumn.Name = "patternDataGridViewTextBoxColumn";
            // 
            // TrTypeComboColumn
            // 
            this.TrTypeComboColumn.DataPropertyName = "TrType";
            this.TrTypeComboColumn.HeaderText = "TrType";
            this.TrTypeComboColumn.MinimumWidth = 9;
            this.TrTypeComboColumn.Name = "TrTypeComboColumn";
            this.TrTypeComboColumn.Width = 140;
            // 
            // ForAcctXferColumn
            // 
            this.ForAcctXferColumn.DataPropertyName = "ForAcctTransfer";
            this.ForAcctXferColumn.HeaderText = "Acct Xfer";
            this.ForAcctXferColumn.MinimumWidth = 9;
            this.ForAcctXferColumn.Name = "ForAcctXferColumn";
            this.ForAcctXferColumn.Width = 45;
            // 
            // ColumnApply
            // 
            this.ColumnApply.HeaderText = "Apply";
            this.ColumnApply.MinimumWidth = 9;
            this.ColumnApply.Name = "ColumnApply";
            this.ColumnApply.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.ColumnApply.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.ColumnApply.Text = "Apply";
            this.ColumnApply.UseColumnTextForButtonValue = true;
            this.ColumnApply.Width = 175;
            // 
            // transacTypePatternBindingSource
            // 
            this.transacTypePatternBindingSource.DataMember = "TransacTypePattern";
            this.transacTypePatternBindingSource.DataSource = this.mainDataSet1;
            this.transacTypePatternBindingSource.AddingNew += new System.ComponentModel.AddingNewEventHandler(this.transacTypePatternBindingSource_AddingNew);
            // 
            // mainDataSet1
            // 
            this.mainDataSet1.DataSetName = "MainDataSet";
            this.mainDataSet1.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // transacCtrl
            // 
            this.transacCtrl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.transacCtrl.Location = new System.Drawing.Point(0, 68);
            this.transacCtrl.Margin = new System.Windows.Forms.Padding(11);
            this.transacCtrl.Name = "transacCtrl";
            this.transacCtrl.Size = new System.Drawing.Size(2484, 669);
            this.transacCtrl.TabIndex = 5;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.DarkBlue;
            this.label1.Location = new System.Drawing.Point(-6, 33);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(166, 29);
            this.label1.TabIndex = 4;
            this.label1.Text = "Budget Items";
            // 
            // button3
            // 
            this.button3.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.button3.Location = new System.Drawing.Point(240, 1194);
            this.button3.Margin = new System.Windows.Forms.Padding(6);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(207, 42);
            this.button3.TabIndex = 8;
            this.button3.Text = "Cancel Changes";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // transacTypePatternTableAdapter
            // 
            this.transacTypePatternTableAdapter.ClearBeforeFill = true;
            // 
            // GroupingAssignmentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(11F, 24F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(2535, 1298);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.splitContainer1);
            this.Margin = new System.Windows.Forms.Padding(6);
            this.Name = "GroupingAssignmentForm";
            this.Text = "Grouping Assignment Form";
            this.Load += new System.EventHandler(this.TrTypeForm_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel1.PerformLayout();
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridGroupingPatterns)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.transacTypePatternBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.mainDataSet1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btnApplyTypes;
        private System.Windows.Forms.CheckBox chBoxShowUntypedOnly;
        private System.Windows.Forms.Button btnSaveBudgetItems;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataGridView gridGroupingPatterns;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSaveGroupingPatterns;
        private System.Windows.Forms.Label label2;
        private MainDataSet mainDataSet1;
        private System.Windows.Forms.BindingSource transacTypePatternBindingSource;
        private MainDataSetTableAdapters.TransacTypePatternTableAdapter transacTypePatternTableAdapter;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private TransacEditingGridCtrl transacCtrl;
        private System.Windows.Forms.DataGridViewCheckBoxColumn forIgnoreDataGridViewCheckBoxColumn;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox chBoxAcctTransfer;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox comboTrType;
        private System.Windows.Forms.TextBox tbPattern;
        private System.Windows.Forms.Button btnApplyOneTime;
        private System.Windows.Forms.Button btnApplyToSelected;
        private System.Windows.Forms.DataGridViewTextBoxColumn iDDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn patternDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewComboBoxColumn TrTypeComboColumn;
        private System.Windows.Forms.DataGridViewCheckBoxColumn ForAcctXferColumn;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnApply;
        private System.Windows.Forms.Button btnSetTrType;
        private System.Windows.Forms.Button btnSetTrContext;
        private System.Windows.Forms.Button btnSelectPatternMatches;
    }
}