using UnityEngine;

public class VRTeleportPoint : MonoBehaviour
{
    public Transform player;
    public Transform destination;

    public void OnPointerEnter() { }
    public void OnPointerExit() { }
    public void OnPointerClick()
    {
        Teleport();
    }

    public void Teleport()
    {
        if (player != null)
        {
            Vector3 alvo = (destination != null) ? destination.position : transform.position;
            player.position = new Vector3(alvo.x, player.position.y, alvo.z);
        }
    }
}