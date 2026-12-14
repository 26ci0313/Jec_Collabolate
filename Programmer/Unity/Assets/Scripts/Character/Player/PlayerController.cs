using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public PlayerClassAcces playerClass;
    public BossClassAcces bossClass;
    [Header("攻撃指令を受けるタレットをアタッチ")]
    public Turret[] turret;
    public Mortar_shell[] mortar_Shells;
    public Cannon[] cannons;
    private float angle; // 円周上の現在位置
    private float targetY = -0.9f;
    [SerializeField] private Transform center; // 円の中心
    [Header("ボスからの半径")]
    [SerializeField] private float radius = 40f;
    [Header("基本の移動速度")]
    [SerializeField] public float defaultwarkspeed = 1.0f;
    private float turretgo = 0;
    private float mortargo = 0;
    private float cannongo = 0;
    private float moveInput;
    void Start()
    {
        // プレイヤーと円の中心との位置の差を求める
        Vector3 offset = transform.position - center.position;
        // プレイヤーの初期位置から、円周上の角度を求める
        angle = Mathf.Atan2(offset.z, offset.x);
        playerClass = GetComponent<PlayerClassAcces>();
        playerClass.player.speed = defaultwarkspeed;
    }
    void OnSprint(InputValue value)
    {
        // 死亡またはスタンの時は入力を一切受け付けない
        if (playerClass.player.state == PlayerClass.State.death || playerClass.player.state == PlayerClass.State.stun)
        {
            return;
        }
        if (playerClass.player.spoterstate != PlayerClass.SpotterState.Equipment)
        {
            if (value.isPressed)//Spotterボタンが押された時
            {
                playerClass.player.speed = defaultwarkspeed * 1.3f;
            }
            else//Spotterボタンが離された時
            {
                playerClass.player.speed = defaultwarkspeed;
            }
        }
    }
    void OnAttack(InputValue value)
    {
        // 死亡またはスタンの時は入力を一切受け付けない
        if (playerClass.player.state == PlayerClass.State.death || playerClass.player.state == PlayerClass.State.stun)
        {
            return;
        }
        if (value.isPressed)//Attackボタンが押された時
        {
            //攻撃のステータスを入れ替える
            if (playerClass.player.attackState == PlayerClass.AttackState.OnAttack)
            {
                playerClass.player.attackState = PlayerClass.AttackState.OffAttack;
            }
            else
            {
                playerClass.player.attackState = PlayerClass.AttackState.OnAttack;
            }
        }
    }

    void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        moveInput = input.x;
    }
    void Update()
    {
        if (playerClass.player.state == PlayerClass.State.death || playerClass.player.state == PlayerClass.State.stun)
        {
            return;
        }
        if (Keyboard.current.iKey.wasPressedThisFrame)
        {
            playerClass.player.state = PlayerClass.State.death;
            return;
        }
        if (playerClass.player.attackState == PlayerClass.AttackState.OnAttack)
        {
            turretgo += Time.deltaTime;
            mortargo += Time.deltaTime;
            cannongo += Time.deltaTime;
        }
        if (playerClass.player.turretattackspan < turretgo)
        {
            for (int t = 0; t < turret.Length; ++t)
            {
                Transform target = turret[t].DetermineTarget();
                turretgo = 0;
                turret[t].ShootAt(target);
            }
        }
        if (playerClass.player.mortarattackspan < mortargo)
        {
            for (int m = 0; m < mortar_Shells.Length; ++m)
            {
                Transform target = mortar_Shells[m].boss;
                mortargo = 0;
                mortar_Shells[m].ShootAt(target);
            }
        }
        if (playerClass.player.cannonattackspan < cannongo)
        {
            for (int c = 0; c < cannons.Length; ++c)
            {
                Transform target = cannons[c].DetermineTarget();
                cannongo = 0;
                cannons[c].ShootAt(target);
            }
        }
        //移動処理&方向処理---------------------------------------------------------------

        // 左右キーの入力取得
        float input = moveInput;

        //スティックのデッドゾーン的なやつ
        if (Mathf.Abs(input) < 0.2f)
        {
            input = 0f;
        }

        // 入力方向に応じて角度を変化させる
        angle += playerClass.player.speed * input * Time.deltaTime;

        // 角度からX座標を計算
        float x = Mathf.Cos(angle) * radius;
        // 角度からZ座標を計算
        float z = Mathf.Sin(angle) * radius;

        // プレイヤーの位置を円周上の座標に更新する
        transform.position = new Vector3(
            center.position.x + x, // 円の中心のX座標に計算したX座標を加える
            transform.position.y,  // Y座標はそのまま維持
            center.position.z + z  // 円の中心のZ座標に計算したZ座標を加える
        );

        // --- 1. 常に円の中心を向くベースの回転を計算 ---
        Vector3 directionToCenter = center.position - transform.position;
        directionToCenter.y = 0f; // 高低差を無視して水平面で計算

        if (directionToCenter != Vector3.zero)
        {
            // 中心を向く標準の回転（基準）
            Quaternion baseRotation = Quaternion.LookRotation(directionToCenter);

            // --- 2. 入力に応じて向き（オフセット）を変更 ---
            float yawOffset = 0f;

            if (input == 0)
            {
                playerClass.player.direction = PlayerClass.Direction.center;
                playerClass.player.state = PlayerClass.State.normal;
                yawOffset = 0f; // 中心を真っ直ぐ向く
            }
            else if (input > 0)
            {
                playerClass.player.direction = PlayerClass.Direction.right;
                playerClass.player.state = PlayerClass.State.wark;
                yawOffset = 90f; // 中心方向を基準に右へ90度傾ける
            }
            else // input < 0
            {
                playerClass.player.direction = PlayerClass.Direction.left;
                playerClass.player.state = PlayerClass.State.wark;
                yawOffset = -90f; // 中心方向を基準に左へ90度傾ける
            }

            // 基準の回転（中心方向）に、入力によるオフセット回転を掛け合わせて合成する
            transform.rotation = baseRotation * Quaternion.Euler(0f, yawOffset, 0f);
        }
        //-------------------------------------------------------------------------------------------------

    }
    void LateUpdate()
    {
        Vector3 currentPosition = transform.position;

        // Y座標だけを強制的に固定値に書き換える
        currentPosition.y = targetY;

        transform.position = currentPosition;
    }
}