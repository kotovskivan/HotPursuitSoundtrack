HOT PURSUIT SOUNDTRACK  v1.0
Tus propias canciones en Need for Speed Hot Pursuit (2010) y Hot Pursuit Remastered — un programa para los dos juegos.
Herramienta gratuita hecha por fans: Kitivski + Claude. NO está afiliada a Electronic Arts, Criterion Games ni Stellar Entertainment.
Web: https://kotovskivan.github.io/HotPursuitSoundtrack/
Traducción hecha con IA (Claude).

=====================================================================
QUÉ HACE
  - Activar y desactivar las pistas del juego: 27 pistas de carreras y 6 de persecuciones.
  - Añadir tus canciones (mp3, flac, wav, ogg, m4a) como pistas NUEVAS. El aviso de pista del juego
    muestra tu título y artista.
  - Cinco lugares, cada uno con sus canciones: CARRERAS (con duelos y online), CONTRARRELOJ, RAPID RESPONSE,
    CONDUCCIÓN LIBRE, PERSECUCIÓN (eventos Hot Pursuit e Interceptor, y persecuciones).
  - «Persecución: inicio suave»: en una persecución tu canción entra desde el silencio en 0–10 segundos,
    en vez de irrumpir a todo volumen.
  - Canciones de YouTube / YT Music: un enlace a una canción, una playlist o un álbum.
    Si es un videoclip, el programa toma la misma canción de YT Music, sin intros ni escenas del vídeo.
  - Spotify y Deezer: un enlace a una canción, un álbum o una playlist (Spotify: hasta 100 canciones por enlace; una playlist más grande,
    como archivo .csv de exportify.app). De ahí solo sale la lista: las canciones se descargan de YT Music.
  - Volumen de cada canción: 0–300 %, «Auto» y protección contra saturación.
  - Búsqueda, filtro, «Seleccionar» varias canciones → «Acciones con seleccionadas»: dónde suena, activar / desactivar en todas partes, volumen, borrar.
  - Perfiles: distintos conjuntos de pistas, se cambian con un clic.
  - 2010 y Remastered: el selector en «Juego y perfiles». Cada juego guarda su propia copia de los archivos originales.
  - La ventana habla 14 idiomas y se parece al menú del juego. Las animaciones se pueden desactivar (⚙ Ajustes).
  - Steam Deck / SteamOS: un zip aparte, HotPursuitSoundtrack-1.0-SteamOS.zip (con su propio README).

NECESITAS
  - Windows 10 u 11 (Microsoft Edge viene incluido; la ventana lo usa).
  - Need for Speed Hot Pursuit Remastered (Steam o EA app) y / o Need for Speed Hot Pursuit 2010 (Steam).
  - Nada más: ni Frosty, ni gestor de mods, ni Python ni .NET.

CÓMO SE USA
  1. Extrae el zip ENTERO en una carpeta normal (Escritorio, Documentos, D:\Mods…),
     no en Program Files.
  2. Abre «Hot Pursuit Soundtrack.exe».
  3. Elige el idioma y acepta las condiciones. El programa encuentra el juego solo
     (primero Remastered). ¿No es ese? «Juego y perfiles» → Juego: 2010 / Remastered,
     o ⚙ Ajustes (abajo) → Carpeta del juego.
  4. + Añadir canción → elige un archivo → marca dónde suena → Guardar.
     O ▶ Desde YT Music / ♫ Desde Spotify / ♫ Desde Deezer → pega un enlace.
     Todas las canciones viven en la carpeta «Music» junto al programa, una carpeta numerada por canción:
     Music\1\, Music\2\… es el orden en la ventana. «+ Añadir canción» crea la siguiente carpeta sola.
     A mano: una carpeta numerada nueva con el archivo de la canción + una imagen (jpg, png) para la portada.
     Borras una carpeta y la canción desaparece del programa.
     La portada es solo para la ventana del programa: el juego no tiene portadas de pistas.
  5. Cada lugar necesita al menos una canción (el juego tiene que poder tocar algo allí).
  6. CIERRA EL JUEGO y pulsa «Instalar en el juego». El programa escribe las canciones directamente en la
     carpeta del juego; la primera vez guarda una copia de los archivos originales (carpeta data\backup).
  7. Abre el juego. En las carreras suenan tus canciones y el aviso de pista muestra sus nombres.
  Después de cualquier cambio (marcas, canciones, otro perfil), otra vez «Instalar en el juego».
  2010 y Remastered se instalan por separado: cambia de juego y pulsa «Instalar en el juego» otra vez.

RESTAURAR ORIGINAL
  «Restaurar original» devuelve los archivos de música propios del juego, byte a byte, desde data\backup.
  «Verificar la integridad de los archivos» en Steam también devuelve los originales (tus canciones salen del juego:
  vuelve a pulsar «Instalar en el juego»). Tras una actualización del juego, el programa lo nota y toma los archivos
  nuevos como originales.

SIN CONEXIÓN
  El programa cambia los archivos de música del juego. Online (carreras con otros jugadores, Autolog) es bajo tu propio riesgo:
  para ir sobre seguro, pulsa «Restaurar original» antes de jugar online.

JUEGO EN PROGRAM FILES (EA app)
  Si el juego está en Program Files, Windows no deja que el programa escriba allí: la ventana dice
  «Sin acceso a la carpeta del juego». Cierra el programa y ábrelo como administrador
  (clic derecho en el exe → «Ejecutar como administrador»).

"WINDOWS PROTEGIÓ SU PC" / "EDITOR DESCONOCIDO"
  El programa no está firmado con un certificado de pago, por eso Windows SmartScreen avisa.
  Haz clic en "Más información" → "Ejecutar de todas formas". El código fuente está en la carpeta "source".

QUÉ HAY EN LA CARPETA
  Hot Pursuit Soundtrack.exe   el programa
  app\web                      la ventana (páginas, textos en 14 idiomas)
  app\encoder                  codificador de audio de EA del plugin Sound Editor de Frosty Editor: pasa la canción al formato del juego
  app\yt-dlp.exe               descarga canciones de YouTube / YT Music (Unlicense)
  source\                      código fuente del programa (GPL v3)
  README\                      este texto en otros idiomas
  data\                        se crea al primer inicio: tus ajustes, copias de los archivos originales del juego, canciones en formato del juego, log
  Music\                       tus canciones, una carpeta numerada cada una: archivo, portada, song.json (artista, título)
  THIRD-PARTY.txt              qué usamos, autores, licencias, enlaces
  No se incluye ningún archivo del juego ni de EA.

SI ALGO NO FUNCIONA
  - El log es data\log.txt («Log» en «Juego y perfiles»).
  - «Cierra el juego y vuelve a intentarlo»: el juego estaba abierto y bloqueaba sus archivos.
  - La música no cambió: ¿el juego estaba cerrado al instalar? ¿Está elegido el juego correcto (2010 / Remastered)?
  - Empezar de cero: «Restaurar original», cierra el programa y borra la carpeta «data» (las canciones de Music se quedan).
  - «Reportar un bug» (abajo en la ventana): describe qué hiciste y pega el final del log.

QUITAR
  Pulsa «Restaurar original» en cada juego (2010 y Remastered) y luego borra esta carpeta.
  ¿Ya borraste la carpeta? «Verificar la integridad de los archivos» en Steam devuelve la música original.

---------------------------------------------------------------------
Need for Speed y Hot Pursuit son marcas comerciales de Electronic Arts Inc.
Esta herramienta no está hecha, aprobada ni respaldada por Electronic Arts, Criterion Games ni Stellar Entertainment.
Créditos y licencias: THIRD-PARTY.txt y «Créditos» en ⚙ Ajustes.
