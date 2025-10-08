
namespace DesafioApi_4.Filtros;

internal class LinqOrder
{
    public static void ExibirListaDeArtistaOrdenados(List<Musica> musica)
    {
        var artistasOrdenados = musica.OrderBy(musica => musica.Artista).Select(musica => musica.Artista).Distinct().ToList();
        Console.WriteLine("Lista de artistas ordenados:");
        foreach (var artista in artistasOrdenados)
            {
            Console.WriteLine($"- {artista}");
        }
    }
}
