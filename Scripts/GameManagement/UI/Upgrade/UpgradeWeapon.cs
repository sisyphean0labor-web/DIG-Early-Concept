using UnityEngine;
using UnityEngine.UI;

public class UpgradeWeapon : MonoBehaviour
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


    public void _UpgradeWeapon()
    {
        if(gm.gunNum >= 5 && gm.gunStage <= 0) return;


        int[] after = mas.Minus(gm.money, gm.cost_UpgradeWeapon);
        if (after != null)
        {
            gm.money = after;
            gm.NotifyMoneyChanged();
 
            NewWeapon();

            PlayerWeapon();

            s_p.PlaySound(buy);
        }
        else
        {
            // "Недостаточно средств"
            s_p.PlaySound(notBuy);
        }
    }
    private void NewWeapon()
    {
        int[] stagesPerWeapon = { 2, 5, 10, 15, 20, 40 };//руки. вилка. ложка. лопата. измельчитель. огнемет

        if (gm.gunStage <= 0)
        {
            gm.gunNum++;
            gm.gunStage = stagesPerWeapon[gm.gunNum];
        }

        // Сначала эффект текущего оружия
        switch (gm.gunNum)
        {
            case 0:
                gm.damage = mas.Plus(gm.damage, new int[] { 1 });//руки
                gm.cost_UpgradeWeapon = mas.Plus(gm.cost_UpgradeWeapon, new int[] { 10 });
                break;
            case 1:
                gm.damage = mas.Plus(gm.damage, new int[] { 1 });//вилка
                gm.cost_UpgradeWeapon = mas.Plus(gm.cost_UpgradeWeapon, new int[] { 15 });
                break;
            case 2:
                gm.damage = mas.MultiplyByFloat(gm.damage, 1.5f);//ложка
                gm.cost_UpgradeWeapon = mas.MultiplyByFloat(gm.cost_UpgradeWeapon, 1.2f);
                break;
            case 3:
                gm.damage = mas.MultiplyByFloat(gm.damage, 1.4f);//лопата
                gm.cost_UpgradeWeapon = mas.MultiplyByFloat(gm.cost_UpgradeWeapon, 1.4f);
                break;
            case 4:
                gm.damage = mas.MultiplyByFloat(gm.damage, 1.3f);//измельчитель
                gm.cost_UpgradeWeapon = mas.MultiplyByFloat(gm.cost_UpgradeWeapon, 1.3f);
                break;
            case 5:
                gm.damage = mas.MultiplyByFloat(gm.damage, 1.1f);//огнемет
                gm.cost_UpgradeWeapon = mas.MultiplyByFloat(gm.cost_UpgradeWeapon, 1.2f);
                break;
            // ...
            default:
                return; // оружие закончилось
        }

        // Потом счётчик
        gm.gunStage--;

        EnableTexting();
    }


    private void Texting(string name, string inf, string upgrade, int[] cost)
    {
        nameText.text = name;
        infText.text = inf;
        upgradeText.text = upgrade;
        costText.text = mas.Texting(cost, "#");

        moneyText.text = mas.Texting(gm.money, "#");
    }


    private void EnableTexting()
    {
        string name = "";
        string inf = "";
        string upgrade = "урон   ";
        switch (gm.gunNum)
        {
            case 0:
                if(gm.gunStage > 0)
                {
                    name = "Подключить две руки";
                    inf = "Зачерпывать плоть эффективнее двумя руками";
                    upgrade += mas.Texting(gm.damage) + " ->  " + mas.Texting(mas.Plus(gm.damage, new int[] { 1 }));
                }
                else
                {
                    name = "Получить вилку";
                    inf = "не бойся ножа, бойся вилки";
                    upgrade += mas.Texting(gm.damage) + " -> " +  mas.Texting(mas.Plus(gm.damage, new int[] { 1 }));
                }

                break;
            case 1:
                if(gm.gunStage > 0)
                {
                    name = "Улучшить вилку";
                    inf = "Больше нанизываемой плоти";
                    upgrade = mas.Texting(gm.damage) + " -> " + mas.Texting(mas.Plus(gm.damage, new int[] { 1 }));
                }
                else
                {
                    name = "Получить ложку";
                    inf = "Будет вкусно";
                    upgrade = mas.Texting(gm.damage) + " -> " + mas.Texting(mas.Plus(gm.damage, new int[] { 1 }));
                }
                break;
            case 2:
                if(gm.gunStage > 0)
                {
                    name = "Улучшить ложку";
                    inf = "Больше черпаемой плоти";
                    upgrade = mas.Texting(gm.damage) + " -> " + mas.Texting(mas.MultiplyByFloat(gm.damage, 1.5f));
                }
                else
                {
                    name = "Получить лопату";
                    inf = "Плоть не снег, но все же";
                    upgrade = mas.Texting(gm.damage) + " -> " + mas.Texting(mas.MultiplyByFloat(gm.damage, 1.5f));
                }
                break;
            case 3:
                if(gm.gunStage > 0)
                {
                    name = "Улучшить лопату";
                    inf = "Больше зачерпываемой плоти";
                    upgrade = mas.Texting(gm.damage) + " -> " + mas.Texting(mas.MultiplyByFloat(gm.damage, 1.4f));
                }
                else
                {
                    name = "Получить измельчитель";
                    inf = "Береги пальцы";
                    upgrade = mas.Texting(gm.damage) + " -> " + mas.Texting(mas.MultiplyByFloat(gm.damage, 1.4f));
                }
                break;
            case 4:
                if(gm.gunStage > 0)
                {
                    name = "Улучшить измельчитель";
                    inf = "Больше срезаемой плоти";
                    upgrade = mas.Texting(gm.damage) + " -> " + mas.Texting(mas.MultiplyByFloat(gm.damage, 1.3f));
                }
                else
                {
                    name = "Получить огнемет";
                    inf = "С огоньком";
                    upgrade = mas.Texting(gm.damage) + " -> " + mas.Texting(mas.MultiplyByFloat(gm.damage, 1.3f));
                }
                break;
            case 5:
                if(gm.gunStage > 0)
                {
                    name = "Улучшить огнемет";
                    inf = "Больше сжигаемой плоти";
                    upgrade = mas.Texting(gm.damage) + " -> " + mas.Texting(mas.MultiplyByFloat(gm.damage, 1.2f));
                }
                else
                {
                    name = "Улучшить огнемет";
                    inf = "Больше сжигаемой плоти";
                    upgrade = "Mаксимум";
                    Texting(name, inf, upgrade, gm.cost_UpgradeWeapon);
                    costText.text = "";
                    return;
                }
                break;
            // ...
            default:
                return; // оружие закончилось
        }
        Texting(name, inf, upgrade, gm.cost_UpgradeWeapon);
        podsvet();
    }

    [Header("weapon")]
    [SerializeField]private GameObject[] weapon;
    private void PlayerWeapon()
    {
        for (int i = 0; i < weapon.Length; i++)
        {
            if(weapon[i] != null) weapon[i].SetActive(false);
        }

        if(weapon[gm.gunNum] != null) weapon[gm.gunNum].SetActive(true);
    }





    private void podsvet()
    {
        if(mas.Compare(gm.money, gm.cost_UpgradeWeapon) >= 0)
        {
            gameObject.GetComponent<Image>().color = canBuy;
        }
        else gameObject.GetComponent<Image>().color = notCanBuy;
    }
}
