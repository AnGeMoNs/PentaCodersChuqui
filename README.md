# Ecos de Chuquicamata

Un recorrido en primera persona por el hospital abandonado Roy H. Glover. Sigue las pistas de Sebastián desde la recepción hasta el archivo clínico del tercer piso.

## Jugar en Unity

1. Abre esta carpeta en Unity Hub con **Unity 6000.3.25f1**. Si es la primera vez, deja que Unity descargue los paquetes y prepare las texturas.
2. Abre `Assets/Scenes/MainMenu.unity`, pulsa **Play** y elige **Jugar**. Para entrar directamente en recepción, abre `Assets/Scenes/HospitalNivel1.unity` y pulsa **Play**.
3. Mira hacia la nota del escritorio y pulsa **E**. Con el clic derecho se levanta la cámara. **F** enciende su visión nocturna. Las pilas recargan hasta un 40 %. Si te quedas sin carga, apaga el visor unos segundos y recuperarás una reserva del 10 %.

| Control | Acción |
| --- | --- |
| W A S D y ratón | Caminar y mirar |
| Mayús + W / Ctrl | Correr / agacharse |
| E | Examinar, recoger, abrir o cerrar una nota |
| Clic derecho / F | Levantar o bajar la cámara / visión nocturna |
| Dígitos, Retroceso, Enter | Introducir, borrar y confirmar un código. También se puede usar el ratón |
| Esc | Cerrar el panel actual o pausar |

## Recorrido

- **01 · Admisión.** Pasa por el corredor y examina la pared de Enfermería. Usa el año del incidente para entrar a la escalera del extremo derecho.
- **02 · Mantenimiento.** La secuencia del generador da corriente a la sala de circuitos. Cuando se enciendan los tres pilotos, recoge la llave del depósito y vuelve hasta la puerta de Pediatría.
- **03 · Pediatría.** Explora las salas laterales y sigue las indicaciones del pasillo norte. El capítulo termina al cerrar el expediente en el archivo.

![Distribución de los tres pisos](Planos.svg)

## Editar

La escena del hospital contiene las tres plantas y dos escaleras independientes. Las raíces de cada piso están a 0, 4 y 8 metros. En la vista de escena puedes ocultarlas individualmente desde la jerarquía. Durante la partida, `WardVisibility` muestra las plantas próximas al jugador y conserva los estados de puertas, objetos recogidos y acertijos al volver.

| Para cambiar | Archivo o carpeta |
| --- | --- |
| Muros, vanos y salas | `Assets/Editor/HospitalShell.cs` |
| Descansos, barandas y rampas de colisión | `Assets/Editor/HospitalStairs.cs` |
| Muebles, pistas, textos y sonidos locales | `Assets/Editor/HospitalWards.cs` |
| Focos, polvo, ventanas y perfiles de imagen | `Assets/Editor/HospitalLighting.cs` |
| Ubicación de puertas, paneles y llave | `Assets/Editor/HospitalLocks.cs` |
| Comportamiento de los acertijos | `Assets/Scripts/Puzzles/` |
| Movimiento, interacción y visor | `Assets/Scripts/Player/` y `Assets/Scripts/Camera/` |
| Menús y HUD | `Assets/Editor/HospitalUI.cs` y `Assets/Scripts/Managers/UIManager.cs` |

Las escenas se entregan guardadas. **Ecos → Reconstruir escenas del hospital** sirve para aplicar cambios en los scripts de montaje del editor. Reemplaza las dos escenas, así que guarda en Git cualquier ajuste manual antes de usar esa opción.

## Prueba del recorrido

Con `HospitalNivel1` abierta y fuera del modo de juego, elige **Ecos → Probar recorrido completo**. Suelta el ratón y el teclado durante la prueba. El personaje prueba los bloqueos, activa el visor, recorre las escaleras en ambos sentidos y abre el expediente. La prueba sale del modo de juego y deja un informe en `Recorrido.log`.

## Recursos

Los modelos y sonidos proceden del proyecto original. Conserva [la licencia de los modelos y el audio](Assets/Models/LICENSE_Models_Audio.txt) y [los créditos de las grabaciones](Assets/Audio/CREDITS_AudioSources.md). Los materiales de superficie y sus mapas de relieve se incluyen en `Assets/Materials` y `Assets/Textures`.
