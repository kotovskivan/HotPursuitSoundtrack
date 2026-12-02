HOT PURSUIT SOUNDTRACK  v1.0
Suas próprias músicas no Need for Speed Hot Pursuit (2010) e no Hot Pursuit Remastered — um programa para os dois jogos.
Ferramenta gratuita feita por fãs: Kitivski + Claude. NÃO é afiliada à Electronic Arts, Criterion Games ou Stellar Entertainment.
Site: https://kotovskivan.github.io/HotPursuitSoundtrack/
Tradução feita com IA (Claude).

=====================================================================
O QUE ELE FAZ
  - Ligar e desligar as faixas do jogo: 27 faixas de corrida e 6 de perseguição.
  - Adicionar suas músicas (mp3, flac, wav, ogg, m4a) como faixas NOVAS. O aviso de faixa no jogo
    mostra o seu título e artista.
  - Cinco lugares, cada um com suas músicas: CORRIDAS (com duelos e online), CONTRA O RELÓGIO, RAPID RESPONSE,
    DIREÇÃO LIVRE, PERSEGUIÇÕES (eventos Hot Pursuit e Interceptor, e perseguições).
  - "Perseguição: entrada suave" — numa perseguição a música entra do silêncio em 0–10 segundos,
    em vez de começar de repente no volume máximo.
  - Músicas do YouTube / YT Music: um link para uma música, playlist ou álbum.
    Se for um clipe, o programa pega a mesma música do YT Music — sem as introduções e cenas do clipe.
  - Spotify e Deezer: um link para uma música, álbum ou playlist (Spotify — até 100 músicas por link; playlist maior —
    como arquivo .csv do exportify.app). De lá vem só a lista — as músicas são baixadas do YT Music.
  - Volume de cada música: 0–300 %, "Auto" e proteção contra sobrecarga.
  - Busca, filtro, "Selecionar" várias músicas → "Ações com selecionadas": onde toca, ligar / desligar em todo lugar, volume, apagar.
  - Perfis: conjuntos diferentes de faixas, troca com um clique.
  - 2010 e Remastered: a chave em "Jogo e perfis". Cada jogo guarda a sua própria cópia dos arquivos originais.
  - A janela fala 14 idiomas e parece o menu do jogo. As animações podem ser desligadas (⚙ Configurações).
  - Steam Deck / SteamOS: um zip separado — HotPursuitSoundtrack-1.0-SteamOS.zip (com o próprio README).

VOCÊ PRECISA
  - Windows 10 ou 11 (o Microsoft Edge já vem no sistema — a janela usa ele).
  - Need for Speed Hot Pursuit Remastered (Steam ou EA app) e / ou Need for Speed Hot Pursuit 2010 (Steam).
  - Mais nada: nem Frosty, nem gerenciador de mods, nem Python ou .NET.

COMO USAR
  1. Extraia o zip INTEIRO numa pasta normal (Área de Trabalho, Documentos, D:\Mods…),
     não em Program Files.
  2. Abra "Hot Pursuit Soundtrack.exe".
  3. Escolha o idioma e aceite os termos. O programa encontra o jogo sozinho
     (primeiro o Remastered). Não é esse — "Jogo e perfis" → Jogo: 2010 / Remastered,
     ou ⚙ Configurações (embaixo) → Pasta do jogo.
  4. + Adicionar música → escolha um arquivo → marque onde toca → Salvar.
     Ou ▶ Do YT Music / ♫ Do Spotify / ♫ Do Deezer → cole um link.
     Todas as músicas ficam na pasta "Music" ao lado do programa, uma pasta numerada por música:
     Music\1\, Music\2\… — é a ordem na janela. "+ Adicionar música" cria a próxima pasta sozinha.
     À mão: uma pasta numerada nova com o arquivo da música + uma imagem (jpg, png) para a capa.
     Apagou a pasta — a música some do programa.
     A capa é só para a janela do programa — o jogo não tem capas de faixa.
  5. Cada lugar precisa de pelo menos uma música (o jogo precisa ter o que tocar lá).
  6. FECHE O JOGO e clique em "Instalar no jogo". O programa grava as músicas direto na pasta do jogo;
     na primeira vez guarda uma cópia dos arquivos originais (pasta data\backup).
  7. Abra o jogo. Nas corridas — suas músicas, o aviso de faixa mostra os nomes delas.
  Depois de qualquer mudança (marcações, músicas, outro perfil) — "Instalar no jogo" de novo.
  2010 e Remastered são instalados separadamente: troque o jogo e clique em "Instalar no jogo" mais uma vez.

RESTAURAR ORIGINAL
  "Restaurar original" devolve os arquivos de música do próprio jogo, byte a byte, a partir de data\backup.
  "Verificar integridade dos arquivos" na Steam também devolve os originais (suas músicas saem do jogo —
  clique em "Instalar no jogo" de novo). Depois de uma atualização do jogo, o programa percebe e usa os arquivos novos
  como originais.

OFFLINE
  O programa muda os arquivos de música do jogo. Online (corridas com outros jogadores, Autolog) — por sua conta e risco:
  por garantia, clique em "Restaurar original" antes de jogar online.

JOGO EM PROGRAM FILES (EA app)
  Se o jogo está em Program Files, o Windows não deixa o programa gravar lá — a janela diz
  "Sem acesso à pasta do jogo". Feche o programa e abra como administrador
  (botão direito no exe → "Executar como administrador").

"O WINDOWS PROTEGEU O COMPUTADOR" / "EDITOR DESCONHECIDO"
  O programa não é assinado com um certificado pago, por isso o Windows SmartScreen avisa.
  Clique em "Mais informações" → "Executar assim mesmo". O código-fonte está na pasta "source".

O QUE TEM NA PASTA
  Hot Pursuit Soundtrack.exe   o programa
  app\web                      a janela (páginas, textos em 14 idiomas)
  app\encoder                  codificador de áudio da EA do plugin Sound Editor do Frosty Editor — converte a música para o formato do jogo
  app\yt-dlp.exe               baixa músicas do YouTube / YT Music (Unlicense)
  source\                      código-fonte do programa (GPL v3)
  README\                      este texto em outros idiomas
  data\                        criada na primeira execução: suas configurações, cópias dos arquivos originais do jogo, músicas no formato do jogo, log
  Music\                       suas músicas, uma pasta numerada cada: arquivo, capa, song.json (artista, título)
  THIRD-PARTY.txt              o que usamos, autores, licenças, links
  Nenhum arquivo do jogo ou da EA vem junto.

SE ALGO NÃO FUNCIONAR
  - O log é data\log.txt ("Log" em "Jogo e perfis").
  - "Feche o jogo e tente de novo" — o jogo estava aberto e bloqueava os arquivos.
  - A música não mudou — o jogo estava fechado durante a instalação? O jogo certo está escolhido (2010 / Remastered)?
  - Começar do zero: "Restaurar original", feche o programa e apague a pasta "data" (as músicas em Music ficam).
  - "Relatar um bug" (embaixo na janela) — descreva o que fez e cole o fim do log.

REMOVER
  Clique em "Restaurar original" em cada jogo (2010 e Remastered) e depois apague esta pasta.
  Já apagou a pasta? "Verificar integridade dos arquivos" na Steam devolve a música original.

---------------------------------------------------------------------
Need for Speed e Hot Pursuit são marcas registradas da Electronic Arts Inc.
Esta ferramenta não foi feita, aprovada nem apoiada pela Electronic Arts, Criterion Games ou Stellar Entertainment.
Créditos e licenças: THIRD-PARTY.txt e "Créditos" em ⚙ Configurações.
