using UnityEngine;
using UnityEngine.UI;

public partial class UICastBar : MonoBehaviour
{
    public GameObject panel;
    public Slider slider;
    public Text skillNameText;
    public Text progressText;

    void Update()
    {
        Player player = Player.localPlayer;
        if (player != null &&
            player.state == "CASTING" && player.skillComponent.currentSkill != -1 &&
            player.skillComponent.skills[player.skillComponent.currentSkill].showCastBar)
        {
            panel.SetActive(true);

            Skill skill = player.skillComponent.skills[player.skillComponent.currentSkill];
            float ratio = (skill.castTime - skill.CastTimeRemaining()) / skill.castTime;

            slider.value = ratio;
            skillNameText.text = skill.name;
            progressText.text = skill.CastTimeRemaining().ToString("F1") + "s";
        }
        else panel.SetActive(false);
    }
}
