using UnityEngine;

// Singleton simple por escena para evitar duplicados al volver al menu
public abstract class GenericSingleton<T> : MonoBehaviour where T : Component
{
    private static T current;
    public static T Instance => current != null ? current : current = FindFirstObjectByType<T>();

    protected virtual void Awake()
    {
        current = GetComponent<T>();
        Initialization();
    }

    protected virtual void Initialization() { }
}
