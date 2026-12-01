using UnityEngine;

public class Breath
{
    private int power = 2;// UŒ‚—Í
    public void Attack(PlayerClassAcces p)
    {
        Debug.Log(this.power + "@ƒ_ƒ[ƒW");
        p.ApplyDamage(power);        
    }    
}
/// <summary>--------------------------------------------------------------------------------------
/// •úËŒ^ƒuƒŒƒXUŒ‚
/// </summary>-------------------------------------------------------------------------------------
public class Boss_Breath_ATK : MonoBehaviour
{
    public GameObject centerObj;
    float angle = 50;
    Breath breath = new Breath();
    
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
            breath.Attack(p);
        }
    }
}
