using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QLBH
{
    public partial class FRMDanhMuc : Form
    {
        public FRMDanhMuc()
        {
            InitializeComponent();
        }

        private void FRMDanhMuc_Load(object sender, EventArgs e)
        {
            // TODO: This line of code loads data into the 'qlBanhangDataSet.tbDanhMuc' table. You can move, or remove it, as needed.
            this.tbDanhMucTableAdapter.Fill(this.qlBanhangDataSet.tbDanhMuc);

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            this.Validate();// Xác thực dữ liệu nhập vào
            this.tbDanhMucBindingSource.EndEdit();// Kết thúc quá trình chỉnh sửa dữ liệu
            this.tableAdapterManager1.UpdateAll(this.qlBanhangDataSet);// Cập nhật dữ liệu vào bảng
            MessageBox.Show("Cập nhật dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
