using Sistema_de_Cadastro_de_Clientes_com_Login;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema_de_Cadastro_de_Clientes_com_Login
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void label5_Click(object sender, EventArgs e) { }

        private void textBox1_TextChanged(object sender, EventArgs e)
        { }

        private void textBox2_TextChanged(object sender, EventArgs e)
        { }
        private void textBox3_TextChanged(object sender, EventArgs e)
        { }

        private void button2_Click(object sender, EventArgs e)
        {
            string nome = textBox6.Text.Trim();
            string usuario = textBox7.Text.Trim();
            string senha = textBox8.Text.Trim();

            if (string.IsNullOrWhiteSpace(nome) || string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(senha))
            {
                MessageBox.Show("Por favor, preencha todos os campos.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string conexaoBanco = "server=localhost;port=3306;database=sistema_clientes;uid=root;pwd=;";


            string queryVerificar = "SELECT COUNT(*) FROM usuarios WHERE usuario = @usuario";


            string queryInserir = "INSERT INTO usuarios (nome, usuario, senha) VALUES (@nome, @usuario, @senha)";

            try
            {
                using (MySqlConnection conexao = new MySqlConnection(conexaoBanco))
                {
                    conexao.Open();


                    using (MySqlCommand cmdVerificar = new MySqlCommand(queryVerificar, conexao))
                    {
                        cmdVerificar.Parameters.AddWithValue("@usuario", usuario);
                        int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                        if (existe > 0)
                        {
                            MessageBox.Show("Este nome de usuário já está cadastrado. Escolha outro.", "Usuário Duplicado", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    using (MySqlCommand cmdInserir = new MySqlCommand(queryInserir, conexao))
                    {
                        cmdInserir.Parameters.AddWithValue("@nome", nome);
                        cmdInserir.Parameters.AddWithValue("@usuario", usuario);
                        cmdInserir.Parameters.AddWithValue("@senha", senha);

                        int linhasAfetadas = cmdInserir.ExecuteNonQuery();

                        if (linhasAfetadas > 0)
                        {
                            MessageBox.Show("Cadastro realizado com sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            IrParaTelaLogin();
                        }
                        else
                        {
                            MessageBox.Show("Não foi possível realizar o cadastro no momento.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar ao banco de dados: " + ex.Message, "Erro Crítico", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            IrParaTelaLogin();
        }
        private void IrParaTelaLogin()
        {
            Form2 telaLogin = new Form2();
            telaLogin.Show();
            this.Hide();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}
