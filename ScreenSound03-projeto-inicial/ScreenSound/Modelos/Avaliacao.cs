namespace ScreenSound.Modelos;

internal class Avaliacao //Apenas o projeto enxerga
{
    public Avaliacao(int nota)
    {
        if (nota < 0) nota = 0;
        if (nota > 10) nota = 10;
        Nota = nota;
    }

    public int Nota { get; }


    public static Avaliacao Parse(string texto) //Método estático(não precisamos de new, podemos chamar ditreto pelo tipo) para converter string em Avaliacao
    {
        int nota = int.Parse(texto);
        return new Avaliacao(nota);
    }
}

