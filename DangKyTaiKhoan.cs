using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DangKy
{
    public partial class DangKyTaiKhoan : Form
    {
        //Khai báo đối tượng Connection
        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-7JK1ESEK\SQLEXPRESS;Initial Catalog=CarSales;Integrated Security=True");
        //Khai báo đối tượng cmd
        SqlCommand cmd = new SqlCommand();
        //Khai báo đối tượng adapter
        SqlDataAdapter adapter = new SqlDataAdapter();
        public DangKyTaiKhoan()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void DangKyTaiKhoan_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                cmd = conn.CreateCommand();
                cmd.CommandText = "Insert into Account values('" + int.Parse(txtUserID.Text) + "','" + txtUserName.Text + "','" + txtPassword.Text + "')";
                cmd.ExecuteNonQuery();
                MessageBox.Show("Thêm tài khoản thành công");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Thêm thất bại");
            }
        }

        private void txtUserID_TextChanged(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
