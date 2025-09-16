using UnityEngine;
using TMPro; 

public class Card : MonoBehaviour
{
    public Weapon weapon;

    public string cardName;
    public TextMeshProUGUI _uiCardText;
    public TextMeshProUGUI _uiCardHP; 
    public GameObject cardSprite;
    public string side;
    public int currentHP; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        cardName = weapon.name;
        _uiCardText.text = side + " " + cardName;

        if (cardSprite != null)
        {
            SpriteRenderer spriteRenderer = cardSprite.GetComponent<SpriteRenderer>();

            spriteRenderer.sprite = weapon.artwork;
        }

        weapon.hp = weapon.maxHP;
        currentHP = weapon.hp; 
        _uiCardHP.text = weapon.hp + " / " + weapon.maxHP; 
    }

    // Update is called once per frame
    void Update()
    {
        if(weapon.hp != currentHP) 
        {
            _uiCardHP.text = weapon.hp + " / " + weapon.maxHP;
            currentHP = weapon.hp; 
        }
        
    }
}
