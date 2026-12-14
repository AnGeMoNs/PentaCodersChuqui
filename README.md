# Ecos de Chuquicamata

Juego de terror en primera persona hecho en Unity, ambientado en el hospital abandonado Roy H. Glover de Chuquicamata. Hay que recorrer los 5 pisos del edificio siguiendo las pistas de lo que pasó con Sebastián en 1985 hasta llegar a la morgue en el último nivel.

## Cómo ejecutarlo en Unity

1. Abrir esta carpeta desde Unity Hub con **Unity 6000.3.25f1**. La primera vez va a tardar un poco mientras importa paquetes y texturas.
2. Abrir `Assets/Scenes/MainMenu.unity` y darle a **Play**. Desde el menú (y también en pausa con `Esc`) se puede ajustar el volumen y el brillo de pantalla. Si quieres entrar directo al juego sin pasar por el menú, abre `Assets/Scenes/HospitalNivel1.unity`.
3. En recepción revisa la nota del escritorio con `E`. Con el clic derecho levantas la videocámara y con `F` prendes la visión nocturna. Las pilas que hay repartidas recargan un 40% y, si te quedas sin batería, al apagar el visor unos segundos recuperas un 10% de reserva.

### Controles

| Tecla | Acción |
| --- | --- |
| W A S D + mouse | Moverse y mirar |
| Shift + W / Ctrl | Correr / agacharse |
| E | Interactuar, leer notas, abrir puertas, entrar o salir de un casillero |
| Clic derecho / F | Levantar o bajar la cámara / activar visión nocturna |
| 0-9, Backspace, Enter | Ingresar, borrar y confirmar códigos en los teclados (también funciona con clic) |
| Esc | Cerrar el panel abierto o pausar |

## Los 5 pisos

- **01 · Admisión:** se parte en recepción. En enfermería está la pista del año marcada en la pared (solo se distingue con la visión nocturna) para desbloquear la escalera A. En este piso Sebastián no aparece.
- **02 · Mantenimiento:** primero hay que activar el panel del generador y luego el de circuitos para darle corriente a la caja roja del depósito. Con la llave de ahí se abre la escalera B en el puesto de guardia.
- **03 · Pediatría:** se recorren las salas 301 y 302 y el pasillo norte hasta el archivo clínico. En el expediente de Sebastián está la hora del incendio que abre el acceso a la escalera C.
- **04 · Aislamiento:** hay que cruzar el ala quemada hasta el cuarto 404 y revisar la pared con visión nocturna para sacar el código de la escalera D.
- **05 · Morgue:** cruzar el pasillo frigorífico hasta la cámara mortuoria y examinar los restos de Sebastián sobre la mesa de autopsias para terminar la partida.

![Distribución de los cinco pisos](Planos.svg)

## Sebastián y escondites

Sebastián no molesta en el primer piso para dejar aprender los controles tranquilo, pero desde el piso 2 empieza a rondar y cada planta se vuelve más agresivo: sube su velocidad, detecta desde más lejos (sobre todo si corres o llevas la visión nocturna encendida) y pega más fuerte por golpe (25 de daño en el piso 2, 35 en el 3, 50 en el 4 y 70 en la morgue). Si tu vida llega a 0 pierdes la partida.

En los cinco pisos hay casilleros metálicos donde te puedes esconder presionando `E`. Adentro puedes mirar por las rendijas y prender la visión nocturna para ver si ya pasó de largo, pero si te vio meterte al casillero te va a sacar a la fuerza.

## Dónde está cada cosa

La escena `HospitalNivel1` tiene las cinco plantas (a alturas 0, 4, 8, 12 y 16 metros) y las cuatro escaleras. En el editor puedes prender o apagar cada piso desde la jerarquía. En partida, `WardVisibility` se encarga de mostrar solo las plantas cercanas al jugador manteniendo el estado de puertas, notas, pilas y acertijos.

| Qué modificar | Archivo o carpeta |
| --- | --- |
| Paredes, salas y aberturas | `Assets/Editor/HospitalShell.cs` |
| Escaleras, barandas y rampas | `Assets/Editor/HospitalStairs.cs` |
| Mobiliario, notas, sangre, casilleros y props | `Assets/Editor/HospitalWards.cs` |
| Luces, niebla y perfiles de postprocesado | `Assets/Editor/HospitalLighting.cs` |
| Puertas con seguro, teclados, paneles y llave | `Assets/Editor/HospitalLocks.cs` |
| Lógica de acertijos y notas | `Assets/Scripts/Puzzles/` |
| Movimiento, cámara, batería y efectos visuales | `Assets/Scripts/Player/` y `Assets/Scripts/Camera/` |
| IA de Sebastián, animaciones, casilleros y ambiente | `Assets/Scripts/Environment/` |
| Menús, HUD, brillo y flujo de victoria/derrota | `Assets/Editor/HospitalUI.cs`, `Assets/Scripts/UI/` y `Assets/Scripts/Managers/` |

Las escenas ya vienen armadas. Si editas los scripts de `Assets/Editor/`, puedes regenerarlas desde el menú superior con **Ecos → Reconstruir escenas del hospital**. Ojo que eso pisa `MainMenu.unity` y `HospitalNivel1.unity`, así que conviene guardar en Git cualquier cambio hecho a mano en escena antes de correrlo.

## Prueba de recorrido

Con `HospitalNivel1` abierta y sin estar en modo Play, está la opción **Ecos → Probar recorrido completo**. Durante la prueba no conviene mover el mouse ni tocar teclas; el script recorre las plantas, prueba puertas, visión nocturna y escaleras, y al terminar deja un resumen en `Recorrido.log`.

## Créditos y archivos

Las licencias y fuentes de modelos y audios usados están en [LICENSE_Models_Audio.txt](Assets/Models/LICENSE_Models_Audio.txt) y [CREDITS_AudioSources.md](Assets/Audio/CREDITS_AudioSources.md). Los materiales, shaders y texturas del hospital y del modelo de Sebastián están en `Assets/Materials`, `Assets/Shaders` y `Assets/Textures`.
