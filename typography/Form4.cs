using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace typography
{
    public partial class Form4 : Form
    {
        Form1 form1 = new Form1();
        SqlConnection MyConnection;
        string connectionString = @"Data Source=LAPTOP-CEC8DG0R;Initial Catalog=ИвановаУП;Integrated Security=True;Encrypt=False";
        string login;

        SqlDataAdapter dataAdapter;
        BindingSource bindingSource;


        public Form4(string L)
        {
            InitializeComponent();
            MyConnection = new SqlConnection(connectionString);
            login = L;

            DataSet dataSet = new DataSet();
            
            string comDel = "SELECT дата, Продукция.название as 'продукт', Печать.название as 'печать', тираж, формат, стоимость, печат_инф, комментарий, оплачен, Статусы.название as 'статус' FROM Заказы JOIN Печать ON Печать.id = Заказы.печать JOIN Статусы ON Статусы.id = Заказы.статус JOIN Продукция ON Продукция.id = Заказы.продукция WHERE клиент = @id;";
            SqlCommand cmd1 = new SqlCommand(comDel, MyConnection);

            SqlParameter pr1 = new SqlParameter("id", L);
            cmd1.Parameters.Add(pr1);
            dataAdapter = new SqlDataAdapter(cmd1);
            dataAdapter.Fill(dataSet, "Заказы");

            if (dataSet.Tables["Заказы"].Rows.Count == 0)
                label6.Text = "Здесь будет история ваших заказов";
            else
            {
                label6.Text = "История заказов:";
                dataGridView1.DataSource = dataSet.Tables["Заказы"];

                DataTable table = new DataTable();
                dataAdapter.Fill(table);

                bindingSource = new BindingSource();
                bindingSource.DataSource = table;
            }            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form4_Load(object sender, EventArgs e)
        {
            SqlDataReader Reader1;
            string ComDel = "Select название from Статусы";
            SqlCommand cmd1 = new SqlCommand(ComDel, MyConnection);

            MyConnection.Open();
            Reader1 = cmd1.ExecuteReader();
            while (Reader1.Read())
                comboBox1.Items.Add(Reader1[0].ToString());
            MyConnection.Close();

            FillName();
            //заказыTableAdapter.Fill(ивановаУПDataSet.Заказы);
        }

        private void FillName()
        {
            string ComDel = "select ФИО from Пользователи where телефон = @login";
            SqlCommand cmd1 = new SqlCommand(ComDel, MyConnection);
            SqlParameter pr2 = new SqlParameter("@login", login);
            cmd1.Parameters.Add(pr2);
            MyConnection.Close();
            MyConnection.Open();
            object name = cmd1.ExecuteScalar();
            MyConnection.Close();

            label2.Text = name.ToString() + "\r\nНомер: " + login;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Close();
            //Hide();
            //form1.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string ComDel = "update Пользователи set ФИО = @name where телефон = @login";
            SqlCommand cmd1 = new SqlCommand(ComDel, MyConnection);
            SqlParameter pr1 = new SqlParameter("@name", textBox1.Text);
            cmd1.Parameters.Add(pr1);
            SqlParameter pr2 = new SqlParameter("@login", login);
            cmd1.Parameters.Add(pr2);
            MyConnection.Close();
            MyConnection.Open();
            cmd1.ExecuteNonQuery();
            MyConnection.Close();
            FillName();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
