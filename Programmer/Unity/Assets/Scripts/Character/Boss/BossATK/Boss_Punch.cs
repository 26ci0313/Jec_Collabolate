using UnityEngine;

public class Punch
{
    private int power = 1;// UŒ‚—Í
    public void Attack(PlayerClassAcces p)
    {
        Debug.Log(this.power + "@ƒ_ƒ[ƒW");
        p.ApplyDamage(power);
    }
}
/// <summary>--------------------------------------------------------------------------------------
/// ‰¡‰£‚è‚Ì‘ÅŒ‚UŒ‚
/// </summary>-------------------------------------------------------------------------------------
public class Boss_Punch : MonoBehaviour
{
    public GameObject centerObj;
    float angle = 50;
    Punch punch = new Punch();

    void Update()
    {
        //RotateAround(‰ñ“]Šî€‚ÌêŠ,²,‰ñ“]Šp“x)
        transform.RotateAround(centerObj.transform.position, Vector3.up/*Y²*/, angle * Time.deltaTime);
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
