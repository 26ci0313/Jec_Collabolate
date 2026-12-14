using UnityEngine;
using UnityEngine.UI;

public class Chaacter_UI : MonoBehaviour
{
    [SerializeField] PlayerClassAcces playerClass;
    [SerializeField] BossClassAcces bossClass;

    [SerializeField] Slider playerSlider;
    [SerializeField] Slider bossSlider;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerSlider.maxValue = playerClass.player.hp;
        bossSlider.maxValue = bossClass.boss.hp;
    }

    // Update is called once per frame
    void Update()
    {
        playerSlider.value = playerClass.player.hp;
        bossSlider.value = bossClass.boss.hp;
    }
}
