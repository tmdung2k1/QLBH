namespace QLBH
{
    partial class FRMDanhMuc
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.label1 = new System.Windows.Forms.Label();
            this.maDMDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tenDMDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ghiChuDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tbDanhMucBindingSource = new System.Windows.Forms.BindingSource(this.components);
            this.qlBanhangDataSet = new QLBH.QlBanhangDataSet();
            this.tbDanhMucTableAdapter = new QLBH.QlBanhangDataSetTableAdapters.tbDanhMucTableAdapter();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.tableAdapterManager1 = new QLBH.QlBanhangDataSetTableAdapters.TableAdapterManager();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbDanhMucBindingSource)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.qlBanhangDataSet)).BeginInit();
            this.SuspendLayout();
            // 
            // dataGridView1
            // 
            this.dataGridView1.AutoGenerateColumns = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.maDMDataGridViewTextBoxColumn,
            this.tenDMDataGridViewTextBoxColumn,
            this.ghiChuDataGridViewTextBoxColumn});
            this.dataGridView1.DataSource = this.tbDanhMucBindingSource;
            this.dataGridView1.Location = new System.Drawing.Point(12, 94);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 51;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.Size = new System.Drawing.Size(1000, 401);
            this.dataGridView1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.Blue;
            this.label1.Location = new System.Drawing.Point(322, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(369, 37);
            this.label1.TabIndex = 1;
            this.label1.Text = "Danh Mục hàng hóa";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // maDMDataGridViewTextBoxColumn
            // 
            this.maDMDataGridViewTextBoxColumn.DataPropertyName = "MaDM";
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.Red;
            this.maDMDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle3;
            this.maDMDataGridViewTextBoxColumn.HeaderText = "Mã Danh Mục";
            this.maDMDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.maDMDataGridViewTextBoxColumn.Name = "maDMDataGridViewTextBoxColumn";
            this.maDMDataGridViewTextBoxColumn.ReadOnly = true;
            this.maDMDataGridViewTextBoxColumn.ToolTipText = "Mã Danh Mục Hàng Hóa";
            this.maDMDataGridViewTextBoxColumn.Width = 125;
            // 
            // tenDMDataGridViewTextBoxColumn
            // 
            this.tenDMDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.tenDMDataGridViewTextBoxColumn.DataPropertyName = "TenDM";
            this.tenDMDataGridViewTextBoxColumn.HeaderText = "Tên Danh Mục";
            this.tenDMDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.tenDMDataGridViewTextBoxColumn.Name = "tenDMDataGridViewTextBoxColumn";
            // 
            // ghiChuDataGridViewTextBoxColumn
            // 
            this.ghiChuDataGridViewTextBoxColumn.DataPropertyName = "GhiChu";
            this.ghiChuDataGridViewTextBoxColumn.HeaderText = "Ghi Chú";
            this.ghiChuDataGridViewTextBoxColumn.MinimumWidth = 6;
            this.ghiChuDataGridViewTextBoxColumn.Name = "ghiChuDataGridViewTextBoxColumn";
            this.ghiChuDataGridViewTextBoxColumn.Width = 300;
            // 
            // tbDanhMucBindingSource
            // 
            this.tbDanhMucBindingSource.DataMember = "tbDanhMuc";
            this.tbDanhMucBindingSource.DataSource = this.qlBanhangDataSet;
            // 
            // qlBanhangDataSet
            // 
            this.qlBanhangDataSet.DataSetName = "QlBanhangDataSet";
            this.qlBanhangDataSet.SchemaSerializationMode = System.Data.SchemaSerializationMode.IncludeSchema;
            // 
            // tbDanhMucTableAdapter
            // 
            this.tbDanhMucTableAdapter.ClearBeforeFill = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(882, 527);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(130, 49);
            this.btnUpdate.TabIndex = 2;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // tableAdapterManager1
            // 
            this.tableAdapterManager1.BackupDataSetBeforeUpdate = false;
            this.tableAdapterManager1.tbDanhMucTableAdapter = this.tbDanhMucTableAdapter;
            this.tableAdapterManager1.tbmathangTableAdapter = null;
            this.tableAdapterManager1.UpdateOrder = QLBH.QlBanhangDataSetTableAdapters.TableAdapterManager.UpdateOrderOption.InsertUpdateDelete;
            // 
            // FRMDanhMuc
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1029, 588);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dataGridView1);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FRMDanhMuc";
            this.Text = "Danh mục hàng hóa";
            this.Load += new System.EventHandler(this.FRMDanhMuc_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbDanhMucBindingSource)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.qlBanhangDataSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView dataGridView1;
        private QlBanhangDataSet qlBanhangDataSet;
        private System.Windows.Forms.BindingSource tbDanhMucBindingSource;
        private QlBanhangDataSetTableAdapters.tbDanhMucTableAdapter tbDanhMucTableAdapter;
        private System.Windows.Forms.DataGridViewTextBoxColumn maDMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn tenDMDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ghiChuDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnUpdate;
        private QlBanhangDataSetTableAdapters.TableAdapterManager tableAdapterManager1;
    }
}

