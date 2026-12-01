using UnityEngine;

public class HPunch
{
    private int power = 2;// UŒ‚—Í
    public void Attack(PlayerClassAcces p)
    {
        Debug.Log(this.power + "@ƒ_ƒ[ƒW");
        p.ApplyDamage(power);
    }
}
/// <summary>--------------------------------------------------------------------------------------
/// ‘äƒpƒ“‚Ì‚æ‚¤‚ÈU‚è‰º‚ë‚·‘ÅŒ‚UŒ‚
/// </summary>-------------------------------------------------------------------------------------
public class Boss_Hammer_Punch : MonoBehaviour
{
    public GameObject centerObj;
    float angle = -180f;// 1•b‚ ‚½‚è‚Ì‰ñ“]Šp“x
    HPunch punch = new HPunch();

    void Start()
    {

    }

    void Update()
    {
        //RotateAround(‰ñ“]Šî€‚ÌêŠ,²,‰ñ“]Šp“x)
        transform.RotateAround(centerObj.transform.position, Vector3.forward/**/, angle * Time.deltaTime);
    }
    private void OnTriggerEnter(Collider other)
    {
        PlayerClassAcces p = other.GetComponent<PlayerClassAcces>();

        if (p != null)// ‚Å‚È‚¯‚ê‚Î
        {
            punch.Attack(p);
        }
    }

}
