using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    public TMP_Text healthNumber;
    public WeaponFire weaponFire;
    public PlayerHealth healthScript;
    public PlayerScript playerMovement;
    public Image healthBarFill;
    public Image healthBarbackround;
    public GameObject RespawnWall;
    public GameObject Hand;

    public Image SkullLit;
    public Image Skulldeco;
    public Image EmptyGauge;
    public Image FilledGauge;
    public Image dash1Container;
    public Image dash2Container;
    public Image dash3Container;
    public Image dash1Fill;
    public Image dash2Fill;
    public Image dash3Fill;
    public Image dashLine;
    public int dashCounter = 3;
    
    public TMP_Text moneyText;
    public int money = 0;

    public TMP_Text ammoText;

    void Start(){
        RespawnWall.SetActive(false);
    }
    void Update()
    {   
        if(weaponFire.LightOn == true && weaponFire.currentWeapon == WeaponFire.SelectedWeapon.Motorcycle)
        {
            SkullLit.enabled = true;
        }else{
            SkullLit.enabled = false;
        }
        // Health bar
        healthBarFill.fillAmount = (float)healthScript.currentHealth / healthScript.maxHealth;
                if (healthScript.currentHealth > 0)
        {
            healthNumber.text = healthScript.currentHealth.ToString();
        }
        else
        {
            healthNumber.text = "0";
        }
        // Dash icons fill
        if (playerMovement.dashCounter >= 1) dash1Fill.fillAmount = 1f;
        else dash1Fill.fillAmount = 0f;

        if (playerMovement.dashCounter >= 2) dash2Fill.fillAmount = 1f;
        else dash2Fill.fillAmount = 0f;

        if (playerMovement.dashCounter >= 3) dash3Fill.fillAmount = 1f;
        else dash3Fill.fillAmount = 0f;

        FilledGauge.fillAmount = playerMovement.throttle / playerMovement.maxThrottle;
        


        if (weaponFire.currentWeapon == WeaponFire.SelectedWeapon.Motorcycle){
            dash1Fill.enabled = false;
            dash2Fill.enabled = false;
            dash3Fill.enabled = false;
            dashLine.enabled = false;
            dash1Container.enabled = false;
            dash2Container.enabled = false;
            dash3Container.enabled = false;
            EmptyGauge.enabled = true;
            FilledGauge.enabled = true;
            Skulldeco.enabled = true;
        }else{
            dash1Fill.enabled = true;
            dash2Fill.enabled = true;
            dash3Fill.enabled = true;
            dashLine.enabled = true;
            dash1Container.enabled = true;
            dash2Container.enabled = true;
            dash3Container.enabled = true;
            EmptyGauge.enabled = false;
            FilledGauge.enabled = false;
            Skulldeco.enabled = false;
            SkullLit.enabled = false;
        }

        if (healthScript.currentHealth < 1){
         //   Debug.Log("Debug forhealth script working.");
             dash1Fill.enabled = false;
            dash2Fill.enabled = false;
            dash3Fill.enabled = false;
            dashLine.enabled = false;
            dash1Container.enabled = false;
            dash2Container.enabled = false;
            dash3Container.enabled = false;
            EmptyGauge.enabled = false;
            FilledGauge.enabled = false;
            Skulldeco.enabled = false;
            healthBarFill.enabled = false;
            healthBarbackround.enabled = false;
            RespawnWall.SetActive(true);
            Hand.SetActive(false);
        }




        // Money
        moneyText.text = "$" + money;

        // Ammo
        if (weaponFire.currentWeapon == WeaponFire.SelectedWeapon.Revolver)
        {
            ammoText.text = weaponFire.RevolverBullets + "/" + weaponFire.revolver_ammo;
        }
        else if (weaponFire.currentWeapon == WeaponFire.SelectedWeapon.AssaultRifle)
        {
            ammoText.text = weaponFire.RifleBullets + "/" + weaponFire.rifle_ammo;
        }
        else if (weaponFire.currentWeapon == WeaponFire.SelectedWeapon.Shotgun)
        {
            ammoText.text = weaponFire.ShotgunBullets + "/" + weaponFire.shotgun_ammo;
        }
        else if (weaponFire.currentWeapon == WeaponFire.SelectedWeapon.RPG)
        {
            ammoText.text = weaponFire.RPGBullets + "/" + weaponFire.rockets;
        }
        else
        {
            ammoText.text = " ";
        }
    }
}