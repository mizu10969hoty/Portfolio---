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
    public partial class NewProject : Form
    {
        private Top _parentForm;  // ← Topフォームを保持する変数を追加！
        public NewProject(Top parentForm)  // ← Topを受け取るコンストラクタ！
        {
            InitializeComponent();
            _parentForm = parentForm;　// 受け取ったTopを保存しておく
        }

        private void AnkenTouroku_Load(object sender, EventArgs e)
        {

        }

        //新規案件登録
        private void label15_Click(object sender, EventArgs e)
        {

        }

        //案件名
        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        //会社名
        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //依頼日
        private void label3_Click(object sender, EventArgs e)
        {

        }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        //受注日
        private void label4_Click(object sender, EventArgs e)
        {

        }
        private void dateTimePicker2_ValueChanged(object sender, EventArgs e)
        {

        }

        //フェーズ
        private void label5_Click(object sender, EventArgs e)
        {

        }
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //納品予定日
        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void dateTimePicker3_ValueChanged(object sender, EventArgs e)
        {

        }

        //納品日
        private void label7_Click(object sender, EventArgs e)
        {

        }
        private void dateTimePicker4_ValueChanged(object sender, EventArgs e)
        {

        }

        //先方担当者１
        private void label8_Click(object sender, EventArgs e)
        {

        }
        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //先方担当者２
        private void label9_Click(object sender, EventArgs e)
        {

        }
        private void comboBox4_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //プログラマ１
        private void label10_Click(object sender, EventArgs e)
        {

        }
        private void comboBox5_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //プログラマ２
        private void label11_Click(object sender, EventArgs e)
        {

        }
        private void comboBox6_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //プログラマ３
        private void label12_Click(object sender, EventArgs e)
        {

        }
        private void comboBox7_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //プログラマ４
        private void label13_Click(object sender, EventArgs e)
        {

        }
        private void comboBox8_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        //備考
        private void label14_Click(object sender, EventArgs e)
        {

        }
        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        //新規案件登録ボタン
        private void button1_Click(object sender, EventArgs e)
        {
            string project = textBox1.Text;
            string company = textBox2.Text;
            string requestdate = dateTimePicker1.CustomFormat;
            string orderdate = dateTimePicker2.CustomFormat;
            string status = comboBox1.Text;
            string predictionDL = dateTimePicker3.CustomFormat;
            string deadline = dateTimePicker4.CustomFormat;
            string client1 = textBox3.Text;
            string client2 = textBox4.Text;
            string programmer1 = textBox5.Text;
            string programmer2 = textBox6.Text;
            string programmer3 = textBox7.Text;
            string programmer4 = textBox8.Text;
            string notes = textBox9.Text;


                string connectionString = @"Data Source=(localdb)\ProjectsV13;Initial Catalog=新規案件登録;Integrated Security=True;Connect Timeout=30;Encrypt=False;TrustServerCertificate=False;ApplicationIntent=ReadWrite;MultiSubnetFailover=False";

                using (SqlConnection connection = new SqlConnection(@connectionString))　//←データベースとつなぐパイプみたいなもの
                {
                    using (var command = connection.CreateCommand())  //←SQL文を送る命令文みたいなもの
                    {

                        try
                        {
                            connection.Open();

                            command.CommandText = @"INSERT INTO dbo.NewProject (project, company, requestdate, orderdate, status, predictionDL, deadline, client1, client1mail, client1tel, client2, client2mail, client2tel, programmer1, programmer1mail, programmer1tel, programmer2, programmer2mail, programmer2tel, programmer3, programmer3mail, programmer3tel, programmer4, programmer4mail, programmer4tel, notes) VALUES (@project, @company, @requestdate, @orderdate, @status, @predictionDL, @deadline, @client1, @client1mail, @client1tel, @client2, @client2mail, @client2tel, @programmer1, @programmer1mail, @programmer1tel, @programmer2, @programmer2mail, @programmer2tel, @programmer3, @programmer3mail, @programmer3tel, @programmer4, @programmer4mail, @programmer4tel, @notes)"; //テーブル名がtableのままだとよくある名としてPCが読み取ってくれないので、[]をつける。もしくは別のマイナーでない名前に変更する
                            command.Parameters.Add("@project", SqlDbType.NVarChar).Value = textBox1.Text; //()の中は引数。()の中を渡したら戻り値で戻してきている
                            command.Parameters.Add("@company", SqlDbType.NVarChar).Value = textBox2.Text;  //Parameters.Addで
                            command.Parameters.Add("@requestdate", SqlDbType.Date).Value = dateTimePicker1.Value; 　//１つめ（第一引数）はSQL文の中の@projectと一致したものだけ文字を置き換える
                            command.Parameters.Add("@orderdate", SqlDbType.Date).Value = dateTimePicker2.Value;　　　//２つめ（第二引数）はなんの型で渡すかを提示。C＃では文字列はstring。DBではNVarChar
                            command.Parameters.Add("@status", SqlDbType.NVarChar).Value = comboBox1.SelectedItem.ToString();    //SQLの中にSqlDbTypeのクラスの中の型を引っ張ってきてくれている。
                            command.Parameters.Add("@predictionDL", SqlDbType.Date).Value = dateTimePicker3.Value;　　//Addの上でカーソル合わせると、戻り値の説明が出てくる。
                            command.Parameters.Add("@deadline", SqlDbType.Date).Value = dateTimePicker4.Value;       //PCの中のSQLの中の既存のプログラミングが動いて、sqlDbTypeの変数の中に、設定した変数、例えばtextBox1.Textが入るみたいなイメージ
                            command.Parameters.Add("@client1", SqlDbType.NVarChar).Value = textBox3.Text;
                            command.Parameters.Add("@client1mail", SqlDbType.NVarChar).Value = textBox10.Text;
                            command.Parameters.Add("@client1tel", SqlDbType.NVarChar).Value = textBox16.Text;
                            command.Parameters.Add("@client2", SqlDbType.NVarChar).Value = textBox4.Text;
                            command.Parameters.Add("@client2mail", SqlDbType.NVarChar).Value = textBox11.Text;
                            command.Parameters.Add("@client2tel", SqlDbType.NVarChar).Value = textBox17.Text;
                            command.Parameters.Add("@programmer1", SqlDbType.NVarChar).Value = textBox5.Text;
                            command.Parameters.Add("@programmer1mail", SqlDbType.NVarChar).Value = textBox12.Text;
                            command.Parameters.Add("@programmer1tel", SqlDbType.NVarChar).Value = textBox18.Text;
                            command.Parameters.Add("@programmer2", SqlDbType.NVarChar).Value = textBox6.Text;
                            command.Parameters.Add("@programmer2mail", SqlDbType.NVarChar).Value = textBox13.Text;
                            command.Parameters.Add("@programmer2tel", SqlDbType.NVarChar).Value = textBox19.Text;
                            command.Parameters.Add("@programmer3", SqlDbType.NVarChar).Value = textBox7.Text;
                            command.Parameters.Add("@programmer3mail", SqlDbType.NVarChar).Value = textBox14.Text;
                            command.Parameters.Add("@programmer3tel", SqlDbType.NVarChar).Value = textBox20.Text;
                            command.Parameters.Add("@programmer4", SqlDbType.NVarChar).Value = textBox8.Text;
                            command.Parameters.Add("@programmer4mail", SqlDbType.NVarChar).Value = textBox15.Text;
                            command.Parameters.Add("@programmer4tel", SqlDbType.NVarChar).Value = textBox21.Text;
                            command.Parameters.Add("@notes", SqlDbType.NVarChar).Value = textBox9.Text;

                        
                        command.ExecuteNonQuery();
                            MessageBox.Show("登録できました");

                        }
                        catch (Exception exception)
                        {
                            MessageBox.Show("エラーが発生しました");
                            Console.WriteLine(exception.Message);
                            throw;
                        }
                        //finally
                        //{
                        //    connection.Close();
                        //}
                    }
                }
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            _parentForm.RefreshGridView();  // ← Topのデータグリッドを更新！
            this.Close();
        }

        private void label16_Click(object sender, EventArgs e)
        {

        }
    }
}



//System.Data.SqlClient.SqlException: 'Cannot insert the value NULL into column 'Id', table '新規案件登録.dbo.Table'; column does not allow nulls. INSERT fails.
//The statement has been terminated.'

//System.Data.SqlClient.SqlException: 'The parameterized query '(@project nvarchar(2),@company nvarchar(2),@requestdate nvarchar' expects the parameter '@requestdate', which was not supplied.'

//System.Data.SqlClient.SqlException: 'The parameterized query '(@project nvarchar(2),@company nvarchar(4000),@requestdate date,' expects the parameter '@company', which was not supplied.'

//System.Data.SqlClient.SqlException: 'The parameterized query '(@project nvarchar(2),@company nvarchar(23),@requestdate date,@o' expects the parameter '@requestdate', which was not 

//System.Data.SqlClient.SqlException: 'There are more columns in the INSERT statement than values specified in the VALUES clause. The number of values in the VALUES clause must match the number of columns specified in the INSERT statement.'

//System.Data.SqlClient.SqlException: 'String or binary data would be truncated.The statement has been terminated.'

//System.Data.SqlClient.SqlException: 'Violation of PRIMARY KEY constraint 'PK__NewProje__3214EC07BFE44B4F'. Cannot insert duplicate key in object 'dbo.NewProject'. The duplicate key value is (1).

//System.Data.SqlClient.SqlException: 'The parameterized query '(@project nvarchar(4000),@company nvarchar(4000),@requestdate da' expects the parameter '@company', which was not supplied.'

//System.NullReferenceException: 'オブジェクト参照がオブジェクト インスタンスに設定されていません。'System.Windows.Forms.ComboBox.SelectedItem.get が null を返しました。

//System.Data.SqlClient.SqlException: 'The parameterized query '(@project nvarchar(4000),@company nvarchar(3),@requestdate date,' expects the parameter '@requestdate', which was not supplied.'

//System.Data.SqlClient.SqlException: 'Must declare the scalar variable "@id".'

//System.Data.SqlClient.SqlException: 'Cannot insert the value NULL into column 'Id', table '新規案件登録.dbo.NewProject'; column does not allow nulls. INSERT fails.The statement has been terminated.'

//System.Data.SqlClient.SqlException: 'String or binary data would be truncated.The statement has been terminated.'  →**「入れようとしてるデータが、カラムのサイズより長い」**ときに出るエラーだよ。

//System.Data.SqlClient.SqlException: 'There are more columns in the INSERT statement than values specified in the VALUES clause. The number of values in the VALUES clause must match the number of columns specified in the INSERT statement.' これは何のエラー？→そのエラーは SQLのINSERT文で「列の数と値の数が合ってないよ〜」って怒られてるエラーだよ！
//There are more columns in the INSERT statement than values specified in the VALUES clause.→「列の数が多すぎて、対応する値が足りません」
//The number of values in the VALUES clause must match the number of columns specified in the INSERT statement.→「列と値の数は同じじゃないとダメです」
//今のSQL文では、VALUES の数と INSERT のカラム数が 合っていない よ！
//今のままのINSERT文（一部省略）：
//sql
//コピーする
//編集する
//INSERT INTO dbo.NewProject (
//  project, company, requestdate, orderdate, status, predictionDL, deadline,
//  client1, client1mail, client1tel, client2, client2mail, client2tel,
//  programmer1, programmer1mail, programmer1tel, programmer2, programmer2mail, programmer2tel,
//  programmer3, programmer3mail, programmer3tel, programmer4, programmer4mail, programmer4tel, notes
//)
//VALUES(
//  @project, @company, @requestdate, @orderdate, @status, @predictionDL, @deadline,
//  @client1, @client1mail, @client1tel, @client2, @programmer1, @programmer2,
//  @programmer3, @programmer4, @notes
//)