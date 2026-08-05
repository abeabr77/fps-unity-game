using Unity.VisualScripting;
using UnityEngine;

public class WeaponController : MonoBehaviour
{
    private PlayerMovement playerMovement;
    private Shotgun shotgun;

    [SerializeField] private float swayMultiplier;
    [SerializeField] private float smooth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        shotgun = GetComponentInChildren<Shotgun>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            shotgun.fire();
            shotgun.recoil();
        }

        WeaponTilt();
    }

    void WeaponTilt()
    {
        
        float mouseX = Input.GetAxisRaw("Mouse X") * swayMultiplier;
        float mouseY = Input.GetAxisRaw("Mouse Y") * swayMultiplier;

        Debug.Log(mouseX);
        // Mouse Y:up and down, vectorRight= x axis on the camera which is up and down, invert the mouse input so gun tilts correctly
        Quaternion rotationX = Quaternion.AngleAxis(-mouseY, Vector3.right);
        // Mouse x: left and right, vector.up(0, 1, 0) on the y axis which is left and right on the camera
        Quaternion rotationY = Quaternion.AngleAxis(mouseX, Vector3.up);

        Quaternion targetRotation = rotationX * rotationY;

       // shotgun.transform.localRotation = Quaternion.Slerp(shotgun.transform.localRotation, targetRotation, smooth * Time.deltaTime);
    }
}
