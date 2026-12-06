using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class WeaponFire : MonoBehaviour
{
    public GameObject CameraHolder;
    public GameObject Fists;
    public GameObject Revolver;
    public GameObject Knife;
    public Animator knifeAnimator;
    public Animator fistsAnimator;
    public Animator revolverAnimator;
    public GameObject bulletPrefab;
    public Transform bulletSpawn;
    
    float bulletVelocity = 30f; 
    float bulletLifetime = 3f;
    float FireDelay = 0.30f;
    float FireDelayAfter = 0.35f;
    float bulletSize; 
    private bool isPlaying = false;
    public GameObject Hand;
    private Vector3 originalHandPos;
    private bool isSwitching = false;
    public float switchDropAmount = 0.4f;
    public float reloadDropAmount = 0.2f;
    public float switchDuration = 0.15f;  
    
    public enum SelectedWeapon { Fists, Revolver, Knife }
    public SelectedWeapon currentWeapon = SelectedWeapon.Fists;
    
    public int RevolverBullets = 6;
    public int revolver_ammo = 48;
    public int rifle_ammo = 0;
    public int shotgun_ammo = 0;
    public int rockets = 0;
    
    float revolverReloadDuration = 0.30f;
    private bool isReloading = false;
    float RevolverRecoil = 1.5f;
    float PunchRecoil = 0.3f;
    float KnifeRecoil = 0.1f;

    void Start()
    {
        originalHandPos = Hand.transform.localPosition;
        ApplyWeaponStats(currentWeapon); // Applies stats for initial weapon on start
    }
 
    void Update()
    {   
        // Check animation playing based on current weapon
        if (currentWeapon == SelectedWeapon.Fists) {
           bool isPunchingState = fistsAnimator.GetCurrentAnimatorStateInfo(0).IsName("Punching");
           isPlaying = fistsAnimator.IsInTransition(0) || (isPunchingState && fistsAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }
        if (currentWeapon == SelectedWeapon.Revolver) {
           bool isRevolverState = revolverAnimator.GetCurrentAnimatorStateInfo(0).IsName("Shoot");
           isPlaying = revolverAnimator.IsInTransition(0) || (isRevolverState && revolverAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }
        if (currentWeapon == SelectedWeapon.Knife) {
           bool isKnifeState = knifeAnimator.GetCurrentAnimatorStateInfo(0).IsName("Stab");
           isPlaying = knifeAnimator.IsInTransition(0) || (isKnifeState && knifeAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }

        // Weapon Switching 
        if (!isSwitching && !isReloading)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame && currentWeapon != SelectedWeapon.Fists)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Fists));
            }
            if (Keyboard.current.digit2Key.wasPressedThisFrame && currentWeapon != SelectedWeapon.Revolver)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Revolver));
            }
            if (Keyboard.current.digit3Key.wasPressedThisFrame && currentWeapon != SelectedWeapon.Knife)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Knife));
            }
        }

        // Firing
        if (Mouse.current.leftButton.wasPressedThisFrame && !isPlaying && !isSwitching)
        {   
            if (currentWeapon == SelectedWeapon.Fists)
            {
                fistsAnimator.SetTrigger("Fire");
                StartCoroutine(FireWithDelay(FireDelay));
            }
            if (currentWeapon == SelectedWeapon.Knife)
            {
                knifeAnimator.SetTrigger("Fire"); 
                StartCoroutine(FireWithDelay(FireDelay));
            }
            if (currentWeapon == SelectedWeapon.Revolver && RevolverBullets > 0)
            {
                revolverAnimator.SetTrigger("Fire");
                StartCoroutine(FireWithDelay(FireDelay));
            }
            else if (revolver_ammo > 0)
            {
                StartCoroutine(ReloadRevolver());
            }
        }

        // Reloading
        if (Keyboard.current.rKey.wasPressedThisFrame && !isSwitching && !isReloading && !isPlaying)
        {
            if (currentWeapon == SelectedWeapon.Revolver)
            {
                StartCoroutine(ReloadRevolver());
            }
        }
    }

    private void ApplyWeaponStats(SelectedWeapon weapon)
    {
        currentWeapon = weapon;

        if (currentWeapon == SelectedWeapon.Fists)
        {
            Fists.SetActive(true);
            Revolver.SetActive(false);
            Knife.SetActive(false);
            fistsAnimator.SetBool("Fists", true);
            revolverAnimator.SetBool("Revolver", false);
            knifeAnimator.SetBool("Knife", false);
            bulletVelocity = 5f; 
            bulletLifetime = 0.1f;
            FireDelay = 0.30f;
            FireDelayAfter = 0.35f;
            bulletSize = 0.1f;
        }
        if (currentWeapon == SelectedWeapon.Revolver)
        {
            Fists.SetActive(false);
            Revolver.SetActive(true);
            Knife.SetActive(false);
            fistsAnimator.SetBool("Fists", false);
            revolverAnimator.SetBool("Revolver", true);
            knifeAnimator.SetBool("Knife", false);
            bulletVelocity = 20f; 
            bulletLifetime = 1.2f;
            FireDelay = 0.10f;
            FireDelayAfter = 0.75f;
            bulletSize = 0.3f;
        }
        if (currentWeapon == SelectedWeapon.Knife)
        {
            Fists.SetActive(false);
            Revolver.SetActive(false);
            Knife.SetActive(true);
            fistsAnimator.SetBool("Fists", false);
            revolverAnimator.SetBool("Revolver", false);
            knifeAnimator.SetBool("Knife", true);
            bulletVelocity = 5f; 
            bulletLifetime = 0.1f; // 
            FireDelay = 0.30f;
            FireDelayAfter = 0.9f;
            bulletSize = 0.15f;
        }
    }

    private IEnumerator ReloadRevolver()
    {
        if (RevolverBullets == 6) {
            yield break;
        }
        isReloading = true;
        Vector3 targetPos = originalHandPos - new Vector3(0, reloadDropAmount, 0);
        float elapsed = 0f;
        int bulletsToReload = 6 - RevolverBullets;
        
        while (elapsed < revolverReloadDuration * bulletsToReload)
        {
            Hand.transform.localPosition = Vector3.Lerp(originalHandPos, targetPos, elapsed / revolverReloadDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        Hand.transform.localPosition = targetPos;

        while (RevolverBullets < 6)
        {
            revolver_ammo--;
            RevolverBullets++;
        }

        elapsed = 0f;
        while (elapsed < revolverReloadDuration * bulletsToReload)
        {
            Hand.transform.localPosition = Vector3.Lerp(targetPos, originalHandPos, elapsed / revolverReloadDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        Hand.transform.localPosition = originalHandPos;

        isReloading = false;
    }

    private IEnumerator FireWithDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        FireWeapon();
        if (currentWeapon == SelectedWeapon.Revolver)
        {
            RevolverBullets--;
        }
    }

    void FireWeapon()
    {
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity);
        bullet.transform.localScale = Vector3.one * bulletSize;
        
        if (currentWeapon == SelectedWeapon.Fists){
            TrailRenderer trail = bullet.GetComponentInChildren<TrailRenderer>();
            if (trail != null) trail.enabled = false;
        }
        if (currentWeapon == SelectedWeapon.Revolver){
            TrailRenderer trail = bullet.GetComponentInChildren<TrailRenderer>();
            if (trail != null) trail.enabled = true;
        }
        if (currentWeapon == SelectedWeapon.Knife){
            TrailRenderer trail = bullet.GetComponentInChildren<TrailRenderer>();
            if (trail != null) trail.enabled = false;
        }
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        
        if (currentWeapon == SelectedWeapon.Fists)
        {
            bulletScript.bulletDamage = 10; 
            ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
            if (shakeScript != null) StartCoroutine(shakeScript.Shake(0.12f, PunchRecoil)); 
        }
        else if (currentWeapon == SelectedWeapon.Revolver)
        {
            bulletScript.bulletDamage = 34; 
            ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
            if (shakeScript != null) StartCoroutine(shakeScript.Shake(0.12f, RevolverRecoil)); 
        }
        else if (currentWeapon == SelectedWeapon.Knife)
        {
            bulletScript.bulletDamage = 25; 
            ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
            if (shakeScript != null) StartCoroutine(shakeScript.Shake(0.12f, KnifeRecoil)); 
        }

        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward.normalized * bulletVelocity, ForceMode.Impulse);
        StartCoroutine(DestroyBulletAfterTime(bullet, bulletLifetime));
    }

    private IEnumerator DestroyBulletAfterTime(GameObject bullet, float timeUntilDelete)
    {
        yield return new WaitForSeconds(timeUntilDelete);
        Destroy(bullet);
    }

    private IEnumerator SwitchWeaponRoutine(SelectedWeapon targetWeapon)
    {
        isSwitching = true;

        // Move Hand Down
        Vector3 targetPos = originalHandPos - new Vector3(0, switchDropAmount, 0);
        float elapsed = 0f;

        while (elapsed < switchDuration)
        {
            Hand.transform.localPosition = Vector3.Lerp(originalHandPos, targetPos, elapsed / switchDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        Hand.transform.localPosition = targetPos;

        // Apply new weapon stats and models right when hand is at the bottom
        ApplyWeaponStats(targetWeapon);

        // Move Hand Back Up
        elapsed = 0f;
        while (elapsed < switchDuration)
        {
            Hand.transform.localPosition = Vector3.Lerp(targetPos, originalHandPos, elapsed / switchDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        Hand.transform.localPosition = originalHandPos;

        isSwitching = false;
    }
}