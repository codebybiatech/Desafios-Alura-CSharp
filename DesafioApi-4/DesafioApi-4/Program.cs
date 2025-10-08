using DesafioApi_4;
using System.Text.Json;
using DesafioApi_4.Filtros;
using DesafioApi_4.Modelos;

using (HttpClient client = new HttpClient()) //sem ; para usar somente dentro do bloco
{
    try
    {
        //Acessando método do objeto
        //Espera a tarefa ser concluída com o await

        string resposta = await client.GetStringAsync("https://guilhermeonrails.github.io/api-csharp-songs/songs.json");
        //Console.WriteLine(resposta);

        //JsonSerializer é a classe do  .NET que lida com conversão entre JSON e objetos C#
        //Deserialize lê o JSON e cria uma lista (List<Musica>) com base na estrutura da classe Musica
        //As propriedades do JSON devem ter o mesmo nome das propriedades da classe Musica para o mapeamento funcionar.
        var musicas = JsonSerializer.Deserialize<List<Musica>>(resposta)!;

        LinqFilter.FiltrarMusicasEmCSharp(musicas);

        //LinqFilter.FiltrarPorGenero(musicas);
        //LinqOrder.ExibirListaDeArtistaOrdenados(musicas);

        //LinqFilter.FiltrarArtistasPorGeneroMusical(musicas, "rock");

        //Console.WriteLine($"Total de músicas: {musicas?.Count}");

        //musicas[0].ExibirDetalhesDaMusica();

        //LinqFilter.FiltrarMusicasDeUmArtista(musicas, "Tyler, The Creator");

        //var musicasPreferidas = new MusicasPreferidas("Guilherme");
        //musicasPreferidas.AdicionarMusicasFavoritas(musicas[1]);
        //musicasPreferidas.AdicionarMusicasFavoritas(musicas[377]);
        //musicasPreferidas.AdicionarMusicasFavoritas(musicas[4]);
        //musicasPreferidas.AdicionarMusicasFavoritas(musicas[6]);
        //musicasPreferidas.AdicionarMusicasFavoritas(musicas[1467]);

        //musicasPreferidas.ExibirMusicasFavoritas();

        //musicasPreferidas.GerarAquivoJson();
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Erro: {ex.Message}");
    }

}






