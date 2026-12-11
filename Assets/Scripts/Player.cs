using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

public class Player : MonoBehaviour
{
    [Header("Cam")]
    [SerializeField] Camera cam;
    [SerializeField] float sens;
    [SerializeField] float xLimit;
    float xRotation = 0f;
    float yRotation = 0f;

    [Header("Bullet")]
    [SerializeField] private GameObject bulletPrefab;
    private List<GameObject> bullets;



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

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject bullet;
        bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().BulletDirection = cam.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0)).direction;
        bullets.Add(bullet);
        
        // play shot sound
    }
}
