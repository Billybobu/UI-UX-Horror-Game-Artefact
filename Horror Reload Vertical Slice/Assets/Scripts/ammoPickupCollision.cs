using UnityEngine;

public class ammoPickupCollision : MonoBehaviour
{
    public pistolShoot pistolShoot;
    public int ammoToAdd;
    public ammoPopUp ammoPopUp;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("pistolAmmo"))
        {
            ammoToAdd = Random.Range(3, 6); // Randomly add between 3 and 5 ammo
            pistolShoot.reserveAmmo += ammoToAdd;
            ammoPopUp.SpawnAmmoPopUp();
            Destroy(other.gameObject);
        }
    }
}
