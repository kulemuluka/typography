using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Data.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ToolBar;


namespace typography
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            MyConnection = new SqlConnection(connectionString);
        }

        public string Login;
        SqlConnection MyConnection;
        string connectionString = @"Data Source=LAPTOP-CEC8DG0R;Initial Catalog=ИвановаУП;Integrated Security=True;Encrypt=False";

        private void Form1_Load(object sender, EventArgs e)
        {
            //button1.Enabled = true;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string ComDel = "Select пароль from Пользователи where телефон = @login";
            SqlCommand cmd1 = new SqlCommand(ComDel, MyConnection);
            SqlParameter pr1 = new SqlParameter("@login", textBox1.Text);
            cmd1.Parameters.Add(pr1);
            MyConnection.Close();
            MyConnection.Open();
            object password = cmd1.ExecuteScalar();
            MyConnection.Close();
            if (password == null)
            {
                string MyCom = "insert into Пользователи values(@login, @password, 1, 'Клиент')";
                cmd1 = new SqlCommand(MyCom, MyConnection);
                SqlParameter pr4 = new SqlParameter("@login", textBox1.Text);
                cmd1.Parameters.Add(pr4);
                SqlParameter pr2 = new SqlParameter("@password", textBox2.Text);
                cmd1.Parameters.Add(pr2);
                MyConnection.Open();
                cmd1.ExecuteNonQuery();
                MyConnection.Close();
                MessageBox.Show("Вы создали новый аккаунт. Можете ввести свое имя");
                Form4 form4 = new Form4(textBox1.Text);
                form4.ShowDialog();
                //Hide();
                //l = textBox1.Text;
            }
            else if (password.ToString() == textBox2.Text)
            {
                ComDel = "Select роль from Пользователи where телефон = @login";
                cmd1 = new SqlCommand(ComDel, MyConnection);
                pr1 = new SqlParameter("@login", textBox1.Text);
                cmd1.Parameters.Add(pr1);
                MyConnection.Close();
                MyConnection.Open();
                object role = cmd1.ExecuteScalar();
                MyConnection.Close();

                if (role.ToString() == "3")
                {
                    Form6 form6 = new Form6();
                    form6.ShowDialog();
                    //Hide();
                }
                else if (role.ToString() == "1")
                {
                    Login = textBox1.Text;
                    MessageBox.Show("Вы вошли в свой аккаунт");
                    //Hide();
                    Form2 form2 = new Form2(textBox1.Text);
                    form2.ShowDialog();
                }
                else
                {
                    Form4 form4 = new Form4(textBox1.Text);
                    form4.ShowDialog();
                }
            }
            else
                MessageBox.Show("Вы ввели неверный пароль");
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsDigit(e.KeyChar))
                return;
            if (e.KeyChar == (char)Keys.Back)
                return;
            if (e.KeyChar == (char)Keys.Enter)
            {
                if (textBox1.Focused)
                    textBox2.Focus();
                else button1.Focus();
            }
            e.KeyChar = '\0';
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            if (textBox1.Text.Length == 11 && textBox2.Text.Length == 8)
                button1.Enabled = true;
            else
                button1.Enabled = false;
        }
    }
}
