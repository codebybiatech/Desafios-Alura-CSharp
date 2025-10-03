class Musica //classe como um molde pra criar instancias (objetos). Ela agrupa atributos (caracteristicas) e metodos (comportamentos)
{
	public Musica(Banda artista, string nome)
	{
		Artista = artista; // Associa música a uma banda
        Nome = nome;  // Define o nome da música
    }

	public string Nome { get; }
    public Banda Artista { get; } 
    public int Duracao { get; set; }
    public bool Disponivel { get; set; } 
	public string DescricaoResumida => $"A música {Nome} do artista {Artista} tem duração de {Duracao} segundos."; // Propriedade que retorna resumo da música (expression-bodied property)


    //public Genero Genero { get; set; } //associação entre as classes Musica e Genero 


    public void ExibirFichaTecnica()
	{
		Console.WriteLine($"Nome: {Nome}");
		Console.WriteLine($"Artista: {Artista.Nome}");
		Console.WriteLine($"Duração: {Duracao}");

		if (Disponivel) // Verifica disponibilidade
        {
			Console.WriteLine("Disponível nas plataformas de streaming");
		}
		else
		{
				Console.WriteLine("Indisponível nas plataformas de streaming");
		}
	}
}