using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using UnityEngine.SceneManagement;

public class WeaponFire : MonoBehaviour
{
    public EscapeMenuFunctionalities escMenu;
    public GameObject MotorcycleLight;
    public GameObject CameraHolder;
    public GameObject Fists;
    public GameObject Revolver;
    public GameObject Knife;
    public GameObject Sword;
    public GameObject Axe;
    public GameObject AssaultRifle;
    public GameObject Shotgun;
    public GameObject RPG;
    public GameObject Motorcycle;
    public GameObject motorcyclePrefab;
    public PlayerScript CheckMotorcycleSpeed;
    public Walkman walkman;

    public Animator knifeAnimator;
    public Animator fistsAnimator;
    public Animator revolverAnimator;
    public Animator swordAnimator;
    public Animator assaultRifleAnimator;
    public Animator shotgunAnimator;
    public Animator rpgAnimator;
    public Animator motorcycleAnimator;

    public Animator axeAnimator;
    public GameObject bulletPrefab;
    public Transform bulletSpawn;
    public GameObject rocketPrefab;

    public bool LightOn = false;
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
    public PlayerHealth Health;

    public enum SelectedWeapon { Fists, Revolver, Knife, Axe, Sword, AssaultRifle, Shotgun, RPG, Motorcycle }
    public SelectedWeapon currentWeapon = SelectedWeapon.Fists;
    
    public int RifleBullets = 30;
    public int RevolverBullets = 6;
    public int ShotgunBullets = 2;
    public int RPGBullets = 1;
    public int revolver_ammo = 48;
    public int rifle_ammo = 90;
    public int shotgun_ammo = 12;
    public int rockets = 12;
    
    float revolverReloadDuration = 0.30f;
    float rifleReloadDuration = 2f;
    float shotgunReloadDuration = 1f;
    float rpgReloadDuration = 2.5f;
    private float rifleFireCooldown = 0f;

    private bool isReloading = false;
    float RevolverRecoil = 1.5f;
    float RifleRecoil = 0.7f;
    float ShotgunRecoil = 2.0f;
    float RPGRecoil = 3.0f;
    float PunchRecoil = 0.2f;
    float KnifeRecoil = 0.1f;
    float AxeRecoil = 1f;
    float SwordRecoil = 0.5f;

    public int MeleeWeaponWheel = 0;
    public int MeleeWeaponCount = 3;

    private bool isAutomatic = false;
    void Start()
    {
        originalHandPos = Hand.transform.localPosition;
        ApplyWeaponStats(currentWeapon);
    }
    
    void Update()
    {       
        if (Health.isDead == true && Mouse.current.leftButton.wasPressedThisFrame && escMenu.isPaused == false){
            
            Scene activeScene = SceneManager.GetActiveScene();
            SceneManager.LoadScene(activeScene.buildIndex);
        }

        if (currentWeapon == SelectedWeapon.Motorcycle && Mouse.current.leftButton.wasPressedThisFrame && escMenu.isPaused == false) {
            LightOn = !LightOn;
            MotorcycleLight.SetActive(LightOn);
        };
        if (currentWeapon != SelectedWeapon.Motorcycle){
            LightOn = false;
            MotorcycleLight.SetActive(LightOn);
        }
        ///





        if (rifleFireCooldown > 0f)
        {
            rifleFireCooldown -= Time.deltaTime;
        }
        if (currentWeapon == SelectedWeapon.Fists)
        {
            bool isPunchingState = fistsAnimator.GetCurrentAnimatorStateInfo(0).IsName("Punching");
            isPlaying = fistsAnimator.IsInTransition(0) || (isPunchingState && fistsAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }
        else if (currentWeapon == SelectedWeapon.Revolver)
        {
            bool isRevolverState = revolverAnimator.GetCurrentAnimatorStateInfo(0).IsName("Shoot");
            isPlaying = revolverAnimator.IsInTransition(0) || (isRevolverState && revolverAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }
        else if (currentWeapon == SelectedWeapon.Knife)
        {
            bool isKnifeState = knifeAnimator.GetCurrentAnimatorStateInfo(0).IsName("Stab");
            isPlaying = knifeAnimator.IsInTransition(0) || (isKnifeState && knifeAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }
        else if (currentWeapon == SelectedWeapon.Axe)
        {
            bool isAxeState = axeAnimator.GetCurrentAnimatorStateInfo(0).IsName("Swing");
            isPlaying = axeAnimator.IsInTransition(0) || (isAxeState && axeAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }
        else if (currentWeapon == SelectedWeapon.Sword)
        {
            bool isSwordState = swordAnimator.GetCurrentAnimatorStateInfo(0).IsName("SwordSwing");
            isPlaying = swordAnimator.IsInTransition(0) || (isSwordState && swordAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }
        else if (currentWeapon == SelectedWeapon.AssaultRifle)
        {
            bool isRifleState = assaultRifleAnimator.GetCurrentAnimatorStateInfo(0).IsName("Firing");
            isPlaying = assaultRifleAnimator.IsInTransition(0) || (isRifleState && assaultRifleAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }
        else if (currentWeapon == SelectedWeapon.Shotgun)
        {
            bool isShotgunState = shotgunAnimator.GetCurrentAnimatorStateInfo(0).IsName("ShotgunShoot");
            isPlaying = shotgunAnimator.IsInTransition(0) || (isShotgunState && shotgunAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }
        else if (currentWeapon == SelectedWeapon.RPG)
        {
            bool isRPGState = rpgAnimator.GetCurrentAnimatorStateInfo(0).IsName("RPGShoot");
            isPlaying = rpgAnimator.IsInTransition(0) || (isRPGState && rpgAnimator.GetCurrentAnimatorStateInfo(0).normalizedTime < FireDelayAfter);
        }
        else if (currentWeapon == SelectedWeapon.Motorcycle)
        {
            isPlaying = false;
        }

        if (!isSwitching && !isReloading)
        {
            if (Keyboard.current.digit1Key.wasPressedThisFrame && MeleeWeaponWheel == 0 && currentWeapon != SelectedWeapon.Fists && currentWeapon != SelectedWeapon.Motorcycle)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Fists));
            }
            else if (Keyboard.current.digit1Key.wasPressedThisFrame && MeleeWeaponWheel == 1 && currentWeapon != SelectedWeapon.Knife && currentWeapon != SelectedWeapon.Motorcycle)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Knife));
            }
            else if (Keyboard.current.digit1Key.wasPressedThisFrame && MeleeWeaponWheel == 2 && currentWeapon != SelectedWeapon.Axe && currentWeapon != SelectedWeapon.Motorcycle)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Axe));
            }
            else if (Keyboard.current.digit1Key.wasPressedThisFrame && MeleeWeaponWheel == 3 && currentWeapon != SelectedWeapon.Sword && currentWeapon != SelectedWeapon.Motorcycle)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Sword));
            }

            if (Keyboard.current.digit2Key.wasPressedThisFrame && currentWeapon != SelectedWeapon.Revolver && currentWeapon != SelectedWeapon.Motorcycle)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Revolver));
            }

            if (Keyboard.current.digit3Key.wasPressedThisFrame && currentWeapon != SelectedWeapon.AssaultRifle && currentWeapon != SelectedWeapon.Motorcycle)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.AssaultRifle));
            }

            if (Keyboard.current.digit4Key.wasPressedThisFrame && currentWeapon != SelectedWeapon.Shotgun && currentWeapon != SelectedWeapon.Motorcycle)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Shotgun));
            }

            if (Keyboard.current.digit5Key.wasPressedThisFrame && currentWeapon != SelectedWeapon.RPG && currentWeapon != SelectedWeapon.Motorcycle)
            {
                StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.RPG));
            }

        //    if (Keyboard.current.digit6Key.wasPressedThisFrame && currentWeapon != SelectedWeapon.Motorcycle)
          //  {
            //    StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Motorcycle));
            //}

            if( currentWeapon == SelectedWeapon.Motorcycle && Keyboard.current.spaceKey.wasPressedThisFrame && CheckMotorcycleSpeed.throttle < 1f && escMenu.isPaused == false){

            Instantiate(motorcyclePrefab, transform.position, transform.rotation);
            StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Revolver));
            }

            if (Keyboard.current.tabKey.wasPressedThisFrame)
            {
                if (MeleeWeaponWheel == MeleeWeaponCount)
                {
                    MeleeWeaponWheel = 0;
                }
                else
                {
                    MeleeWeaponWheel += 1;
                }
            }
        }

        bool fireInput = isAutomatic
            ? Mouse.current.leftButton.isPressed
            : Mouse.current.leftButton.wasPressedThisFrame;

        if (fireInput && !isPlaying && !isSwitching && !isReloading && rifleFireCooldown <= 0f && currentWeapon != SelectedWeapon.Motorcycle && escMenu.isPaused == false && walkman.inMusicMenu == false)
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

            if (currentWeapon == SelectedWeapon.Revolver)
            {
                if (RevolverBullets > 0)
                {
                    RevolverBullets--;
                    revolverAnimator.SetTrigger("Fire");
                    StartCoroutine(FireWithDelay(FireDelay));
                }
                else if (revolver_ammo > 0 && !isReloading)
                {
                    StartCoroutine(ReloadRevolver());
                }
            }
            if (currentWeapon == SelectedWeapon.AssaultRifle)
            {
                if (RifleBullets > 0)
                {
                    rifleFireCooldown = FireDelay;
                    RifleBullets--;
                    assaultRifleAnimator.SetTrigger("Fire");
                    StartCoroutine(FireWithDelay(FireDelay));
                }
                else if (rifle_ammo > 0 && !isReloading)
                {
                    StartCoroutine(ReloadAssaultRifle());
                }
            }
            if (currentWeapon == SelectedWeapon.Shotgun)
            {
                if (ShotgunBullets > 0)
                {
                    ShotgunBullets--;
                    shotgunAnimator.SetTrigger("Fire");
                    StartCoroutine(FireWithDelay(FireDelay));
                }
                else if (shotgun_ammo > 0 && !isReloading)
                {
                    StartCoroutine(ReloadShotgun());
                }
            }
            if (currentWeapon == SelectedWeapon.RPG)
            {
                if (RPGBullets > 0)
                {
                    RPGBullets--;
                    rpgAnimator.SetTrigger("Fire");
                    StartCoroutine(FireWithDelay(FireDelay));
                }
                else if (rockets > 0 && !isReloading)
                {
                    StartCoroutine(ReloadRPG());
                }
            }
            if (currentWeapon == SelectedWeapon.Axe)
            {
                axeAnimator.SetTrigger("Fire");
                StartCoroutine(FireWithDelay(FireDelay));
            }
            if (currentWeapon == SelectedWeapon.Sword)
            {
                swordAnimator.SetTrigger("Fire");
                StartCoroutine(FireWithDelay(FireDelay));
            }
        }

        if (Keyboard.current.rKey.wasPressedThisFrame && !isSwitching && !isReloading && !isPlaying)
        {
            if (currentWeapon == SelectedWeapon.Revolver && revolver_ammo > 0)
            {
                StartCoroutine(ReloadRevolver());
            }
            else if (currentWeapon == SelectedWeapon.AssaultRifle && rifle_ammo > 0)
            {
                StartCoroutine(ReloadAssaultRifle());
            }
            else if (currentWeapon == SelectedWeapon.Shotgun && shotgun_ammo > 0)
            {
                StartCoroutine(ReloadShotgun());
            }
            else if (currentWeapon == SelectedWeapon.RPG && rockets > 0)
            {
                StartCoroutine(ReloadRPG());
            }
        }
    }

    private void ApplyWeaponStats(SelectedWeapon weapon)
    {
        currentWeapon = weapon;

        if (currentWeapon == SelectedWeapon.Fists)
        {
            isAutomatic = false;
            Fists.SetActive(true);
            Revolver.SetActive(false);
            Knife.SetActive(false);
            Axe.SetActive(false);
            Sword.SetActive(false);
            AssaultRifle.SetActive(false);
            Shotgun.SetActive(false);
            RPG.SetActive(false);
            Motorcycle.SetActive(false);

            fistsAnimator.SetBool("Fists", true);
            revolverAnimator.SetBool("Revolver", false);
            knifeAnimator.SetBool("Knife", false);
            axeAnimator.SetBool("Axe", false);
            swordAnimator.SetBool("Sword", false);
            assaultRifleAnimator.SetBool("AssaultRifle",false);
            shotgunAnimator.SetBool("Shotgun", false);
            rpgAnimator.SetBool("RPG", false);
            motorcycleAnimator.SetBool("Motorcycle", false);

            bulletVelocity = 5f; 
            bulletLifetime = 0.05f;
            FireDelay = 0.30f;
            FireDelayAfter = 0.35f;
            bulletSize = 0.2f;
        }
        if (currentWeapon == SelectedWeapon.Revolver)
        {
            isAutomatic = false;
            Fists.SetActive(false);
            Revolver.SetActive(true);
            Knife.SetActive(false);
            Axe.SetActive(false);
            Sword.SetActive(false);
            AssaultRifle.SetActive(false);
            Shotgun.SetActive(false);
            RPG.SetActive(false);
            Motorcycle.SetActive(false);

            fistsAnimator.SetBool("Fists", false);
            revolverAnimator.SetBool("Revolver", true);
            knifeAnimator.SetBool("Knife", false);
            axeAnimator.SetBool("Axe", false);
            swordAnimator.SetBool("Sword", false);
            assaultRifleAnimator.SetBool("AssaultRifle",false);
            shotgunAnimator.SetBool("Shotgun", false);
            rpgAnimator.SetBool("RPG", false);
            motorcycleAnimator.SetBool("Motorcycle", false);

            bulletVelocity = 20f; 
            bulletLifetime = 1.2f;
            FireDelay = 0.10f;
            FireDelayAfter = 0.75f;
            bulletSize = 0.3f;
        }
        if (currentWeapon == SelectedWeapon.Knife)
        {
            isAutomatic = false;
            Fists.SetActive(false);
            Revolver.SetActive(false);
            Knife.SetActive(true);
            Axe.SetActive(false);
            Sword.SetActive(false);
            AssaultRifle.SetActive(false);
            Shotgun.SetActive(false);
            RPG.SetActive(false);
            Motorcycle.SetActive(false);

            fistsAnimator.SetBool("Fists", false);
            revolverAnimator.SetBool("Revolver", false);
            knifeAnimator.SetBool("Knife", true);
            axeAnimator.SetBool("Axe", false);
            swordAnimator.SetBool("Sword", false);
            
            assaultRifleAnimator.SetBool("AssaultRifle",false);
            shotgunAnimator.SetBool("Shotgun", false);
            rpgAnimator.SetBool("RPG", false);
            motorcycleAnimator.SetBool("Motorcycle", false);

            bulletVelocity = 5f; 
            bulletLifetime = 0.05f;
            FireDelay = 0.30f;
            FireDelayAfter = 0.9f;
            bulletSize = 0.1f;
        }
        if (currentWeapon == SelectedWeapon.Axe)
        {
            isAutomatic = false;
            Fists.SetActive(false);
            Revolver.SetActive(false);
            Knife.SetActive(false);
            Axe.SetActive(true);
            Sword.SetActive(false);
            AssaultRifle.SetActive(false);
            Shotgun.SetActive(false);
            RPG.SetActive(false);
            Motorcycle.SetActive(false);

            fistsAnimator.SetBool("Fists", false);
            revolverAnimator.SetBool("Revolver", false);
            knifeAnimator.SetBool("Knife", false);
            axeAnimator.SetBool("Axe", true);
            swordAnimator.SetBool("Sword", false);
            assaultRifleAnimator.SetBool("AssaultRifle",false);
            shotgunAnimator.SetBool("Shotgun", false);
            rpgAnimator.SetBool("RPG", false);
            motorcycleAnimator.SetBool("Motorcycle", false);

            bulletVelocity = 5f; 
            bulletLifetime = 0.05f; 
            FireDelay = 0.40f; 
            FireDelayAfter = 1.2f;
            bulletSize = 0.15f;
        }
        if (currentWeapon == SelectedWeapon.Sword)
        {
            isAutomatic = false;
            Fists.SetActive(false);
            Revolver.SetActive(false);
            Knife.SetActive(false);
            AssaultRifle.SetActive(false);
            Axe.SetActive(false);
            Sword.SetActive(true);
            Shotgun.SetActive(false);
            RPG.SetActive(false);
            Motorcycle.SetActive(false);

            fistsAnimator.SetBool("Fists", false);
            revolverAnimator.SetBool("Revolver", false);
            knifeAnimator.SetBool("Knife", false);
            axeAnimator.SetBool("Axe", false);
            swordAnimator.SetBool("Sword",true);
            assaultRifleAnimator.SetBool("AssaultRifle",false);
            shotgunAnimator.SetBool("Shotgun", false);
            rpgAnimator.SetBool("RPG", false);
            motorcycleAnimator.SetBool("Motorcycle", false);
            
            bulletVelocity = 5f; 
            bulletLifetime = 0.05f; 
            FireDelay = 0.40f; 
            FireDelayAfter = 1.2f;
            bulletSize = 0.15f;
        }
        if (currentWeapon == SelectedWeapon.AssaultRifle)
        {
            isAutomatic = true;
            Fists.SetActive(false);
            Revolver.SetActive(false);
            AssaultRifle.SetActive(true);
            Knife.SetActive(false);
            Axe.SetActive(false);
            Sword.SetActive(false);
            Shotgun.SetActive(false);
            RPG.SetActive(false);
            Motorcycle.SetActive(false);

            assaultRifleAnimator.SetBool("AssaultRifle",true);
            fistsAnimator.SetBool("Fists", false);
            revolverAnimator.SetBool("Revolver", false);
            knifeAnimator.SetBool("Knife", false);
            axeAnimator.SetBool("Axe", false);
            swordAnimator.SetBool("Sword", false);
            shotgunAnimator.SetBool("Shotgun", false);
            rpgAnimator.SetBool("RPG", false);
            motorcycleAnimator.SetBool("Motorcycle", false);

            bulletVelocity = 20f; 
            bulletLifetime = 1.2f;
            FireDelay = 0.10f;
            FireDelayAfter = 0.4f;
            bulletSize = 0.3f;
        }
        if (currentWeapon == SelectedWeapon.Shotgun)
        {
            isAutomatic = false;
            Fists.SetActive(false);
            Revolver.SetActive(false);
            AssaultRifle.SetActive(false);
            Knife.SetActive(false);
            Axe.SetActive(false);
            Sword.SetActive(false);
            Shotgun.SetActive(true);
            RPG.SetActive(false);
            Motorcycle.SetActive(false);

            shotgunAnimator.SetBool("Shotgun", true);
            assaultRifleAnimator.SetBool("AssaultRifle", false);
            fistsAnimator.SetBool("Fists", false);
            revolverAnimator.SetBool("Revolver", false);
            knifeAnimator.SetBool("Knife", false);
            axeAnimator.SetBool("Axe", false);
            swordAnimator.SetBool("Sword", false);
            rpgAnimator.SetBool("RPG", false);
            motorcycleAnimator.SetBool("Motorcycle", false);

            bulletVelocity = 25f;
            bulletLifetime = 0.07f;
            FireDelay = 0.15f;
            FireDelayAfter = 0.85f;
            bulletSize = 0.35f;
        }
        if (currentWeapon == SelectedWeapon.RPG)
        {
            isAutomatic = false;
            Fists.SetActive(false);
            Revolver.SetActive(false);
            AssaultRifle.SetActive(false);
            Knife.SetActive(false);
            Axe.SetActive(false);
            Sword.SetActive(false);
            Shotgun.SetActive(false);
            RPG.SetActive(true);
            if (Motorcycle != null) Motorcycle.SetActive(false);

            rpgAnimator.SetBool("RPG", true);
            shotgunAnimator.SetBool("Shotgun", false);
            assaultRifleAnimator.SetBool("AssaultRifle", false);
            fistsAnimator.SetBool("Fists", false);
            revolverAnimator.SetBool("Revolver", false);
            knifeAnimator.SetBool("Knife", false);
            axeAnimator.SetBool("Axe", false);
            swordAnimator.SetBool("Sword", false);
            if (motorcycleAnimator != null) motorcycleAnimator.SetBool("Motorcycle", false);

            bulletVelocity = 12f;
            bulletLifetime = 1f;
            FireDelay = 0.25f;
            FireDelayAfter = 0.85f;
            bulletSize = 0.35f;
        }
        if (currentWeapon == SelectedWeapon.Motorcycle)
        {
            isAutomatic = false;
            Fists.SetActive(false);
            Revolver.SetActive(false);
            AssaultRifle.SetActive(false);
            Knife.SetActive(false);
            Axe.SetActive(false);
            Sword.SetActive(false);
            Shotgun.SetActive(false);
            RPG.SetActive(false);
            if (Motorcycle != null) Motorcycle.SetActive(true);

            if (motorcycleAnimator != null) motorcycleAnimator.SetBool("Motorcycle", true);
            rpgAnimator.SetBool("RPG", false);
            shotgunAnimator.SetBool("Shotgun", false);
            assaultRifleAnimator.SetBool("AssaultRifle", false);
            fistsAnimator.SetBool("Fists", false);
            revolverAnimator.SetBool("Revolver", false);
            knifeAnimator.SetBool("Knife", false);
            axeAnimator.SetBool("Axe", false);
            swordAnimator.SetBool("Sword", false);
        }

    }

    public void SwitchToMotorCycle(){
        currentWeapon = SelectedWeapon.Motorcycle;
        StartCoroutine(SwitchWeaponRoutine(SelectedWeapon.Motorcycle));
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

    private IEnumerator ReloadAssaultRifle()
    {
        if (RifleBullets == 30) {
            yield break;
        }
        isReloading = true;
        Vector3 targetPos = originalHandPos - new Vector3(0, reloadDropAmount, 0);
        float elapsed = 0f;
        
        
        while (elapsed < rifleReloadDuration)
        {
            Hand.transform.localPosition = Vector3.Lerp(originalHandPos, targetPos, elapsed / rifleReloadDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        Hand.transform.localPosition = targetPos;

        while (RifleBullets < 30 && rifle_ammo > 0)
        {
            rifle_ammo--;
            RifleBullets++;
        }

        elapsed = 0f;
        while (elapsed < rifleReloadDuration)
        {
            Hand.transform.localPosition = Vector3.Lerp(targetPos, originalHandPos, elapsed / rifleReloadDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        Hand.transform.localPosition = originalHandPos;

        isReloading = false;
    }

    private IEnumerator ReloadShotgun()
    {
        if (ShotgunBullets == 2) {
            yield break;
        }
        isReloading = true;
        Vector3 targetPos = originalHandPos - new Vector3(0, reloadDropAmount, 0);
        float elapsed = 0f;

        while (elapsed < shotgunReloadDuration)
        {
            Hand.transform.localPosition = Vector3.Lerp(originalHandPos, targetPos, elapsed / shotgunReloadDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        Hand.transform.localPosition = targetPos;

        while (ShotgunBullets < 2 && shotgun_ammo > 0)
        {
            shotgun_ammo--;
            ShotgunBullets++;
        }

        elapsed = 0f;
        while (elapsed < shotgunReloadDuration)
        {
            Hand.transform.localPosition = Vector3.Lerp(targetPos, originalHandPos, elapsed / shotgunReloadDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        Hand.transform.localPosition = originalHandPos;

        isReloading = false;
    }

    private IEnumerator ReloadRPG()
    {
        if (RPGBullets == 1) {
            yield break;
        }
        isReloading = true;
        Vector3 targetPos = originalHandPos - new Vector3(0, reloadDropAmount, 0);
        float elapsed = 0f;

        while (elapsed < rpgReloadDuration)
        {
            Hand.transform.localPosition = Vector3.Lerp(originalHandPos, targetPos, elapsed / rpgReloadDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }
        Hand.transform.localPosition = targetPos;

        while (RPGBullets < 1 && rockets > 0)
        {
            rockets--;
            RPGBullets++;
        }

        elapsed = 0f;
        while (elapsed < rpgReloadDuration)
        {
            Hand.transform.localPosition = Vector3.Lerp(targetPos, originalHandPos, elapsed / rpgReloadDuration);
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
       
    }

    void FireWeapon()
    {
        if (currentWeapon == SelectedWeapon.Motorcycle) return;

        

        if (currentWeapon == SelectedWeapon.RPG){
        GameObject rocket = Instantiate(rocketPrefab, bulletSpawn.position, bulletSpawn.rotation);
        rocket.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward.normalized * bulletVelocity, ForceMode.Impulse);
        
        }else{
        GameObject bullet = Instantiate(bulletPrefab, bulletSpawn.position, Quaternion.identity);
        bullet.transform.localScale = Vector3.one * bulletSize;
        bullet.GetComponent<Rigidbody>().AddForce(bulletSpawn.forward.normalized * bulletVelocity, ForceMode.Impulse);
        StartCoroutine(DestroyBulletAfterTime(bullet, bulletLifetime));
        
       

        
        
        
        if (currentWeapon == SelectedWeapon.Fists){
            TrailRenderer trail = bullet.GetComponentInChildren<TrailRenderer>();
            if (trail != null) trail.enabled = false;
        }
        if (currentWeapon == SelectedWeapon.Revolver){
            TrailRenderer trail = bullet.GetComponentInChildren<TrailRenderer>();
            if (trail != null) trail.enabled = true;
        }
        if (currentWeapon == SelectedWeapon.AssaultRifle){
            TrailRenderer trail = bullet.GetComponentInChildren<TrailRenderer>();
            if (trail != null) trail.enabled = true;
        }
        if (currentWeapon == SelectedWeapon.Shotgun){
            TrailRenderer trail = bullet.GetComponentInChildren<TrailRenderer>();
            if (trail != null) trail.enabled = true;
        }
        
        if (currentWeapon == SelectedWeapon.Knife){
            TrailRenderer trail = bullet.GetComponentInChildren<TrailRenderer>();
            if (trail != null) trail.enabled = false;
        }
        if (currentWeapon == SelectedWeapon.Axe){
            TrailRenderer trail = bullet.GetComponentInChildren<TrailRenderer>();
            if (trail != null) trail.enabled = false;
        }
        if (currentWeapon == SelectedWeapon.Sword){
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
        if (currentWeapon == SelectedWeapon.Revolver)
        {
            bulletScript.bulletDamage = 34; 
            ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
            if (shakeScript != null) StartCoroutine(shakeScript.Shake(0.12f, RevolverRecoil)); 
        }
        if (currentWeapon == SelectedWeapon.AssaultRifle)
        {
            bulletScript.bulletDamage = 15; 
            ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
            if (shakeScript != null) StartCoroutine(shakeScript.Shake(0.12f, RifleRecoil)); 
        }
        if (currentWeapon == SelectedWeapon.Shotgun)
        {
            bulletScript.bulletDamage = 50;
            ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
            if (shakeScript != null) StartCoroutine(shakeScript.Shake(0.12f, ShotgunRecoil));
        }
        if (currentWeapon == SelectedWeapon.RPG)
        {
            bulletScript.bulletDamage = 50;
            ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
            if (shakeScript != null) StartCoroutine(shakeScript.Shake(0.12f, RPGRecoil));
        }
        if (currentWeapon == SelectedWeapon.Knife)
        {
            bulletScript.bulletDamage = 20; 
            ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
            if (shakeScript != null) StartCoroutine(shakeScript.Shake(0.12f, KnifeRecoil)); 
        }
        if (currentWeapon == SelectedWeapon.Axe)
        {
            bulletScript.bulletDamage = 50; 
            ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
            if (shakeScript != null) StartCoroutine(shakeScript.Shake(0.12f, AxeRecoil)); 
        }
        if (currentWeapon == SelectedWeapon.Sword)
        {
            bulletScript.bulletDamage = 40; 
            ScreenShake shakeScript = FindObjectOfType<ScreenShake>();
            if (shakeScript != null) StartCoroutine(shakeScript.Shake(0.12f, SwordRecoil)); 
        }

        }
       
            
            
            
            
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

