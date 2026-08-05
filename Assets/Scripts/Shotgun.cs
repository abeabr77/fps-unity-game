using System.Collections;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class Shotgun : MonoBehaviour
{
    private PlayerMovement playerMovement;
    private ParticleSystem shotgunMuzzleFlash;
    private FPSCamera cameraFX;
    [SerializeField] private Light muzzleLight;
    [SerializeField] private float recoilMultiplier;
    [SerializeField] private float recoilSmoothing;

    public bool recoilT = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerMovement = GetComponentInParent<PlayerMovement>();
        shotgunMuzzleFlash = GetComponentInChildren<ParticleSystem>();
        cameraFX = GetComponentInParent<FPSCamera>();
        muzzleLight.enabled = false;
        
    }

    private IEnumerator MuzzleDuration()
    {
        yield return new WaitForSeconds(0.05f);
        muzzleLight.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        if (recoilT)
        {
            recoil();
            recoilT = false;
        }

    }
    
    public void fire()
    {
        Debug.Log("shotgun fired");
        playerMovement.ShotgunBlast();

        shotgunMuzzleFlash.Play();
        muzzleLight.enabled = true;
        StartCoroutine(MuzzleDuration());

        cameraFX.StartShake();
  
    }

    public void recoil()
    {
        Quaternion startRotation = transform.localRotation;

        Quaternion tilt = Quaternion.AngleAxis(5 * recoilMultiplier, Vector3.right);
        Quaternion targetRotation = transform.localRotation * tilt;
        transform.localRotation = Quaternion.Slerp(transform.localRotation, targetRotation, recoilSmoothing * Time.deltaTime);
        // weapon tilt from weapon controller interfering with recoil 

    }
}
