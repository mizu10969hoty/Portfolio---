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
    public partial class ChangeProject : Form


    {

        private int _id;  // ← フィールドとしてIDを保持
        public ChangeProject(Top parentForm, int id) //ChangeProjectのコンストラクタ（画面を作る時に呼ばれる関数）
        {
            InitializeComponent();　//画面のセットアップ
            _parentForm = parentForm;　//読んだ元の画面（Topフォーム）を覚えておくための変数
            _id = id;  // ← 保存！受け取ったIDを覚えておくための変数
            LoadProjectData(id);　//idに基づく処理を書く！→受け取ったIDの案件データを読み込む
        }

        private void ChangeProject_Load(object sender, EventArgs e)
        {

        }

        private void LoadProjectData(int id)　//ChangeProjectでデータを読み込む関数
        {
            string connectionString = @"Data Source=(localdb)\ProjectsV13;Initial Catalog=新規案件登録;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();　//データベースの接続

                using (SqlCommand command = connection.CreateCommand())　//SqlcommandはSQL文を作る。
                {
                    command.CommandText = "SELECT * FROM NewProject WHERE id = @id";　//idが一致する案件データを取得するSQL文
                    command.Parameters.AddWithValue("@id", id);　//SQL文の「@id」に変数idの値をセット

                    using (SqlDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())　//もしデータがあれば。reader.Read()は１件だけデータがあるか確かめる
                        {
                            // ここでフォームの TextBox や ComboBox に値をセット！→取得したデータを用意したテキストボックスやコンボボックスに入れる。
                            textBox1.Text = reader["project"].ToString();
                            textBox2.Text = reader["company"].ToString();
                            dateTimePicker1.Value = (DateTime)reader["requestdate"];
                            dateTimePicker2.Value = (DateTime)reader["orderdate"];
                            comboBox1.SelectedItem = reader["status"].ToString();
                            dateTimePicker3.Value = (DateTime)reader["predictionDL"];
                            dateTimePicker4.Value = (DateTime)reader["deadline"];
                            textBox3.Text = reader["client1"].ToString();
                            textBox4.Text = reader["client2"].ToString();
                            textBox5.Text = reader["programmer1"].ToString();
                            textBox6.Text = reader["programmer2"].ToString();
                            textBox7.Text = reader["programmer3"].ToString();
                            textBox8.Text = reader["programmer4"].ToString();
                            textBox9.Text = reader["notes"].ToString();
                            textBox10.Text = reader["client1mail"].ToString();
                            textBox11.Text = reader["client2mail"].ToString();
                            textBox12.Text = reader["programmer1mail"].ToString();
                            textBox13.Text = reader["programmer2mail"].ToString();
                            textBox14.Text = reader["programmer3mail"].ToString();
                            textBox15.Text = reader["programmer4mail"].ToString();
                            textBox16.Text = reader["client1tel"].ToString();
                            textBox17.Text = reader["client2tel"].ToString();
                            textBox18.Text = reader["programmer1tel"].ToString();
                            textBox19.Text = reader["programmer2tel"].ToString();
                            textBox20.Text = reader["programmer3tel"].ToString();
                            textBox21.Text = reader["programmer4tel"].ToString();
                            // ...他にも必要な分だけ続けて
                        }
                    }
                }
            }
        }


        private Top _parentForm;

        private void button1_Click(object sender, EventArgs e)
        {

            string connectionString = @"Data Source=(localdb)\ProjectsV13;Initial Catalog=新規案件登録;Integrated Security=True";

            using (SqlConnection connection = new SqlConnection(@connectionString))
            {
                using (var command = connection.CreateCommand())
                {

                    try
                    {
                        connection.Open();　//DBに接続

                        //SQLのUPDATE文。IDに合う行の内容を画面の値で上書きする
                        command.CommandText = @"UPDATE dbo.NewProject SET project=@Project, company=@Company, requestdate=@Requestdate, orderdate=@Orderdate, status=@Status, predictionDL=@PredictionDL, deadline=@Deadline, client1=@Client1, client1mail=@Client1mail, client1tel=@Client1tel, client2=@Client2, client2mail=@Client2mail, client2tel=@Client2tel, programmer1=@Programmer1, programmer1mail=@Programmer1mail, programmer1tel=@Programmer1tel, programmer2=@Programmer2, programmer2mail=@Programmer2mail, programmer2tel=@Programmer2tel, programmer3=@Programmer3, programmer3mail=@Programmer3mail, programmer3tel=@Programmer3tel, programmer4=@Programmer4, programmer4mail=@Programmer4mail, programmer4tel=@Programmer4tel, notes=@Notes WHERE id=@Id";

                        //各@パラメーターにテキストボックスやコンボボックスの値を入れる
                        command.Parameters.Add("@project", SqlDbType.NVarChar).Value = textBox1.Text; //()の中は引数。()の中を渡したら戻り値で戻してきている
                        command.Parameters.Add("@company", SqlDbType.NVarChar).Value = textBox2.Text;  //Parameters.Addで
                        command.Parameters.Add("@requestdate", SqlDbType.Date).Value = dateTimePicker1.Value;  //１つめ（第一引数）はSQL文の中の@projectと一致したものだけ文字を置き換える
                        command.Parameters.Add("@orderdate", SqlDbType.Date).Value = dateTimePicker2.Value;   //２つめ（第二引数）はなんの型で渡すかを提示。C＃では文字列はstring。DBではNVarChar
                        //command.Parameters.Add("@status", SqlDbType.NVarChar).Value = comboBox1.SelectedItem.ToString();    //SQLの中にSqlDbTypeのクラスの中の型を引っ張ってきてくれている。
                        command.Parameters.Add("@status", SqlDbType.NVarChar).Value = comboBox1.SelectedItem != null ? comboBox1.SelectedItem.ToString() : (object)DBNull.Value; //comboBox1がnullでもエラーにならないようにこの書き方！
                        command.Parameters.Add("@predictionDL", SqlDbType.Date).Value = dateTimePicker3.Value;  //Addの上でカーソル合わせると、戻り値の説明が出てくる。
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
                        command.Parameters.Add("@Id", SqlDbType.Int).Value = _id;

                        command.ExecuteNonQuery();　//SQLくぉ実行（戻り値なし、データを書き換えるだけ。）→更新実行。

                        MessageBox.Show("更新しました。");

                        _parentForm.RefreshGridView();  // ← これでForm1のDataGridView更新される。【Top】の表を再表示

                        this.Close();　//画面を閉じる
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

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            // 確認ダイアログ
            DialogResult result = MessageBox.Show("本当に削除してもよろしいですか？", "確認", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                string connectionString = @"Data Source=(localdb)\ProjectsV13;Initial Catalog=新規案件登録;Integrated Security=True";

                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    using (SqlCommand command = connection.CreateCommand())
                    {
                        try
                        {
                            connection.Open();

                            command.CommandText = "DELETE FROM NewProject WHERE id = @id";
                            command.Parameters.Add("@id", SqlDbType.Int).Value = _id;

                            int rows = command.ExecuteNonQuery();

                            if (rows > 0)
                            {
                                MessageBox.Show("削除しました！");
                                _parentForm.RefreshGridView();  // ←親フォームを更新！
                                this.Close(); // フォームを閉じる
                            }
                            else
                            {
                                MessageBox.Show("削除できませんでした。データが存在しない可能性があります。");
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("エラーが発生しました：" + ex.Message);
                        }
                    }
                }
            }
        }
    }
}



//①ダブルクリックしたら、選ばれているIDを取得する
//②次画面に遷移するついでにデータも飛ばす
//③テキストボックスの画面でSQL文を実行して、各テクストボックスにデータを入れる