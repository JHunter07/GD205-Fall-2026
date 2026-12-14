using Unity.VisualScripting;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private float mouseSensitivity = 100f;
    private float xRotation;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

    }
    void Update()
    {
        float mousex = Input.GetAxis("MouseX") * mouseSensitivity * Time.deltaTime;
        float mousey = Input.GetAxis("MouseY") * mouseSensitivity * Time.deltaTime;
        xRotation -= mousey;
        xRotation= Mathf.Clamp(xRotation, -80, 80);

        transform.localRotation = Quaternion.Euler(xRotation, 0, 0);
        player.Rotate(Vector3.up * mousex);
    }

}
