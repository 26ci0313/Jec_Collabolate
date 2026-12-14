using UnityEngine;

public class PlayerClass
{
    public int hp = 0;
    public int atackpower = 0;
    public int difensepower = 0;
    public float turretattackspan = 0;
    public float mortarattackspan = 0;
    public float cannonattackspan = 0;
    public float speed = 0;

    public enum Direction { left, center, right };
    public Direction direction;
    public enum State { normal, wark, jump, stun, death };
    public State state;
    public enum SpotterState { Equipment, unarmed };//覗いている・覗いていないの状態管理
    public SpotterState spoterstate = SpotterState.unarmed;

    public enum AttackState { OnAttack, OffAttack }
    public AttackState attackState = AttackState.OffAttack;

    /// <summary>--------------------------------------------------------------------------------------
    /// プレイヤー被ダメージ処理
    /// </summary>
    /// <param name="damage"></param>
    public void Damage(int damage)
    {
        hp -= damage;// プレイヤーHPをボスの攻撃力分だけ減らす
    }

    public float Atack(float magnification)
    {
        return atackpower * magnification;
    }
}
public class PlayerClassAcces : MonoBehaviour
{
    [SerializeField] CharacterStatus playerstatus;
    public PlayerClass player = new PlayerClass();
    void Awake()
    {
        transform.localScale = new Vector3(playerstatus.scale, playerstatus.scale, playerstatus.scale);
        player.hp = playerstatus.hp;
        player.atackpower = playerstatus.atackpower;
        player.difensepower = playerstatus.difensepower;
        player.turretattackspan = playerstatus.turretattackspan;
        player.mortarattackspan = playerstatus.mortarattackspan;
        player.cannonattackspan = playerstatus.cannonattackspan;

        player.speed = playerstatus.speed;
        Debug.Log("プレイヤーのHP" + player.hp + "プレイヤーの攻撃力" + player.atackpower + "プレイヤーの防御力" + player.difensepower);
    }

    public void ApplyDamage(int damage)// 引数はボスの攻撃力が入る
    {
        player.Damage(damage);
    }
}
