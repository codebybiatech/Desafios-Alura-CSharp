Banda queen = new Banda("Queen"); // Cria objeto banda Queen

Album albumDoQueen = new Album("A Night at the Opera"); // Cria álbum da banda

Musica musica1 = new Musica(queen, "Bohemian Rhapsody") // Cria música ligada à banda
{
    Duracao = 354,      // duração em segundos
    Disponivel = true, // música disponível

};

    Musica musica2 = new Musica(queen, "Love of my life")
{
    Duracao = 213,
    Disponivel = false,  
};


albumDoQueen.AdicionarMusica(musica1); // adiciona música1 ao álbum
albumDoQueen.AdicionarMusica(musica2);
queen.AdicionarAlbum(albumDoQueen); // adiciona álbum à banda


musica1.ExibirFichaTecnica();  // mostra detalhes da música1
musica2.ExibirFichaTecnica();
albumDoQueen.ExibirMusicasDoAlbum(); // lista todas as músicas do álbum
queen.ExibirAlbunsDaBanda();      // lista todos os álbuns da banda