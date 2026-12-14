using UnityEngine;

[CreateAssetMenu(menuName = "NewCharacterStatus")]
public class CharacterStatus : ScriptableObject
{
    public float scale = 1f;
    public int hp = 0;
    public int atackpower = 0;
    public int difensepower = 0;
    public float turretattackspan = 0;
    public float mortarattackspan = 0;
    public float cannonattackspan = 0;
    public float speed = 0;
}
