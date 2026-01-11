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
    public partial class history : Form
    {
        public history()
        {
            InitializeComponent();
        }

        private void history_Load(object sender, EventArgs e)
        {
            LoadProjectList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            SearchResult();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = " ";  // 見た目を空に
            dateTimePicker2.Format = DateTimePickerFormat.Custom;
            dateTimePicker2.CustomFormat = " ";  // 見た目を空に
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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

                        //string keyword = textBox1.Text;

                        //if (textBox1.Text == "" && textBox2.Text == "" && textBox3.Text == "" && textBox4.Text == "" && textBox5.Text == "")
                        //{
                            //command.text に文字列（SQL文）を入れる
                            command.CommandText = @"SELECT project AS '案件名', company AS '会社名', requestdate AS '依頼日', orderdate AS '受注日', status AS 'フェーズ', predictionDL AS '納品予定日', deadline AS '納品日', client1 AS '取引先担当者名１', client1mail AS 'メール', client1tel AS 'TEL', client2 AS '取引先担当者名２', client2mail AS 'メール', client2tel AS 'TEL',　programmer1 AS 'プログラマ１', programmer1mail AS 'メール', programmer1tel AS 'TEL', programmer2 AS 'プログラマ２', programmer2mail AS 'メール', programmer2tel AS 'TEL',　programmer3 AS 'プログラマ３', programmer3mail AS 'メール', programmer3tel AS 'TEL', programmer4 AS 'プログラマ４', programmer4mail AS 'メール', programmer4tel AS 'TEL', notes AS '備考' FROM dbo.NewProject WHERE status =N'納品済'";

                        //}
                        //else 
                        //{
                        //    command.CommandText = @"SELECT project AS '案件名', company AS '会社名', requestdate AS '依頼日', orderdate AS '受注日', status AS 'フェーズ', predictionDL AS '納品予定日', deadline AS '納品日', client1 AS '取引先担当者名１', client1mail AS 'メール', client1tel AS 'TEL', client2 AS '取引先担当者名２', client2mail AS 'メール', client2tel AS 'TEL',　programmer1 AS 'プログラマ１', programmer1mail AS 'メール', programmer1tel AS 'TEL', programmer2 AS 'プログラマ２', programmer2mail AS 'メール', programmer2tel AS 'TEL',　programmer3 AS 'プログラマ３', programmer3mail AS 'メール', programmer3tel AS 'TEL', programmer4 AS 'プログラマ４', programmer4mail AS 'メール', programmer4tel AS 'TEL', notes AS '備考' FROM dbo.NewProject WHERE status =N'納品済'OR project　LIKE @keyword";
                        //    command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                        //}

                        SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(command); //SQLdataadapter型の変数を用意する

                        DataTable dataTable = new DataTable(); //datatable型の変数を用意する
                        sqlDataAdapter.Fill(dataTable);　　//データベースにcommand.textを送って実行したのち、datatableに答えを戻す

                        dataGridView1.DataSource = dataTable;　//datatableをdatagridviewに入れる
                    }
                    catch (Exception exception)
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

        public void SearchResult()
        {
            string connectionString = @"Data Source=(localdb)\ProjectsV13;Initial Catalog=新規案件登録;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString)) //sqlconnection型の変数を用意する
            {
                using (var command = connection.CreateCommand())　　//creatcommandという　　　変数commandを用意する
                {
                    try
                    {
                        connection.Open(); //データーベースに接続

                        // 各検索条件を取得
                        string project = textBox1.Text.Trim();  // 案件名
                        string company = textBox2.Text.Trim();  // 会社名
                        string client = textBox3.Text.Trim();   // 先方担当者名
                        string programmer = textBox4.Text.Trim(); // プログラマ名
                        string freeword = textBox5.Text.Trim(); // フリーワード
                        string fromDate = dateTimePicker1.Value.ToString("yyyy/MM/dd"); // 納品日
                        string toDate = dateTimePicker2.Value.ToString("yyyy/MM/dd"); // 納品日


                        // SQLの組み立て
                        StringBuilder sql = new StringBuilder();
                        sql.Append(@"SELECT project AS '案件名', company AS '会社名', requestdate AS '依頼日', orderdate AS '受注日', 
                                status AS 'フェーズ', predictionDL AS '納品予定日', deadline AS '納品日', 
                                client1 AS '取引先担当者名１', client1mail AS 'メール', client1tel AS 'TEL', 
                                client2 AS '取引先担当者名２', client2mail AS 'メール', client2tel AS 'TEL', 
                                programmer1 AS 'プログラマ１', programmer1mail AS 'メール', programmer1tel AS 'TEL', 
                                programmer2 AS 'プログラマ２', programmer2mail AS 'メール', programmer2tel AS 'TEL', 
                                programmer3 AS 'プログラマ３', programmer3mail AS 'メール', programmer3tel AS 'TEL', 
                                programmer4 AS 'プログラマ４', programmer4mail AS 'メール', programmer4tel AS 'TEL', 
                                notes AS '備考' 
                         FROM dbo.NewProject 
                         WHERE status = N'納品済' ");

                        // 条件に応じてWHERE句を追加
                        if (!string.IsNullOrEmpty(project))
                        {
                            sql.Append(" AND project LIKE @project ");
                            command.Parameters.AddWithValue("@project", "%" + project + "%");
                        }
                        if (!string.IsNullOrEmpty(company))
                        {
                            sql.Append(" AND company LIKE @company ");
                            command.Parameters.AddWithValue("@company", "%" + company + "%");
                        }
                        if (!string.IsNullOrEmpty(client))
                        {
                            sql.Append(" AND (client1 LIKE @client OR client2 LIKE @client) ");
                            command.Parameters.AddWithValue("@client", "%" + client + "%");
                        }
                        if (!string.IsNullOrEmpty(programmer))
                        {
                            sql.Append(@" AND (programmer1 LIKE @programmer OR programmer2 LIKE @programmer 
                                OR programmer3 LIKE @programmer OR programmer4 LIKE @programmer) ");
                            command.Parameters.AddWithValue("@programmer", "%" + programmer + "%");
                        }
                        if (!string.IsNullOrEmpty(freeword))
                        {
                            sql.Append(@"
                                AND (
                                    project LIKE @freeword OR
                                    company LIKE @freeword OR
                                    client1 LIKE @freeword OR
                                    client2 LIKE @freeword OR
                                    programmer1 LIKE @freeword OR
                                    programmer2 LIKE @freeword OR
                                    programmer3 LIKE @freeword OR
                                    programmer4 LIKE @freeword OR
                                    notes LIKE @freeword
                                )");
                            command.Parameters.AddWithValue("@freeword", "%" + freeword + "%");
                        }

                        // 納品日の絞り込み
                        //sql.Append(" AND deadline = @deadline ");
                        //command.Parameters.AddWithValue("@deadline", deadline);

                        if (dateTimePicker1.Checked && dateTimePicker2.Checked)
                        {
                            sql.Append(" AND deadline BETWEEN @fromDate AND @toDate ");
                            command.Parameters.AddWithValue("@fromDate", dateTimePicker1.Value.Date);
                            command.Parameters.AddWithValue("@toDate", dateTimePicker2.Value.Date);
                        }
                        else if (dateTimePicker1.Checked)
                        {
                            sql.Append(" AND deadline >= @fromDate ");
                            command.Parameters.AddWithValue("@fromDate", dateTimePicker1.Value.Date);
                        }
                        else if (dateTimePicker2.Checked)
                        {
                            sql.Append(" AND deadline <= @toDate ");
                            command.Parameters.AddWithValue("@toDate", dateTimePicker2.Value.Date);
                        }

                        // SQL実行
                        command.CommandText = sql.ToString();

                        SqlDataAdapter adapter = new SqlDataAdapter(command);
                        DataTable table = new DataTable();
                        adapter.Fill(table);

                        dataGridView1.DataSource = table;
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("エラー: " + ex.Message);
                    }
                    finally
                    {
                        connection.Close();
                    }

                    //string keyword = textBox1.Text;

                    //    if (textBox1.Text == "" && textBox2.Text == "" && textBox3.Text == "" && textBox4.Text == "" && textBox5.Text == "")
                    //    {
                    //        //command.text に文字列（SQL文）を入れる
                    //        command.CommandText = @"SELECT project AS '案件名', company AS '会社名', requestdate AS '依頼日', orderdate AS '受注日', status AS 'フェーズ', predictionDL AS '納品予定日', deadline AS '納品日', client1 AS '取引先担当者名１', client1mail AS 'メール', client1tel AS 'TEL', client2 AS '取引先担当者名２', client2mail AS 'メール', client2tel AS 'TEL',　programmer1 AS 'プログラマ１', programmer1mail AS 'メール', programmer1tel AS 'TEL', programmer2 AS 'プログラマ２', programmer2mail AS 'メール', programmer2tel AS 'TEL',　programmer3 AS 'プログラマ３', programmer3mail AS 'メール', programmer3tel AS 'TEL', programmer4 AS 'プログラマ４', programmer4mail AS 'メール', programmer4tel AS 'TEL', notes AS '備考' FROM dbo.NewProject WHERE status =N'納品済'";

                    //    }
                    //    else
                    //    {
                    //        command.CommandText = @"SELECT project AS '案件名', company AS '会社名', requestdate AS '依頼日', orderdate AS '受注日', status AS 'フェーズ', predictionDL AS '納品予定日', deadline AS '納品日', client1 AS '取引先担当者名１', client1mail AS 'メール', client1tel AS 'TEL', client2 AS '取引先担当者名２', client2mail AS 'メール', client2tel AS 'TEL',　programmer1 AS 'プログラマ１', programmer1mail AS 'メール', programmer1tel AS 'TEL', programmer2 AS 'プログラマ２', programmer2mail AS 'メール', programmer2tel AS 'TEL',　programmer3 AS 'プログラマ３', programmer3mail AS 'メール', programmer3tel AS 'TEL', programmer4 AS 'プログラマ４', programmer4mail AS 'メール', programmer4tel AS 'TEL', notes AS '備考' FROM dbo.NewProject WHERE status =N'納品済'AND project　LIKE @keyword";
                    //        command.Parameters.AddWithValue("@keyword", "%" + keyword + "%");
                    //    }

                    //    SqlDataAdapter sqlDataAdapter = new SqlDataAdapter(command); //SQLdataadapter型の変数を用意する

                    //    DataTable dataTable = new DataTable(); //datatable型の変数を用意する
                    //    sqlDataAdapter.Fill(dataTable);　　//データベースにcommand.textを送って実行したのち、datatableに答えを戻す

                    //    dataGridView1.DataSource = dataTable;　//datatableをdatagridviewに入れる
                    //}
                    //catch (Exception exception)
                    //{
                    //    Console.WriteLine(exception.Message);
                    //    throw;
                    //}
                    //finally
                    //{
                    //    connection.Close();
                    //}
                }

            }
        }

        
    }
}

//System.InvalidOperationException: 'ExecuteReader: CommandText プロパティは初期化されていません。'
//この例外は、最初にこの呼び出し履歴 [外部コード]SystemDevelop1.history.LoadProjectList() 場所: history.csSystemDevelop1.history.history_Load(object, System.EventArgs) 場所: history.cs[外部コード] でスローされました
