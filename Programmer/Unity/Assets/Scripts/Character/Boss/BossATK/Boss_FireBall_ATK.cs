using UnityEngine;

public class FireBall
{
    private int power = 3;// 攻撃力
    public void Attack(PlayerClassAcces p)
    {
        Debug.Log(this.power + "　ダメージ");
        p.ApplyDamage(power);
    }
}

public class Boss_FireBall_ATK : MonoBehaviour
{
    /*public void Shoot(Vector3 dir)
    {
        GetComponent<Rigidbody>().AddForce (dir);
    }

    private void OnCollisionEnter(Collision col)
    {
        GetComponent<ParticleSystem>().Play();
        //Destroy(gameObject);
    }

    void Start()
    {
        Application.targetFrameRate = 60;
        Shoot(new Vector3(-1400, -700, 0));
    }

    void Update()
    {
        
    }*/
}
