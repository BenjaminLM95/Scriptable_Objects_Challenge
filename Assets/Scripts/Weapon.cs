using UnityEngine;


[CreateAssetMenu(fileName = "New Weapon", menuName = "Weapon", order = 1)]
public class Weapon : ScriptableObject
{
    public new string name;
    public int might;
    public Sprite artwork;
    public int maxHP;
    public int hp;
    public int speed; 
    

}
