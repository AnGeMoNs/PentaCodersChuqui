using UnityEngine;

// Activa solo las plantas cercanas al jugador para ahorrar recursos y mantiene el estado de cada piso
public sealed class WardVisibility : MonoBehaviour
{
    public Transform player;
    public GameObject[] floors;
    public GameObject[] stairs;
    public AudioClip[] arrivals;

    private float[] floorHeights;
    private int lastFloor;
    private AudioManager audioMgr;
    private UIManager ui;

    private static readonly string[] Titles =
    {
        "01   /   Admisión     ·     Busca el año del incidente en Enfermería.",
        "02   /   Mantenimiento     ·     Restablece la energía y recupera la llave.",
        "03   /   Pediatría     ·     Busca el expediente de Sebastián en el archivo.",
        "04   /   Aislamiento     ·     Encuentra el código oculto del ala incendiada.",
        "05   /   Morgue     ·     Encuentra los restos de Sebastián para darle descanso."
    };

    private void Start()
    {
        audioMgr = AudioManager.Instance;
        ui = UIManager.Instance;
        floorHeights = new float[floors.Length];
        for (int i = 0; i < floors.Length; i++)
            floorHeights[i] = floors[i].transform.position.y;
        Update();
    }

    private void Update()
    {
        float y = player.position.y;
        for (int i = 0; i < floors.Length; i++)
        {
            bool near = Mathf.Abs(y - floorHeights[i]) < 3.25f;
            if (floors[i].activeSelf != near) floors[i].SetActive(near);

            if (i < stairs.Length)
            {
                bool visible = near || Mathf.Abs(y - floorHeights[i + 1]) < 3.25f;
                if (stairs[i].activeSelf != visible) stairs[i].SetActive(visible);
            }

            if (i == lastFloor || Mathf.Abs(y - floorHeights[i]) > .25f) continue;
            lastFloor = i;
            if (i < arrivals.Length) audioMgr.PlaySFX(arrivals[i], .45f);
            if (i < Titles.Length) ui.ShowMessage(Titles[i], 5f);
        }
    }
}
