using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ammoPopUp : MonoBehaviour
{
    public GameObject ammoPopUpSprite;
    public TextMeshProUGUI ammoPopUpText;
    public ammoPickupCollision ammoPickupCollision;
    public float popUpDuration = 1f; // Duration for which the pop-up is visible
    float popUpTimer = 0f;
    bool isPopUpActive = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isPopUpActive)
        {
            popUpTimer += Time.deltaTime;
            if (popUpTimer >= popUpDuration)
            {
                ammoPopUpSprite.SetActive(false);
                ammoPopUpText.gameObject.SetActive(false);
                isPopUpActive = false;
                popUpTimer = 0f;
            }
        }
    }

    public void SpawnAmmoPopUp()
    {
        ammoPopUpText.text = "+" + ammoPickupCollision.ammoToAdd.ToString();
        ammoPopUpSprite.SetActive(true);
        ammoPopUpText.gameObject.SetActive(true);
        isPopUpActive = true;
        popUpTimer = 0f;
    }
}
