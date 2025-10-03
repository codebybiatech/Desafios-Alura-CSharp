class Album
{
    private List<Musica> musicas =  new List<Musica>(); //atributo privado do tipo lista de musicas

    public Album(string nome)
    {
        Nome = nome; // Inicializa o nome do álbum
    }

    public string Nome { get; } // Propriedade somente leitura do nome
    public int DuracaoTotal => musicas.Sum(m => m.Duracao);   // Calcula a soma das durações das músicas com uma função curta "=>" e lambda que pega cada música m e retorna sua duração



    public void AdicionarMusica(Musica musica)
    {
        musicas.Add(musica);    // Adiciona música à lista
    }

    public void ExibirMusicasDoAlbum()
    {
        Console.WriteLine($"Lista de músicas do álbum {Nome}: \n");
        foreach (var musica in musicas)    //Percorre toda as músicas da lista e exibe o nome de cada uma
        {
            Console.WriteLine($"Música: {musica.Nome}");
        }
        Console.WriteLine($"\nDuração total do álbum: {DuracaoTotal} segundos"); //Mostra a soma de todas as durações (propriedade DuracaoTotal)
    }
}