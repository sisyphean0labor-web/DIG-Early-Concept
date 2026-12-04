using UnityEngine;
using UnityEngine.UI;

public class UpgradeSpeed : MonoBehaviour
{
    [Header("Usings")]
    [SerializeField] private GameManager gm;
    [SerializeField] private Massives mas;

    [Header("UI")]
    [SerializeField] private Text nameText;
    [SerializeField] private Text infText;
    [SerializeField] private Text upgradeText;
    [SerializeField] private Text costText;
    [SerializeField] private Text moneyText;

    [Header("UI color")]
    [SerializeField] private Color canBuy;
    [SerializeField] private Color notCanBuy;

    [Header("Sound")]
    [SerializeField] private Sound_Player s_p;
    [SerializeField] private AudioClip buy, notBuy;


    void OnEnable()
    {
        EnableTexting();
        if (gm != null) gm.OnMoneyChanged += podsvet;
    }

    void OnDisable()
    {
        if (gm != null) gm.OnMoneyChanged -= podsvet;
    }

    public void _UpgradeSpeed()
    {
        if(gm.speed >= 10) return;

        int[] after = mas.Minus(gm.money, gm.cost_UpgradeSpeed);
        if (after != null)
        {
            gm.money = after;
            gm.NotifyMoneyChanged();

            gm.speed = gm.speed * 1.1f;
            gm.cost_UpgradeSpeed = mas.MultiplyByFloat(gm.cost_UpgradeSpeed, 2.9f);

            EnableTexting();

            s_p.PlaySound(buy);
        }
        else
        {
            // "Недостаточно средств"
            s_p.PlaySound(notBuy);
        }
    }




    private void EnableTexting()
    {
        string name = "";
        string inf = "";
        string upgrade = "скорость   ";

        name = "Скорая нога";
        inf = "Больше скорость передвижения";

        if(gm.speed < 10)
        {
            upgrade += gm.speed + " ->  " + gm.speed * 1.25f;
            Texting(name, inf, upgrade, gm.cost_UpgradeSpeed);
        }
        else
        {
            upgrade = "Максимум";
            Texting(name, inf, upgrade, gm.cost_UpgradeSpeed);
            costText.text = "";
        }
        
        podsvet();
    }
    private void Texting(string name, string inf, string upgrade, int[] cost)
    {
        nameText.text = name;
        infText.text = inf;
        upgradeText.text = upgrade;
        costText.text = mas.Texting(cost, "#");

        moneyText.text = mas.Texting(gm.money, "#");
    }
    private void podsvet()
    {
        if(mas.Compare(gm.money, gm.cost_UpgradeSpeed) >= 0)
        {
            gameObject.GetComponent<Image>().color = canBuy;
        }
        else gameObject.GetComponent<Image>().color = notCanBuy;
    }
}
