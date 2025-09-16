using UnityEngine;
using TMPro;

public class BattleManager : MonoBehaviour
{  

    public Card playerWeapon;
    public Card enemyWeapon;
    public bool battleInAction = true;
    public bool inTurn = true; 
    public GameObject damagePlayerDisplay;
    public GameObject damageEnemyDisplay;
    public GameObject nextBattleButton; 
    public TextMeshProUGUI endBattleText;      

    

    // Update is called once per frame
    void Update()
    {
        if (!battleInAction) 
        {
            endBattleText.gameObject.SetActive(true); 
        }

        if (inTurn)        
            nextBattleButton.gameObject.SetActive(true);        
        else
            nextBattleButton.gameObject.SetActive(false); 
        
    }

    public void TurnFirstDisplay() 
    {
        if (battleInAction && inTurn)
        {
            inTurn = false; 
            if (playerWeapon.weapon.speed > enemyWeapon.weapon.speed)
            {
                PlayerAttack();
                Invoke("TurnSecondDisplay", 2f);
            }
            else if (playerWeapon.weapon.speed < enemyWeapon.weapon.speed)
            {
                EnemyAttack();
                Invoke("TurnSecondDisplay", 2f);
            }
            else
            {
                PlayerAttack();
                EnemyAttack();

                Debug.Log("Player and Enemy attacked at the same time");
            }
        }
    }

    public void TurnSecondDisplay() 
    {
        if (playerWeapon.weapon.speed > enemyWeapon.weapon.speed)
        {
            EnemyAttack(); 
        }
        else if (playerWeapon.weapon.speed < enemyWeapon.weapon.speed)
        {
            PlayerAttack(); 
        }

        inTurn = true; 
    }

    public void PlayerAttack() 
    {
        enemyWeapon.weapon.hp -= playerWeapon.weapon.might;
        if (enemyWeapon.weapon.hp < 0)
        {
            enemyWeapon.weapon.hp = 0; 
            battleInAction = false;
        } 

        displayDamage(damageEnemyDisplay);
        Debug.Log("Player Attacked");
        Debug.Log("EnemyHP: " + enemyWeapon.weapon.hp); 
    }

    public void EnemyAttack() 
    {
        playerWeapon.weapon.hp -= enemyWeapon.weapon.might;
        if (playerWeapon.weapon.hp < 0)
        {
            playerWeapon.weapon.hp = 0; 
            battleInAction = false;
        }

        displayDamage(damagePlayerDisplay); 
        Debug.Log("Enemy Attacked");
        Debug.Log("PlayerHP: " + playerWeapon.weapon.hp); 
    }


    public void displayDamage(GameObject target) 
    {
        target.gameObject.SetActive(true);
        Invoke("disactivateObjects", 0.5f); 
    }

    public void disactivateObjects() 
    {
        damagePlayerDisplay.gameObject.SetActive(false);
        damageEnemyDisplay.gameObject.SetActive(false); 
}

}
