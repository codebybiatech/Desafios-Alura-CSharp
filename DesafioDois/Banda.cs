class Banda
{
    private List<Album> albuns = new List<Album>(); // Lista privada que guarda os álbuns da banda

    public Banda(string nome)  // Inicializa o nome da banda
    {
        Nome = nome;
    }

    public string Nome { get; } // Propriedade somente leitura do nome

    public void AdicionarAlbum(Album album)
    {
        albuns.Add(album);   // Adiciona álbum à lista da banda
    }  

    public void ExibirAlbunsDaBanda()
    {
        Console.WriteLine($"Álbuns da banda {Nome}: \n");  // Exibe o título com o nome da banda

        foreach (var album in albuns)
        {
            Console.WriteLine($"Álbum: {album.Nome} ({album.DuracaoTotal})"); // Lista cada álbum com sua duração total
    }
    }
}
