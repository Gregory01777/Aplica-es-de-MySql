using MySql.Data.MySqlClient;
using System;
using System.Windows.Forms;

namespace Sistema_de_Registro_de_Chamados_de_TI
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }

        private void button1_Click(object sender, EventArgs e)
        {
            string nome = textBox1.Text.Trim();
            string usuario = textBox2.Text.Trim();
            string senha = textBox3.Text.Trim();

            if (string.IsNullOrEmpty(nome) || string.IsNullOrEmpty(usuario) || string.IsNullOrEmpty(senha))
            {
                MessageBox.Show("Por favor, preencha todos os campos!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string conexaoBanco = "server=localhost;port=3306;database=sistema_chamados_ti;uid=root;pwd=;";

            using (MySqlConnection conexao = new MySqlConnection(conexaoBanco))
            {
                try
                {
                    conexao.Open();

                    string queryVerificar = "SELECT COUNT(*) FROM usuarios WHERE usuario = @usuario";
                    using (MySqlCommand cmdVerificar = new MySqlCommand(queryVerificar, conexao))
                    {
                        cmdVerificar.Parameters.AddWithValue("@usuario", usuario);
                        int usuarioExiste = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                        if (usuarioExiste > 0)
                        {
                            MessageBox.Show("Este nome de usuário já está em uso!", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return; 
                        }
                    }

                    string queryInserir = "INSERT INTO usuarios (nome, usuario, senha) VALUES (@nome, @usuario, @senha)";
                    using (MySqlCommand cmdInserir = new MySqlCommand(queryInserir, conexao))
                    {
                        cmdInserir.Parameters.AddWithValue("@nome", nome);
                        cmdInserir.Parameters.AddWithValue("@usuario", usuario);
                        cmdInserir.Parameters.AddWithValue("@senha", senha);

                        cmdInserir.ExecuteNonQuery();
                    }

                    MessageBox.Show("Usuário cadastrado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Erro ao conectar ou salvar no banco: " + ex.Message, "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Form4 form4 = new Form4();
            form4.Show();
            this.Hide();
        }
    }
}