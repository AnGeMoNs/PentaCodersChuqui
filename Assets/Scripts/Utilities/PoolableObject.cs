using UnityEngine;

// Desactiva el objeto del pool despues de unos segundos
public sealed class PoolableObject : MonoBehaviour
{
    public float lifeTime = 1f;
    private void OnEnable() => Invoke(nameof(ReturnToPool), lifeTime);
    private void OnDisable() => CancelInvoke();
    private void ReturnToPool() => gameObject.SetActive(false);
}
