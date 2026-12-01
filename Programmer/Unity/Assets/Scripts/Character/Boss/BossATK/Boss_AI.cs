using NUnit.Framework.Internal.Execution;
using UnityEngine;
using UnityEngine.InputSystem;

public class BossAI
{
    public int hp = 6;
    public void SubtractHP()// 試用ギミック
    {
        --hp;        
        Debug.Log("ボスHP = "+ hp);
    }

    public void PlusHP()
    {
        ++hp;
        Debug.Log("ボスHP = " + hp);
    }

    /// <summary>--------------------------------------------------------------
    /// ボスの部位破壊がされたとき
    /// </summary>
    public void BrokenParts()
    {

    }

    /// <summary>--------------------------------------------------------------
    /// ボスHPが残り半分のとき追加する行動
    /// ストーンエッジの追加
    /// </summary>
    public void halfHP()
    {

    }

    /// <summary>--------------------------------------------------------------
    /// ボスHPが残り20%のとき
    /// </summary>
    public void TwentyHP()
    {

    }

}

/// <summary>--------------------------------------------------------------------------------------
/// ボスの行動制御
/// </summary>-------------------------------------------------------------------------------------
public class Boss_AI : MonoBehaviour
{
    BossAI bossAI = new BossAI();

    // 行動選出用変数
    public float span = 3.0f;// 3秒間隔で乱数を取得
    public float delta = 0;
    int randomATK;


    void Start()
    {
        
    }

    void Update()
    {
        // 試用ギミック
        if(Keyboard.current.eKey.wasPressedThisFrame && 0 < bossAI.hp)
        {
            bossAI.SubtractHP();
        }

        if (bossAI.hp < 6 && Keyboard.current.qKey.wasPressedThisFrame)
        {
            bossAI.PlusHP();
        }


        this.delta += Time.deltaTime;
        if(this.delta > this.span)
        {
            this.delta = 0;
            randomATK = Random.Range(0, 11);
            /*if ()
            {
            }*/
        }

        if(bossAI.hp < (bossAI.hp / 2))
        {

        }
    }

}
