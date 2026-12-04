using UnityEngine;
using UnityEngine.UI;

public class UpgradeMoney : MonoBehaviour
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

    public void _UpgradeMoneyScale()
    {
        if(gm.moneyScale >= 100) return;

        int[] after = mas.Minus(gm.money, gm.cost_UpgradeMoneyScale);
        if (after != null)
        {
            gm.money = after;
            gm.NotifyMoneyChanged();

            gm.moneyScale++;
            gm.cost_UpgradeMoneyScale = mas.MultiplyByFloat(gm.cost_UpgradeMoneyScale, 5.5f);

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
        string upgrade = "множитель   ";

        name = "Лояльность";
        inf = "Больше кредитов за единицу";

        if(gm.moneyScale < 100)
        {
            upgrade += gm.moneyScale + " ->  " + (gm.moneyScale+1);
            Texting(name, inf, upgrade, gm.cost_UpgradeMoneyScale);
        }
        else
        {
            upgrade = "Максимум";
            moneyText.text = "";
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
        if(mas.Compare(gm.money, gm.cost_UpgradeMoneyScale) >= 0)
        {
            gameObject.GetComponent<Image>().color = canBuy;
        }
        else gameObject.GetComponent<Image>().color = notCanBuy;
    }
}