using UnityEngine;
using static HospitalKit;
using static HospitalLighting;
using static HospitalShell;

// Al dividir cada planta en salas se puede mover el mobiliario desde la jerarquia de Unity.
internal static class HospitalWards
{
    private const float DeskTop = 1.066f;

    public static void Menu(Camera camera)
    {
        var t = Group(null,"Pasillo de Pediatría");
        camera.fieldOfView = 55;
        camera.transform.localEulerAngles = new(4,5,0);
        Slab(t,-3,3,-5,13);
        Vertical(t,-3,-5,13);
        Vertical(t,3,-5,13);
        Horizontal(t,13,-3,3);
        for (int i=0; i<3; i++)
        {
            float z = i * 5;
            Lamp(t,0,z);
            Window(t,2.87f,z+1,90);
            Model(t,"Radiator",2.71f,z+1,90);
            Prop(t,"BancaEspera",-2.43f,z+1,-90);
            Dust(t,0,z+1);
        }
        Prop(t,"SillaRuedas",.98f,-1.08f,-32);
        var toy = Model(t,"Teddy",.98f,-1.16f,-32,.51f);
        toy.transform.localScale = Vector3.one*.63f;
        Save(toy.transform);
        Prop(t,"SoporteSuero",1.96f,-.07f);
        Prop(t,"Camilla",-1.15f,3.2f,33);
        Prop(t,"BiomboMedico",1.44f,7.8f,-20,-.065f);
        Sign(t,"03   /   PEDIATRÍA",0,2.54f,4,0,2.7f,.42f);
        Shape(t,"Suspensión",new(0,2.97f,4),new(.05f,.48f,.05f),"MetalOscuro");
        Glow(t,new(1.16f,1.2f,-2.1f),new Color(1,.57f,.3f),1.65f,3);
        Glow(t,new(0,2.1f,11),new Color(1,.17f,.08f),8,5);
        Debris(t,.35f,-1.95f,14);
    }

    public static HiddenCode First(Transform floor, SimpleObjectPool pool)
    {
        var t = Group(floor,"Recepción");
        Prop(t,"Escritorio",.65f,1.66f);
        Prop(t,"SillaHospital",1.03f,2.62f,162);
        Model(t,"Phone",1.56f,1.64f,18,DeskTop);
        Model(t,"DeskLamp",-.36f,1.91f,0,DeskTop);
        Glow(t,new(-.28f,1.56f,1.59f),new Color(1,.66f,.34f),1.65f,2.68f);
        Note(t,.26f,1.43f,-8,"Nota de recepción",
            "El año del incidente sigue en la pared de Enfermería. A simple vista solo queda la marca.\n\nLevanta la cámara con el clic derecho y activa la visión nocturna con F. Usa las cuatro cifras en el teclado de la escalera.");
        Sign(t,"HOSPITAL ROY H. GLOVER\n<size=62%>CHUQUICAMATA   /   ADMISIÓN</size>",.45f,2.14f,3.06f,0,4.1f,.85f);
        Model(t,"WallClock",3.05f,3.04f,0,2.13f);
        Prop(t,"BancaEspera",-.52f,-2.59f,180);
        Model(t,"MunecaRota",-.52f,-2.52f,15,.46f);
        Prop(t,"SillaRuedas",2.48f,-2,-32);
        Prop(t,"Archivador",-3.35f,2.28f,-90);
        Model(t,"FirstAidKit",-3.76f,-.45f,-90,1.58f);
        Model(t,"Frame",-1.84f,-3.03f,180,1.8f);
        Lamp(t,1,0);
        Dust(t,0,0);
        Debris(t,1.9f,-.86f,385);
        Sign(t,"01    /    ENFERMERÍA",3.87f,2.96f,0,90,2.56f);
        Model(t,"Extinguisher",3.64f,1.8f,90,.42f);

        t = Group(floor,"Pasillo de urgencias");
        Window(t,7.2f,1.86f,0);
        Model(t,"Radiator",7.2f,1.72f,0,0,true);
        Prop(t,"Camilla",8.7f,-1.13f,84);
        Model(t,"MedicalTray",8.72f,-1.12f,19,.9f);
        Model(t,"Vent",10.3f,1.84f,0,2.47f);
        Lamp(t,6.1f,0,pool);
        Noise(t,"GurneyRollSH",7,0);
        BloodWall(t,"SangreManosMat","Textures/SangreManos.png",9.6f,1.25f,-1.90f,180,1.25f,1.25f);
        BloodFloor(t,"SangreArrastreMat","Textures/SangreArrastre.png",8.2f,.35f,90,1.4f,2.6f);
        Pipes(t,8,-1.69f,7.85f);
        Debris(t,10.55f,.79f,479);

        t = Group(floor,"Enfermería");
        Prop(t,"CamaHospital",13.48f,1.65f);
        Prop(t,"SoporteSuero",14.41f,2.46f);
        Model(t,"BedsideTable",17.53f,2.58f,0,0,true);
        Prop(t,"Pila",17.53f,2.48f,20,.89f);
        Prop(t,"VisorRayosX",18.71f,2.53f);
        Prop(t,"BiomboMedico",14.02f,-1.43f,-15,-.065f);
        Prop(t,"TanqueOxigeno",15.63f,-2.49f,0,-.145f);
        Prop(t,"CarroMedico",17.12f,-2.39f,14);
        Model(t,"Defibrillator",17.12f,-2.39f,193,.84f);
        Model(t,"Sink",18.82f,-2.58f,180,0,true);
        Sign(t,"INCIDENTE    /    AÑO\n<size=67%>CÁMARA   +   VISIÓN NOCTURNA</size>",16,2.32f,3.05f,0,2.8f,.57f);
        Shape(t,"Marca",new(16,1.35f,3.09f),new(1.77f,.018f,.014f),"MetalOxidado");
        var clue = Group(t,"Año del incidente",new(16,1.69f,3.06f)).gameObject.AddComponent<HiddenCode>();
        Text(clue.transform,"1 9 8 5",Vector3.zero,0,1.98f,.58f,new Color(.68f,1,.55f));
        Lamp(t,15.8f,.27f);
        BloodWall(t,"SangreParedMat","Textures/SangrePared.png",12.9f,1.45f,3.09f,0,1.45f,1.55f);
        Dust(t,16,0);
        Debris(t,15.6f,-1.73f,57);

        t = Group(floor,"Control de acceso");
        Prop(t,"Casillero",21.18f,2.58f);
        Prop(t,"Escombros",26.43f,-2.1f,-18);
        Model(t,"ElectricalPanel",27.66f,1.59f,90,.44f);
        Model(t,"VinylSofa",22.29f,-2.45f,180,0,true);
        Sign(t,"ESCALERA    >",19.86f,2.95f,0,90);
        Locker(t, 26.8f, 2.68f, 0);
        Lamp(t,23.3f,.43f,null,true);
        Noise(t,"PipeKnock",22,0);
        return clue;
    }

    public static void Second(Transform floor, SimpleObjectPool pool)
    {
        var t = Group(floor,"Sala del generador");
        Prop(t,"Casillero",21.27f,2.61f);
        Locker(t, 22.8f, 2.68f, 0);
        Model(t,"ElectricalPanel",22.24f,-2.91f,180,.4f);
        Model(t,"ElectricalPanel",25.76f,-2.91f,180,.4f);
        Pipes(t,24,-2.76f,7.67f);
        Prop(t,"TanqueOxigeno",26.59f,-2.46f,0,-.145f);
        Prop(t,"Escombros",26.49f,1.89f,12);
        Lamp(t,24.33f,-.1f,null,true);
        Dust(t,23,0);
        Sign(t,"02    /    CIRCUITO",20.14f,2.95f,0,-90);

        t = Group(floor,"Sala de circuitos");
        Window(t,15.1f,3.06f,0);
        Model(t,"Radiator",15.1f,2.89f,0,0,true);
        Prop(t,"CarroMedico",13.47f,-2.2f,-17);
        Model(t,"Monitor",13.47f,-2.18f,125,.84f);
        Prop(t,"Casillero",18.74f,2.53f);
        Prop(t,"Casillero",17.65f,2.53f);
        Pipes(t,16,-2.76f,7.67f);
        Lamp(t,16,.14f,pool);
        BloodWall(t,"SangreParedMat","Textures/SangrePared.png",14.2f,1.35f,3.09f,0,1.5f,1.6f);
        BloodFloor(t,"SangreArrastreMat","Textures/SangreArrastre.png",15.2f,.2f,90,1.5f,2.8f);
        Debris(t,16.83f,1.03f,52);
        Sign(t,"ESCALERA    /    LLAVES",12.14f,2.95f,0,-90);
        t = Group(floor,"Puesto de guardia");
        Prop(t,"Escritorio",8.3f,2.17f);
        Model(t,"MunecaRota",9.05f,2.15f,-155,DeskTop);
        Model(t,"Phone",7.44f,2.21f,-15,DeskTop);
        Prop(t,"Pila",9.26f,2.18f,0,DeskTop);
        Note(t,8.42f,1.98f,9,"Libro de guardia",
            "Cerré la escalera de Pediatría. La llave quedó en la caja roja del depósito.\n\nEl seguro necesita corriente. Primero el generador, después las tres luces del circuito. Si te equivocas, recuerda que cada interruptor también cambia la luz de al lado.");
        Prop(t,"Archivador",5.24f,-2.49f,180);
        Locker(t, 6.0f, 2.68f, 0);
        Sign(t,"DEPÓSITO   /   LLAVES",4.14f,2.95f,0,-90);
        Lamp(t,8.15f,.45f);
        t = Group(floor,"Depósito de llaves");
        Prop(t,"EstanteMedico",2.53f,2.61f);
        Prop(t,"EstanteMedico",-2.36f,2.61f);
        Model(t,"ArchiveBoxes",-2.23f,-2.53f,178,0,true);
        Prop(t,"Archivador",-3.24f,.85f,-90);
        Prop(t,"Archivador",-3.24f,-.55f,-90);
        Prop(t,"SillaHospital",1.8f,-1.63f,119);
        Model(t,"BolsaCadaver",-1.4f,-1.85f,72,0,true);
        BloodWall(t,"SangreManosMat","Textures/SangreManos.png",-3.89f,1.25f,0.4f,-90,1.3f,1.3f);
        BloodScrawl(t,"NO SUBAS",-3.88f,1.88f,-.9f,-90,1.6f,.42f);
        Lamp(t,0,1,null,true);
        Debris(t,-.9f,1.18f,44);
    }

    public static void Third(Transform floor, SimpleObjectPool pool)
    {
        var t = Group(floor,"Distribuidor y salas laterales");
        foreach (int x in new[]{4,12})
            Sign(t,x==4?"301    /    SALA A":"302    /    SALA B",x==4?4.14f:11.86f,2.95f,0,x==4?-90:90);
        Sign(t,"03    /    PEDIATRÍA",8,2.95f,3.06f,0);
        Lamp(t,8,0,pool);
        Model(t,"WallClock",10.35f,3.04f,0,2.26f);
        Prop(t,"BancaEspera",5.57f,-2.53f,180);
        Prop(t,"SillaRuedas",10.55f,1.88f,35);
        Model(t,"MunecaRota",10.55f,1.88f,35,.52f);
        Model(t,"CunaOxidada",-2.2f,-1.7f,90,0,true);
        Model(t,"CunaOxidada",17.8f,1.65f,-90,0,true);
        BloodWall(t,"SangreManosMat","Textures/SangreManos.png",-3.89f,1.15f,-1.6f,-90,1.25f,1.25f);
        BloodScrawl(t,"NO ME DEJES",-3.88f,1.85f,.5f,-90,2.1f,.45f);
        foreach (int x in new[]{0,16})
        {
            Window(t,x,3.06f,0);
            Prop(t,"CamaHospital",x-2,1.74f);
            Prop(t,"CamaHospital",x+2,1.74f);
            Prop(t,"SoporteSuero",x-1.16f,2.35f);
            Prop(t,"BiomboMedico",x+1,-1.57f,8,-.068f);
            Lamp(t,x,0,null,x==0);
        }
        Model(t,"Teddy",-2,1.74f,18,.97f);
        Prop(t,"Escritorio",-1.3f,-2.47f,180);
        Note(t,-1.3f,-2.27f,178,"Cuaderno de enfermería",
            "Sebastián dejó el oso sobre la cama y me pidió que escuchara. Detrás del muro sonaban las ruedas de una camilla.\n\nSeguí el ruido hasta el final del pasillo. La luz del archivo estaba encendida.");
        Prop(t,"EstanteMedico",13.48f,-2.6f,180);
        Locker(t, 17.6f, -2.68f, 180);
        Model(t,"BedsideTable",16,2.49f,0,0,true);
        Prop(t,"Pila",16,2.46f,0,.89f);
        Debris(t,6.88f,.57f,44);
        t = Group(floor,"Pasillo norte");
        Model(t,"VinylSofa",4.77f,6.6f,-90,0,true);
        Prop(t,"Camilla",10.33f,5.34f,-22);
        Lamp(t,7.3f,7.4f);
        Sign(t,"ARCHIVO CLÍNICO    >",8,2.17f,10.26f,0,3.04f);
        Lamp(t,14.05f,8.73f,pool);
        Lamp(t,22.37f,8.73f,null,true);
        Window(t,17.92f,10.26f,0);
        Pipes(t,18,7.51f,11.78f);
        Noise(t,"MetalDrag",15,8.79f);
        BloodWall(t,"SangreParedMat","Textures/SangrePared.png",16.5f,1.45f,10.29f,0,1.8f,1.8f);
        BloodFloor(t,"SangreArrastreMat","Textures/SangreArrastre.png",19.5f,8.7f,-90,1.6f,3.2f);
        BloodScrawl(t,"3 0 1",22.5f,1.72f,10.28f,0,1.5f,.48f);
        Debris(t,18.6f,8.53f,33);
        Dust(t,14,8.79f);
        Locker(t, 15.5f, 9.88f, 0);
        Locker(t, 28.45f, 11.2f, 90);
        Prop(t,"SillaRuedas",21,9.45f,105);
        Sign(t,"<    ARCHIVO",28.86f,1.89f,8.8f,90);
        Lamp(t,26.41f,12.87f);
        Prop(t,"BiomboMedico",27.9f,13.03f,81,-.065f);
        Noise(t,"DistantScream",26.4f,14);
        Sign(t,"EXPEDIENTES",24.15f,2.95f,17.2f,-90);
        t = Group(floor,"Archivo clínico");
        Lamp(t,20,16,null,true);
        Prop(t,"Escritorio",18,17.2f,90);
        Model(t,"DeskLamp",18.1f,18.18f,90,DeskTop);
        Glow(t,new(18.42f,1.53f,18),new Color(1,.66f,.29f),1.25f,2.6f);
        for (int i=0; i<6; i++) Prop(t,"Archivador",15.66f+1.26f*i,12.61f,180);
        Prop(t,"SillaHospital",16.85f,16.07f,-28);
        Model(t,"ArchiveBoxes",21.88f,18.63f,0,0,true);
        Model(t,"Teddy",15.21f,15.36f,104);
        Dust(t,17,17);
        Debris(t,20.96f,15.8f,13);
        Note(t,18.23f,17.2f,87,"Expediente de Sebastián",
            "Pediatría   /   Habitación 301   /   1985\n\nA las 03:17 se declaró un incendio en el ala de aislamiento del piso 4. La cama de Sebastián quedó vacía y solo quedó su oso de felpa. El informe oficial ocultó lo sucedido.\n\nEn el margen alguien escribió el código para subir al piso 4: 0317.",false);
        Lamp(t,15.92f,17.32f,pool);
        Sign(t,"ESCALERA   /   PISO 04   ^",26.5f,2.35f,18.95f,0,2.5f,.42f);
    }

    public static HiddenCode Fourth(Transform floor, SimpleObjectPool pool)
    {
        var t = Group(floor, "Hall de llegada Piso 4");
        Sign(t, "04    /    AISLAMIENTO", 23.14f, 2.95f, 16f, -90);
        Lamp(t, 26f, 16f, pool);
        Prop(t, "SillaRuedas", 24.4f, 14.1f, 42);
        Prop(t, "Escombros", 27.6f, 14.0f, -24);
        Glow(t, new(25.2f, 1.3f, 14.5f), new Color(1f, .42f, .16f), 1.3f, 4.2f);
        Dust(t, 26f, 16f);

        t = Group(floor, "Pasillo de quemados");
        Lamp(t, 19.5f, 16f, pool);
        Lamp(t, 14.0f, 16f, null, true);
        Pipes(t, 17f, 13.15f, 11.4f);
        Prop(t, "Camilla", 19.2f, 17.8f, 12);
        Model(t, "BolsaCadaver", 19.2f, 17.8f, 102, .88f);
        Prop(t, "CarroMedico", 15.6f, 14.0f, -15);
        BloodWall(t, "SangreParedMat", "Textures/SangrePared.png", 18.0f, 1.45f, 12.91f, 180, 1.85f, 1.85f);
        BloodWall(t, "SangreManosMat", "Textures/SangreManos.png", 14.2f, 1.25f, 19.09f, 0, 1.4f, 1.4f);
        BloodFloor(t, "SangreArrastreMat", "Textures/SangreArrastre.png", 16.5f, 15.8f, 90, 1.6f, 3.4f);
        BloodScrawl(t, "AYUDAME", 13.0f, 1.78f, 12.92f, 180, 2.2f, .52f);
        Prop(t, "BiomboMedico", 13.4f, 17.7f, 18, -.065f);
        Prop(t, "Escritorio", 17.0f, 17.9f, 0);
        Model(t, "DeskLamp", 16.1f, 18.1f, 14, DeskTop);
        Glow(t, new(16.2f, 1.55f, 17.8f), new Color(1f, .52f, .22f), 1.45f, 3.2f);
        Note(t, 17.0f, 17.75f, -5, "Informe del incendio",
            "Ala de Aislamiento   /   1985\n\nEl incendio de las 03:17 arrasó el cuarto 404. Para encubrir la negligencia, trasladaron en secreto los restos de Sebastián a la morgue del quinto piso.\n\nEl código de acceso a la morgue quedó marcado en la pared del cuarto 404. Usa la visión nocturna (F).");
        Noise(t, "DistantScream", 17f, 16f);
        Debris(t, 18.5f, 15.2f, 61);
        Dust(t, 17f, 16f);
        Locker(t, 21.2f, 13.32f, 180);
        Sign(t, "<    CUARTO 404   /   MORGUE", 11.14f, 2.95f, 16f, -90);

        t = Group(floor, "Sala de quemados 404");
        Lamp(t, 7.0f, 16f, pool);
        Prop(t, "CamaHospital", 4.6f, 17.4f, 0);
        Model(t, "SillaAtaduras", 7.2f, 16.2f, 155, 0, true);
        Model(t, "CunaOxidada", 4.5f, 14.4f, 25, 0, true);
        Model(t, "MunecaRota", 9.4f, 14.1f, 20, .89f);
        BloodFloor(t, "SangreParedMat", "Textures/SangrePared.png", 7.2f, 16.2f, 25, 1.8f, 1.8f);
        BloodWall(t, "SangreManosMat", "Textures/SangreManos.png", 3.11f, 1.28f, 16.0f, -90, 1.5f, 1.5f);
        BloodScrawl(t, "TENGO FRIO", 3.12f, 1.95f, 16.0f, -90, 2.2f, .48f);
        Prop(t, "SoporteSuero", 5.5f, 18.2f);
        Prop(t, "TanqueOxigeno", 9.6f, 17.8f, 0, -.145f);
        Model(t, "BedsideTable", 9.4f, 14.1f, 180, 0, true);
        Prop(t, "Pila", 9.4f, 14.1f, 25, .89f);
        Model(t, "Teddy", 4.6f, 17.4f, -35, .97f);
        Prop(t, "Escombros", 4.5f, 14.3f, 32);
        Locker(t, 10.0f, 18.68f, 0);
        Debris(t, 7.2f, 16.5f, 77);
        Dust(t, 7f, 16f);
        Sign(t, "MORGUE    /    CÓDIGO\n<size=67%>CÁMARA   +   VISIÓN NOCTURNA</size>", 7f, 2.32f, 19.05f, 0, 2.8f, .57f);
        Shape(t, "Marca", new(7f, 1.35f, 19.09f), new(1.77f, .018f, .014f), "MetalOxidado");
        var clue = Group(t, "Código de la Morgue", new(7f, 1.69f, 19.06f)).gameObject.AddComponent<HiddenCode>();
        Text(clue.transform, "4 0 1 9", Vector3.zero, 0, 1.98f, .58f, new Color(.68f, 1f, .55f));
        return clue;
    }

    public static void Fifth(Transform floor, SimpleObjectPool pool, GameManager game)
    {
        var t = Group(floor, "Antesala de la Morgue");
        Sign(t, "05    /    MORGUE", 7f, 2.95f, 19.05f, 0);
        Sign(t, "CÁMARA MORTUORIA    >", 10.86f, 2.95f, 16f, 90);
        Lamp(t, 7f, 16f, pool);
        Prop(t, "Escritorio", 5.2f, 17.8f, 0);
        Model(t, "DeskLamp", 4.4f, 18.0f, 18, DeskTop);
        Glow(t, new(4.5f, 1.55f, 17.7f), new Color(.66f, .88f, 1f), 1.4f, 3.2f);
        Prop(t, "Pila", 6.0f, 17.8f, 0, DeskTop);
        Note(t, 5.2f, 17.65f, -6, "Certificado sin firmar",
            "Morgue   /   Cámara 05\n\n«No me dejen solo aquí arriba. Sigo teniendo frío».\n\nLos restos quemados de Sebastián permanecen sobre la mesa de autopsias al fondo del pasillo frigorífico. Encuéntralo para darle descanso.");
        Prop(t, "Archivador", 3.65f, 15.6f, -90);
        Prop(t, "SillaRuedas", 9.2f, 14.3f, -45);
        Locker(t, 9.8f, 18.68f, 0);
        Dust(t, 7f, 16f);

        t = Group(floor, "Pasillo frigorífico");
        Lamp(t, 14.2f, 16f, pool);
        Lamp(t, 19.8f, 16f, null, true);
        Pipes(t, 17f, 14.35f, 11.4f);
        MorgueDrawerBank(t, 15.5f, 17.72f, 0, 4, 1);
        MorgueDrawerBank(t, 19.0f, 14.28f, 180, 4, 5);
        Prop(t, "Camilla", 13.8f, 14.9f, 8);
        Model(t, "BolsaCadaver", 13.8f, 14.9f, 98, .88f);
        Model(t, "BolsaCadaver", 21.2f, 17.1f, 82, 0, true);
        Noise(t, "LlantoTenebroso", 17f, 16f);
        BloodFloor(t, "SangreArrastreMat", "Textures/SangreArrastre.png", 17.0f, 16.0f, -90, 1.65f, 4.2f);
        BloodFloor(t, "SangreArrastreMat", "Textures/SangreArrastre.png", 21.0f, 16.0f, -90, 1.65f, 3.8f);
        BloodWall(t, "SangreParedMat", "Textures/SangrePared.png", 12.6f, 1.4f, 17.89f, 0, 1.5f, 1.5f);
        BloodScrawl(t, "NO MIRES ATRAS", 19.6f, 1.75f, 17.88f, 0, 2.3f, .44f);
        Debris(t, 17.2f, 16.3f, 29);
        Dust(t, 17f, 16f);

        t = Group(floor, "Cámara mortuoria");
        Sign(t, "CÁMARA 05   /   AUTOPSIAS", 23.14f, 2.95f, 16f, -90);
        MorgueDrawerBank(t, 30.72f, 16.0f, 90, 4, 9);
        Model(t, "Sink", 24.8f, 18.6f, 0, 0, true);
        Prop(t, "CarroMedico", 29.0f, 13.8f, 140);
        Model(t, "BandejaQuirurgica", 29.0f, 13.8f, 20, .84f);
        BloodFloor(t, "SangreParedMat", "Textures/SangrePared.png", 27.2f, 16.0f, 12, 2.3f, 2.5f);
        BloodWall(t, "SangreManosMat", "Textures/SangreManos.png", 26.8f, 1.3f, 19.09f, 0, 1.5f, 1.5f);
        Prop(t, "TanqueOxigeno", 24.4f, 13.6f, 0, -.145f);
        Locker(t, 26.8f, 13.32f, 180);
        Dust(t, 27.2f, 16f);

        // Mesa de autopsias de acero inoxidable en el centro de la camara
        var table = Group(t, "Mesa de autopsias", new(27.2f, 0f, 16.0f));
        Shape(table, "Pedestal", new(0f, .42f, 0f), new(.52f, .84f, 1.05f), "AceroMedico", true);
        Shape(table, "Tablero", new(0f, .87f, 0f), new(.86f, .07f, 1.92f), "AceroMedico", true);
        foreach (int side in new[] { -1, 1 })
        {
            Shape(table, "Borde lateral", new(side * .42f, .92f, 0f), new(.03f, .04f, 1.92f), "MetalOscuro");
            Shape(table, "Borde extremo", new(0f, .92f, side * .95f), new(.86f, .04f, .03f), "MetalOscuro");
        }

        // Cuerpo quemado de Sebastian descansando sobre la mesa metalica + su pequeno oso de felpa a un costado
        var burned = HospitalBuilder.BuildBurnedBody(table, new Vector3(0f, .91f, 0.05f), 0f);
        var burnedToy = Model(table, "Teddy", .28f, .52f, -38, .91f);
        burnedToy.transform.localScale = Vector3.one * .32f;
        Save(burnedToy);

        // Interaccion final sobre el cuerpo quemado
        var bodyTrigger = Group(table, "Restos de Sebastián", new(0f, 1.05f, 0f)).gameObject;
        bodyTrigger.AddComponent<BoxCollider>().size = new Vector3(.95f, .55f, 1.85f);
        var finalDoc = bodyTrigger.AddComponent<DocumentItem>();
        finalDoc.Configure(
            "Examinar el cuerpo quemado de Sebastián",
            "Cuerpo de Sebastián   /   Morgue",
            "Sobre la mesa metálica reposan los restos quemados de Sebastián. Llevaba décadas oculto aquí tras el incendio de 1985, atrapado entre el miedo y el olvido.\n\nAl descubrir la verdad y mirarlo sin huir, el frío helado de la cámara se disipa.\n\nSebastián ya no está solo. Su alma por fin puede descansar en paz.",
            true);

        // Foco quirurgico sobre la mesa + luz calida serena para el descanso final del alma
        game.archiveLight = Lamp(t, 27.2f, 16.0f, pool);
        var peaceGo = Group(t, "Luz de descanso", new(27.5f, 2.35f, 16.0f)).gameObject;
        var peace = peaceGo.AddComponent<Light>();
        peace.type = LightType.Point;
        peace.color = new Color(1f, .91f, .72f);
        peace.range = 9.5f;
        peace.intensity = 0f;
        game.peacefulLight = peace;

        // Aparicion pacifica final de Sebastian de pie junto a la cabecera de la mesa de autopsias
        game.sebastian = HospitalBuilder.BuildSebastianModel(t, "SebastianFinal", new Vector3(27.85f, 0f, 17.55f), -130f, true);
        game.sebastian.SetActive(false);
        Save(game.sebastian);
        game.childSound = Sound("LlantoTenebroso");
        game.lastSound = Sound("LlantoTenebroso");
    }

    private static void BloodWall(Transform parent, string matName, string texPath,
        float x, float y, float z, float yaw, float width, float height)
    {
        var mat = HospitalBuilder.EnsureBloodMaterial(matName, texPath);
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "RastroSangrePared";
        quad.transform.SetParent(parent, false);
        quad.transform.localPosition = new Vector3(x, y, z);
        quad.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
        quad.transform.localScale = new Vector3(width, height, 1f);
        Object.DestroyImmediate(quad.GetComponent<Collider>());
        var r = quad.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    private static void BloodFloor(Transform parent, string matName, string texPath,
        float x, float z, float yaw, float width, float length)
    {
        var mat = HospitalBuilder.EnsureBloodMaterial(matName, texPath);
        var quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
        quad.name = "RastroSangrePiso";
        quad.transform.SetParent(parent, false);
        quad.transform.localPosition = new Vector3(x, 0.009f, z);
        quad.transform.localRotation = Quaternion.Euler(90f, yaw, 0f);
        quad.transform.localScale = new Vector3(width, length, 1f);
        Object.DestroyImmediate(quad.GetComponent<Collider>());
        var r = quad.GetComponent<Renderer>();
        r.sharedMaterial = mat;
        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    private static void BloodScrawl(Transform parent, string msg, float x, float y, float z, float yaw, float width, float height)
    {
        Text(parent, msg, new Vector3(x, y, z), yaw, width, height, new Color(0.32f, 0.03f, 0.035f, 0.88f));
    }

    private static void MorgueDrawerBank(Transform parent, float x, float z, float yaw, int columns, int startNum)
    {
        var bank = Group(parent, $"Cámaras frigoríficas {startNum}", new(x, 0f, z), yaw);
        float cellW = 0.88f;
        float cellH = 0.72f;
        float totalW = columns * cellW;
        Shape(bank, "Estructura", new(0f, 1.16f, .18f), new(totalW + .16f, 2.32f, .44f), "MetalOscuro", true);
        for (int c = 0; c < columns; c++)
        {
            float cx = (c - (columns - 1) * 0.5f) * cellW;
            for (int r = 0; r < 3; r++)
            {
                float cy = 0.42f + r * cellH;
                Shape(bank, "Puerta cámara", new(cx, cy, -.05f), new(cellW - .06f, cellH - .06f, .05f), "AceroMedico");
                Shape(bank, "Manilla", new(cx, cy - .08f, -.095f), new(.22f, .04f, .04f), "MetalOxidado");
                Shape(bank, "Placa", new(cx, cy + .14f, -.082f), new(.18f, .09f, .012f), "MetalOscuro");
                int num = startNum + c * 3 + r;
                Text(bank, num.ToString("00"), new(cx, cy + .14f, -.092f), 0, .14f, .07f, new Color(.85f, .90f, .88f));
            }
        }
    }

    // Casillero metalico estilo Outlast con puerta abatible y rejillas de vision a la altura de los ojos
    private static void Locker(Transform parent, float x, float z, float yaw)
    {
        var root = Group(parent, "Casillero de escondite", new(x, 0f, z), yaw);
        var locker = root.gameObject.AddComponent<HidingLocker>();

        Shape(root, "Fondo", new(0f, 1.09f, .41f), new(.90f, 2.18f, .04f), "MetalOscuro", true);
        Shape(root, "Lateral izquierdo", new(-.43f, 1.09f, 0f), new(.04f, 2.18f, .86f), "AceroMedico", true);
        Shape(root, "Lateral derecho", new(.43f, 1.09f, 0f), new(.04f, 2.18f, .86f), "AceroMedico", true);
        Shape(root, "Techo", new(0f, 2.16f, 0f), new(.90f, .04f, .86f), "MetalOscuro", true);
        Shape(root, "Base", new(0f, .02f, 0f), new(.90f, .04f, .86f), "MetalOscuro", true);

        // Puerta con bisagra y rejillas horizontales abiertas para observar desde dentro
        var hinge = Group(root, "Bisagra", new(-.42f, 0f, -.42f));
        Shape(hinge, "Hoja inferior", new(.42f, .725f, 0f), new(.84f, 1.39f, .035f), "EsmalteVerde");
        Shape(hinge, "Hoja superior", new(.42f, 1.965f, 0f), new(.84f, .37f, .035f), "EsmalteVerde");
        Shape(hinge, "Marco izquierdo", new(.05f, 1.60f, 0f), new(.10f, .36f, .035f), "EsmalteVerde");
        Shape(hinge, "Marco derecho", new(.79f, 1.60f, 0f), new(.10f, .36f, .035f), "EsmalteVerde");
        for (int i = 0; i < 4; i++)
        {
            float ly = 1.46f + i * 0.082f;
            Shape(hinge, "Rejilla", new(.42f, ly, -.005f), new(.64f, .024f, .028f), "MetalOscuro");
        }
        Shape(hinge, "Manilla", new(.75f, 1.12f, -.038f), new(.035f, .18f, .045f), "MetalOxidado");
        Text(hinge, "CASILLERO", new(.42f, 1.96f, -.024f), 0, .54f, .10f, new Color(.88f, .88f, .76f));

        var hit = root.gameObject.AddComponent<BoxCollider>();
        hit.center = new(0f, 1.09f, -.36f);
        hit.size = new(.88f, 2.12f, .24f);

        var inside = Group(root, "Interior", new(0f, 0.02f, 0.02f), 180f);
        var exit = Group(root, "Salida", new(0f, 0.02f, -0.96f), 180f);

        locker.doorHinge = hinge;
        locker.insidePoint = inside;
        locker.exitPoint = exit;
        locker.doorOpenClip = Sound("DoorUnlockRE");
        locker.doorCloseClip = Sound("MetalDrag");
    }

    private static void Note(Transform parent, float x, float z, float yaw, string title, string body, bool final=false)
    {
        var doc = Prop(parent,"Documento",x,z,yaw,DeskTop).GetComponent<DocumentItem>();
        doc.Configure("Leer " + title.ToLowerInvariant(), title, body, final);
        Save(doc);
        Paper(doc.transform,Vector3.up*.02f,0);
    }

    private static void Pipes(Transform t, float x, float z, float length)
    {
        foreach (float y in new[]{2.71f,2.89f})
        {
            var pipe = Shape(t,"Tubería",new(x,y,z),new(.102f,length*.5f,.102f),"MetalOxidado",false,PrimitiveType.Cylinder);
            pipe.transform.localRotation = Quaternion.Euler(0,0,90);
        }
        for (float offset = -length/2+1; offset<length/2; offset+=2)
            Shape(t,"Abrazadera",new(x+offset,2.93f,z),new(.055f,.54f,.14f),"MetalOscuro");
    }
}
