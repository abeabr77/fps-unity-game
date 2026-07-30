using UnityEngine;

public class WeaponController : MonoBehaviour
{
    private PlayerMovement playerMovement;
    public Shotgun shotgun;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GetComponent<PlayerMovement>();
        shotgun = GetComponentInChildren<Shotgun>();
        if (shotgun != null )
        {
            shotgun.check();
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetButtonDown("Fire1"))
        {
            Debug.Log("Clicked");
            playerMovement.ShotgunBlast();
        }
    }
}
