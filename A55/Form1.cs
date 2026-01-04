using System.Text;

namespace A55
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog1 = new OpenFileDialog(); //Da o comando para abrir a janela de seleção de arquivos
            openFileDialog1.Filter = "Obscure 2|*.lng|Todos os arquivos (*.*)|*.*"; //Define os tipos de arquivos que podem ser abertos
            openFileDialog1.Title = "Abrir arquivo..."; //Define o título da janela
            openFileDialog1.Multiselect = true; //Permite selecionar múltiplos arquivos

            if (openFileDialog1.ShowDialog() == DialogResult.OK) //Se o usuário clicar em OK na janela de seleção de arquivos
            {
                foreach (String file in openFileDialog1.FileNames) //Loop para fazer a extração com cada arquivo selecionado
                {
                    using (BinaryReader br = new BinaryReader(File.OpenRead(file))) //Abre o arquivo selecionado para leitura
                    {
                        int magic = br.ReadInt32(); //Lê o valor magic
                        int quantidadetextos = br.ReadInt32(); //Lê a quantidade de strings (texto)

                        string todosOsTextos = ""; //String que irá armazenar todos os textos lidos

                        for (int i = 0; i < quantidadetextos; i++)
                        {
                            int id = br.ReadInt32(); //Lê o ID do texto
                            int quantidadeblocos = br.ReadInt32(); //Lê a quantidade de blocos de texto
                            int idtextobloco = br.ReadInt32(); //Lê o valor desconhecido
                            int quantidadeletras = br.ReadInt32(); //Lê quantas letras o texto possui

                            if (quantidadeblocos > 1) //Se o local possuir mais de um bloco
                            {
                                for (int b = 1; b < quantidadeblocos; b++) //Loop para ler todos os blocos de texto
                                {
                                    byte[] textolidodobloco = new byte[quantidadeletras]; //Cria um array para armazenar os valores lidos

                                    for (int j = 0; j < quantidadeletras; j++) //Loop para ler todas as letras do texto
                                    {
                                        textolidodobloco[j] = br.ReadByte(); //Lê cada valor do texto e armazena no array
                                    }

                                    todosOsTextos += Encoding.UTF8.GetString(textolidodobloco).Replace("\r\n", "<ql>") + "\r\n"; //Converte os valores lidos em texto e adiciona na string que armazena todos os textos

                                    if (b <= quantidadeblocos) //Se ainda houver blocos para ler
                                    {
                                        idtextobloco = br.ReadInt32(); //Lê o valor do ID
                                        quantidadeletras = br.ReadInt32(); //Lê quantas letras o texto possui
                                    }
                                }
                            }

                            //Caso tiver só um texto no bloco ou após ler todos os blocos, lê o texto

                            byte[] textolido = new byte[quantidadeletras]; //Cria um array para armazenar os valores lidos

                            for (int j = 0; j < quantidadeletras; j++) //Loop para ler todas as letras do texto
                            {
                                textolido[j] = br.ReadByte(); //Lê cada valor do texto e armazena no array
                            }

                            //Encoding.UTF8 converte os valores lidos em texto
                            //Replace("\r\n", "<ql>") substitui as quebras de linha por <ql>
                            //O + "\r\n" adiciona uma quebra de linha após cada texto lido, para separar as linhas no arquivo .txt
                            todosOsTextos += Encoding.UTF8.GetString(textolido).Replace("\r\n", "<ql>") + "\r\n"; //Converte os valores lidos em texto e adiciona na string que armazena todos os textos
                        }

                        //Salva todos os textos lidos em um arquivo .txt na mesma pasta do arquivo original
                        File.WriteAllText(Path.Combine(Path.GetDirectoryName(file), Path.GetFileNameWithoutExtension(file)) + ".txt", todosOsTextos);
                    }
                }
                MessageBox.Show("Terminado!"); //Mostra uma mensagem quando terminar a extração
            }
        }
    }
}
