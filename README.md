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
