using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;

public class Shotgun : MonoBehaviour
{
    public int maxAmmo;
    public int maxAmmo2;
    int currentAmmo;
    int currentAmmo2;
    public GameObject bulletPrefab;
    public GameObject bulletPrefab2;
    BulletLogic bL;
    BulletLogic bL2;
    MovementScript mv;
    public Transform gunPoint;
    public Camera Cam;
    float reloadTimer;
    float reloadTimer2;
    bool isReloading = false;
    bool isReloading2 = false;
    float shotTimer;
    float shotTimer2;
    public GameObject crosshair;
    public TextMeshProUGUI ammoText;
    public TextMeshProUGUI ammoText2;
    public Slider reloadSlider;
    public Slider reloadSlider2;
    public GameObject muzzleFlash;
    
    public float shootVol;

    int bulletId;


    void Start()
    {
        bL = bulletPrefab.GetComponent<BulletLogic>();
        bL2 = bulletPrefab2.GetComponent<BulletLogic>();
        mv = GetComponent<MovementScript>();
        maxAmmo = bL.ammoCount;
        maxAmmo2 = bL2.ammoCount;
        currentAmmo = maxAmmo;
        currentAmmo2 = maxAmmo2;
        reloadTimer = bL.reloadTime;
        reloadTimer2 = bL2.reloadTime;
        shotTimer = 0;
        shotTimer2 = 0;
    }
    void Update()
    {
        crosshair.transform.localScale = new Vector3(bL.spread/9, bL.spread/9, 1);
        if (bulletId > 100000f)
        {
            bulletId = 0;
        }
        bL = bulletPrefab.GetComponent<BulletLogic>();
        bL2 = bulletPrefab2.GetComponent<BulletLogic>();
        maxAmmo = bL.ammoCount;
        if (currentAmmo> maxAmmo)
        {
            currentAmmo = maxAmmo;
        }
        maxAmmo2 = bL2.ammoCount;
        if (currentAmmo2 > maxAmmo2)
        {
            currentAmmo2 = maxAmmo2;
        }
        if (!isReloading)
        {
            ammoText.text = currentAmmo + "/" + maxAmmo;
            reloadSlider.value = 0;
        }
        else
        {
            reloadSlider.maxValue = reloadTimer;
            reloadSlider.value += Time.deltaTime;
        }
        if (!isReloading2)
        {
            ammoText2.text = currentAmmo2 + "/" + maxAmmo2;
            reloadSlider2.value = 0;
        }
        else
        {
            reloadSlider2.maxValue = reloadTimer2;
            reloadSlider2.value += Time.deltaTime;
        }
    }
    
    void Shoot()
    {
        SoundManager.instance.PlaySound(bL.shootSounds[Random.Range(0, bL.shootSounds.Length)], transform, shootVol);
        

        GameObject flash = Instantiate(muzzleFlash, gunPoint.position, gunPoint.rotation);
        flash.transform.parent = gunPoint;


        Ray ray = Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        Vector3 targetPoint;
        if (Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point;
        }
        else
        {
            //if shooting air
            targetPoint = ray.GetPoint(75);
        }

        Vector3 directionWithoutSpread = targetPoint - gunPoint.position;
        gunPoint.forward = directionWithoutSpread.normalized;

            

        if (bL.bulletCount == 1)
        {
            bulletId ++;
            bL.id = bulletId;
            GameObject currentBullet = Instantiate(bulletPrefab, gunPoint.position, Quaternion.identity);
            currentBullet.transform.forward = directionWithoutSpread.normalized;
            currentBullet.GetComponent<Rigidbody>().AddForce(directionWithoutSpread.normalized * bL.speed, ForceMode.Impulse);
            currentBullet.GetComponent<Rigidbody>().AddForce(Cam.transform.up * bL.upwardForce, ForceMode.Impulse);
        }
        else
        {
            bulletId ++;
            for (int i = 0; i < bL.bulletCount; i++)
            {
                bL.id = bulletId;
                Vector3 randomSpread = Random.insideUnitCircle * bL.spread;
                GameObject currentBullet = Instantiate(bulletPrefab, gunPoint.position, Quaternion.identity);
                currentBullet.transform.rotation = gunPoint.rotation * Quaternion.Euler(randomSpread);
                currentBullet.GetComponent<Rigidbody>().AddForce(currentBullet.transform.forward * bL.speed, ForceMode.Impulse);
                currentBullet.GetComponent<Rigidbody>().AddForce(Cam.transform.up * bL.upwardForce, ForceMode.Impulse);
            }
        }
        StartCoroutine(ShotTimerCoroutine());
        currentAmmo--; 
    }
    void Shoot2()
    {
        SoundManager.instance.PlaySound(bL2.shootSounds[Random.Range(0, bL2.shootSounds.Length)], transform, shootVol);

        GameObject flash = Instantiate(muzzleFlash, gunPoint.position, gunPoint.rotation);
        flash.transform.parent = gunPoint;


        Ray ray = Cam.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        RaycastHit hit;

        Vector3 targetPoint;
        if (Physics.Raycast(ray, out hit))
        {
            targetPoint = hit.point;
        }
        else
        {
            //if shooting air
            targetPoint = ray.GetPoint(75);
        }

        Vector3 directionWithoutSpread = targetPoint - gunPoint.position;
        gunPoint.forward = directionWithoutSpread.normalized;

            

        if (bL2.bulletCount == 1)
        {
            bulletId ++;
            bL2.id = bulletId;
            GameObject currentBullet = Instantiate(bulletPrefab2, gunPoint.position, Quaternion.identity);
            currentBullet.transform.forward = directionWithoutSpread.normalized;
            currentBullet.GetComponent<Rigidbody>().AddForce(directionWithoutSpread.normalized * bL2.speed, ForceMode.Impulse);
            currentBullet.GetComponent<Rigidbody>().AddForce(Cam.transform.up * bL2.upwardForce, ForceMode.Impulse);
        }
        else
        {
            bulletId ++;
            for (int i = 0; i < bL2.bulletCount; i++)
            {
                bL2.id = bulletId;
                Vector3 randomSpread = Random.insideUnitCircle * bL2.spread;
                GameObject currentBullet = Instantiate(bulletPrefab2, gunPoint.position, Quaternion.identity);
                currentBullet.transform.rotation = gunPoint.rotation * Quaternion.Euler(randomSpread);
                currentBullet.GetComponent<Rigidbody>().AddForce(currentBullet.transform.forward * bL2.speed, ForceMode.Impulse);
                currentBullet.GetComponent<Rigidbody>().AddForce(Cam.transform.up * bL2.upwardForce, ForceMode.Impulse);
            }
        }
        StartCoroutine(ShotTimerCoroutine2());
        currentAmmo2--; 
    }


    void OnShoot(InputValue value)
    {
        if (value.isPressed)
        {
            if (currentAmmo > 0 && shotTimer <= 0 && !isReloading)
            {
                Shoot();
            }
            if (currentAmmo <= 0 && !isReloading)
            {
                Reload();
            }
            
        }
    }
    void OnShoot2(InputValue value)
    {
        if (value.isPressed)
        {
            if (currentAmmo2 > 0 && shotTimer2 <= 0 && !isReloading2)
            {
                Shoot2();
            }
            if (currentAmmo2 <= 0 && !isReloading2)
            {
                Reload2();
            }
            
        }
    }
    void OnReload(InputValue value)
    {
        if (value.isPressed)
        {
            Reload();
            Reload2();
        }
    }

    void Reload()
    {
        bL = bulletPrefab.GetComponent<BulletLogic>();
        maxAmmo = bL.ammoCount;
        if (currentAmmo < maxAmmo && !isReloading)
        {
            StartCoroutine(ReloadCoroutine());
        }
    }
    void Reload2()
    {
        bL2 = bulletPrefab2.GetComponent<BulletLogic>();
        maxAmmo2 = bL2.ammoCount;
        if (currentAmmo2 < maxAmmo2 && !isReloading2)
        {
            StartCoroutine(ReloadCoroutine2());
        }
    }
    IEnumerator ReloadCoroutine()
    {
        ammoText.text = "...";
        isReloading = true;
        bL = bulletPrefab.GetComponent<BulletLogic>();
        maxAmmo = bL.ammoCount;
        reloadTimer = bL.reloadTime;
        if (currentAmmo < maxAmmo)
        {
            yield return new WaitForSeconds(reloadTimer);
            currentAmmo = maxAmmo;
            isReloading = false;
            yield break;
        }
    }
    IEnumerator ReloadCoroutine2()
    {
        ammoText2.text = "...";
        isReloading2 = true;
        bL2 = bulletPrefab2.GetComponent<BulletLogic>();
        maxAmmo2 = bL2.ammoCount;
        reloadTimer2 = bL2.reloadTime;
        if (currentAmmo2 < maxAmmo2)
        {
            yield return new WaitForSeconds(reloadTimer2);
            currentAmmo2 = maxAmmo2;
            isReloading2 = false;
            yield break;
        }
    }
    IEnumerator ShotTimerCoroutine()
    {
        bL = bulletPrefab.GetComponent<BulletLogic>();
        shotTimer = bL.timeBetweenShots;
        if (shotTimer > 0)
        {
            yield return new WaitForSeconds(shotTimer);
            shotTimer = 0;
            yield break;
        }
    }
    IEnumerator ShotTimerCoroutine2()
    {
        bL2 = bulletPrefab2.GetComponent<BulletLogic>();
        shotTimer2 = bL2.timeBetweenShots;
        if (shotTimer2 > 0)
        {
            yield return new WaitForSeconds(shotTimer2);
            shotTimer2 = 0;
            yield break;
        }
    }
}
