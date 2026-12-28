using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform alvo;
    public float suavidade = 0.15f;
    Vector3 velocidade;

    void LateUpdate()
    {
        if (alvo == null) return;
        Vector3 destino = new Vector3(alvo.position.x, alvo.position.y + 1f, -10f);
        transform.position = Vector3.SmoothDamp(transform.position, destino, ref velocidade, suavidade);
    }
}
