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

namespace SystemDevelop1
{
    public partial class Top : Form
    {
        public Top()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LoadProjectList();
        }

        public void RefreshGridView()
        {
            // ここでDataGridViewに表示する内容を更新
            // たとえばデータベースから再取得してdataGridView1に再バインドするなど
            LoadProjectList(); // データベースから案件リストを再取得する。
            dataGridView1.Refresh();　//表示を更新する
        }

        public void LoadProjectList()
        {
            string connectionString = @"Data Source=(localdb)\ProjectsV13;Initial Catalog=新規案件登録;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString)) //sqlconnection型の変数を用意する
            {
                using (var command = connection.CreateCommand())　　//creatcommandという　　　変数commandを用意する
                {
                    try
                    {
                        connection.Open(); //データーベースに接続

                        //command.text に文字列（SQL文）を入れる
                        command.CommandText = @"SELECT id AS 'ID', project AS '案件名', company AS '会社名', requestdate AS '依頼日', orderdate AS '受注日', status AS 'フェーズ', predictionDL AS '納品予定日', deadline AS '納品日', client1 AS '取引先担当者名１', client1mail AS 'メール', client1tel AS 'TEL', client2 AS '取引先担当者名２', client2mail AS 'メール', client2tel AS 'TEL', programmer1 AS 'プログラマ１', programmer1mail AS 'メール', programmer1tel AS 'TEL', programmer2 AS 'プログラマ２', programmer2mail AS 'メール', programmer2tel AS 'TEL', programmer3 AS 'プログラマ３', programmer3mail AS 'メール', programmer3tel AS 'TEL', programmer4 AS 'プログラマ４', programmer4mail AS 'メール', programmer4tel AS 'TEL', notes AS '備考' FROM dbo.NewProject WHERE status IS NULL OR status !=N'納品済'";
                        //WHERE status != '納品済';

                        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(command); //SQLdataadapter型の変数を用意する

                        DataTable dataTable = new DataTable(); //datatable型の変数を用意する
                        sqlDataAdapter.Fill(dataTable);　　//データベースにcommand.textを送って実行したのち、datatableに答えを戻す

                        dataGridView1.DataSource = dataTable;　//datatableをdatagridviewに入れる
                    }
                    catch(Exception exception)
                    {
                        Console.WriteLine(exception.Message);
                        throw;　
                    }
                    finally
                    {
                        connection.Close();
                    }
                }
                
            }
        }



        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            NewProject form2 = new NewProject(this);  // ← this（Top自身）を渡す！
            form2.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            history form4 = new history();
            form4.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            history form4 = new history();
            form4.Show();
        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0) // 表の行が選ばれているかの確認。　e.RowIndexはどの行がクリックされたかの番号
            {
                int id = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["ID"].Value);　//選ばれた行の「ID」列の値を取得して、intに変換。Cell["ID"].Valueはその行の「ID」という列の値（案件番号）
                ChangeProject changeProject = new ChangeProject(this, id);　//ChangeProjectの画面を作る。（thisは今のTopのフォームを渡す）
                changeProject.Show();　//ChangeProjectの画面を表示する
            }
        }
    }
}





//寺川翼 11:27
//SELECT id AS '番号', name AS '名前', address AS '住所' FROM user;
//+--------+--------+-----------+
//| 番号 | 名前 | 住所 |
//+--------+--------+-----------+
//| 1 | 佐藤 | 東京 |
//| 2 | 田中 | 大阪 |
//| 3 | 山田 | 北海道 |
//+--------+--------+-----------+


//SELECT
// フィールド名
//FROM
// テーブル名
//WHERE
// 演算子を使って検索条件を指定

// a = 納品済