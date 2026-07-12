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
using System.Data.Common;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Window;

namespace typography
{
    public partial class Form6 : Form
    {
        List<SqlDataAdapter> dataAdapters;
        List<BindingSource> bindingSources;
        List<string> q;
        List<DataGridView> dataGridViews;
        public Form6()
        {
            InitializeComponent();
            dataAdapters = new List<SqlDataAdapter>();
            bindingSources = new List<BindingSource>();
            q = new List<string>() { "select * from Пользователи", "select * from Роли", "select * from Печать", "select * from Продукция", "select * from Заказы", "select * from Статусы" };
            dataGridViews = new List<DataGridView>() { dataGridView1, dataGridView2, dataGridView3, dataGridView4, dataGridView5, dataGridView6 };
            //MyConnection = new SqlConnection(connectionString);
            Fill();
        }

        private void Fill()
        {
            for (int i = 0; i < q.Count; i++)
            {
                dataAdapters.Add(new SqlDataAdapter(q[i], connectionString));
                bindingSources.Add(new BindingSource());
                //SqlCommandBuilder commandBuilder = new SqlCommandBuilder(dataAdapters[i]);
                DataTable table = new DataTable();
                dataAdapters[i].Fill(table);
                bindingSources[i].DataSource = table;
                dataGridViews[i].DataSource = bindingSources[i];
            }
        }

        //SqlConnection MyConnection;
        string connectionString = @"Data Source=LAPTOP-CEC8DG0R;Initial Catalog=ИвановаУП;Integrated Security=True;Encrypt=False";

        private void button2_Click(object sender, EventArgs e)
        {           
            DialogResult okCancel = MessageBox.Show("Все изменения в таблицах будут сохранены в базе", "Сохранение изменений", MessageBoxButtons.OKCancel);
            if (okCancel == DialogResult.OK)
            {
                for (int i = 0; i < dataAdapters.Count; i++)
                {
                    //dataAdapters[i].DeleteCommand = new SqlCommand("", new SqlConnection(connectionString));
                    dataAdapters[i].Update((DataTable)bindingSources[i].DataSource);
                }
            }
        }

        private void Form6_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
            //Hide();
            //Form1 form1 = new Form1();
            //form1.ShowDialog();
        }
    }
}
