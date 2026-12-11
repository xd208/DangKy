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
    public partial class Form1 : Form
    {
        //Khai báo đối tượng Connection
        SqlConnection conn = new SqlConnection(@"Data Source=LAPTOP-7JK1ESEK\SQLEXPRESS;Initial Catalog=DemoProductManagement;Integrated Security=True");
        //Khai báo đối tượng cmd
        SqlCommand cmd = new SqlCommand();
        //Khai báo đối tượng adapter
        SqlDataAdapter adapter = new SqlDataAdapter();
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                conn.Open();
                MessageBox.Show("Kết nối thành công");

            }
            catch (Exception ex)
            {
                MessageBox.Show("Kết nối thất bại");
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            cmd = conn.CreateCommand();
            cmd.CommandText = "Select * from Account where username = '" + txtUserName.Text + "' and password = '" + txtPassword.Text + "'";
            adapter.SelectCommand = cmd;
            //Đối tượng DataReader để thực thi command
            SqlDataReader dta = cmd.ExecuteReader();
            //Nếu dta đọc được dữ liệu
            if (dta.Read() == true)
            {
                MessageBox.Show("Đăng nhập thành công");

            }
            else
            {
                MessageBox.Show("Tên tài khoản hoặc mật khẩu không chính xác");
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            this.Hide();
            DangKyTaiKhoan f = new DangKyTaiKhoan();
            f.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void txtUserName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
