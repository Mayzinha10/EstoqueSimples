using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EstoqueSimples
{
    public partial class Form1 : Form
    {
        List<Produto> listaDeProdutos = new List<Produto>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdicionar_Click(object sender, EventArgs e)
        {
            Produto novoProduto = new Produto();
            novoProduto.Nome = txtNome.Text;
            novoProduto.Quantidade = (int)numQuantidade.Value;
            listaDeProdutos.Add(novoProduto);
            AtualizarInterface();
        }
        // Função criada por nós para atualizar o que o usuário vê na grade
        private void AtualizarInterface()
        {
            // Limpamos a ligação da tabela com os dados para forçar uma atualização visual
            dgvEstoque.DataSource = null;
            // Conectamos a nossa lista de produtos diretamente à tabela (grade) da tela
            dgvEstoque.DataSource = listaDeProdutos;
            // Disparamos a lógica que verifica se algum item está com estoque baixo
            VerificarAlertasDeEstoque();
            // Limpamos o campo de texto para que o usuário possa digitar o próximo item
            txtNome.Clear();
            // Colocamos o cursor do teclado de volta no campo Nome automaticamente
            txtNome.Focus();
        }
        // Função que percorre a tabela e pinta de vermelho os itens críticos
        private void VerificarAlertasDeEstoque()
        {
            // O loop 'foreach' vai olhar para cada linha (Row) existente na grade de dados
            foreach (DataGridViewRow linha in dgvEstoque.Rows)
            {
                // Extraímos o valor da célula que pertence à coluna "Quantidade" desta linha
                int qtd = (int)linha.Cells["Quantidade"].Value;
                // Se a quantidade for estritamente menor que 5 unidades

                if (qtd < 5)
                {
                    // Alteramos a cor de fundo (Back Color) da linha inteira para Vermelho
                    linha.DefaultCellStyle.BackColor = Color.Red;
                    // Alteramos a cor da letra (Fore Color) para Branco para manter o contraste
                    linha.DefaultCellStyle.ForeColor = Color.White;
                }
                else
                {
                    // Caso o estoque seja 5 ou mais, garantimos que a linha use as cores padrão
                    linha.DefaultCellStyle.BackColor = Color.White;
                    linha.DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }
    }
}
