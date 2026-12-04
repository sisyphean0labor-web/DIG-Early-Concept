using UnityEngine;
using UnityEngine.UI;

public class UpgradeDamage : MonoBehaviour
{
    [Header("Usings")]
    [SerializeField] private GameManager gm;
    [SerializeField] private Massives mas;
    [SerializeField] private Uyazvimost u_script;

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

    public void _UpgradeDamageScale()
    {
        if(gm.damageScale >= 10) return;

        int[] after = mas.Minus(gm.money, gm.cost_UpgradeDamageScale);
        if (after != null)
        {
            gm.money = after;
            gm.NotifyMoneyChanged();

            gm.damageScale++;
            gm.cost_UpgradeDamageScale = mas.MultiplyByFloat(gm.cost_UpgradeDamageScale, 3.5f);

            EnableTexting();
            u_script.RandomizePosition();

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
        string upgrade = "множитель   ";

        name = "Слабое место";
        if(gm.damageScale <= 1)
        {
            inf = "Добавляет уязвимые точки на поверхности плоти";
            Texting(name, inf, upgrade, gm.cost_UpgradeDamageScale);
        }
        else if(gm.damageScale < 10)
        {
            inf = "Больше единиц за одно копание в уязвимой зоне";
            upgrade += gm.damageScale + " ->  " + (gm.damageScale+1);
            Texting(name, inf, upgrade, gm.cost_UpgradeDamageScale);
        }
        else
        {
            upgrade = "Максимум";
            Texting(name, inf, upgrade, gm.cost_UpgradeDamageScale);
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
        if(mas.Compare(gm.money, gm.cost_UpgradeDamageScale) >= 0)
        {
            gameObject.GetComponent<Image>().color = canBuy;
        }
        else gameObject.GetComponent<Image>().color = notCanBuy;
    }
}