using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;
using UnityEditor.Rendering;

public class Player : MonoBehaviour
{
    [Header("Cam")]
    [SerializeField] Camera cam;
    [SerializeField] float sens;
    [SerializeField] float xLimit;
    float xRotation = 0f;

    [Header("Bullet")]
    [SerializeField] private GameObject bulletPrefab;
    [SerializeField] private float shootDelay = 0.5f;
    private List<GameObject> bullets;
    private float shootDelayCounter = 0f;
    private bool canShoot = true;


    [Header("Debug")]
    [SerializeField] private GameObject panel;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        bullets = new List<GameObject>();
    }

    void Update()
    {
        xRotation += -Input.GetAxis("Mouse Y") * sens;
        xRotation = Mathf.Clamp(xRotation, -xLimit, xLimit); 
        cam.transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);
        transform.rotation *= Quaternion.Euler(0, Input.GetAxis("Mouse X") * sens, 0f);

        ShootDelayCheck();
        CheckInput();
    }

    void CheckInput()
    {
        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if(canShoot) Shoot();
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            panel.SetActive(!panel.activeSelf);
        }
    }

    void Shoot()
    {
        GameManager.Instance.PlayOneShot(ref GameManager.Instance.gunShot, GameManager.Instance.gunShotEvent, this.gameObject);
        canShoot = false;
        GameObject bullet;
        bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().BulletDirection = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0)).direction;
        bullets.Add(bullet);

        // play shot sound
    }

    void ShootDelayCheck()
    {
        if (!canShoot)
        {
            shootDelayCounter += Time.deltaTime;
            if (shootDelayCounter >= shootDelay)
            {
                canShoot = true;
                shootDelayCounter = 0f;
            }
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            PlayerDeath();
        }
    }

    private void PlayerDeath()
    {
        GameManager.Instance.StopSound(ref GameManager.Instance.windLoop);
        GameManager.Instance.PlayOneShot(ref GameManager.Instance.playerDeath, GameManager.Instance.playerDeathEvent, this.gameObject);
        GameManager.Instance.StopSound(ref GameManager.Instance.zombieLoop);
        SceneManager.LoadScene("Outro");
    }
}
