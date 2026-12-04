using UnityEngine;
using UnityEngine.UI;

public class UpgradeStorage : MonoBehaviour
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


    public void _UpgradeStorage()
    {
        if(gm.strNum >= 5 && gm.strStage <= 0) return;


        int[] after = mas.Minus(gm.money, gm.cost_UpgradeStorage);
        if (after != null)
        {
            gm.money = after;
            gm.NotifyMoneyChanged();
 
            NewStorage();

            PlayerWeapon();

            s_p.PlaySound(buy);
        }
        else
        {
            // "Недостаточно средств"
            s_p.PlaySound(notBuy);
        }
    }








    private void NewStorage()
    {
        int[] stagesPerWeapon = { 5, 10, 10, 15, 20, 30 };//карман. подол. сумка. ведро. рюкзак. сверххранилище.

        if (gm.strStage <= 0)
        {
            gm.strNum++;
            gm.strStage = stagesPerWeapon[gm.strNum];
        }

        // Сначала эффект текущего оружия
        switch (gm.strNum)
        {
            case 0:
                gm.maxStorage = mas.Plus(gm.maxStorage, new int[] { 1 });//карман
                gm.cost_UpgradeStorage = mas.Plus(gm.cost_UpgradeStorage, new int[] { 5 });
                break;
            case 1:
                gm.maxStorage = mas.Plus(gm.maxStorage, new int[] { 2 });//подол
                gm.cost_UpgradeStorage = mas.MultiplyByFloat(gm.cost_UpgradeStorage, 1.15f);
                break;
            case 2:
                gm.maxStorage = mas.MultiplyByFloat(gm.maxStorage, 1.5f);//сумка
                gm.cost_UpgradeStorage = mas.MultiplyByFloat(gm.cost_UpgradeStorage, 1.28f);
                break;
            case 3:
                gm.maxStorage = mas.MultiplyByFloat(gm.maxStorage, 1.7f);//ведро
                gm.cost_UpgradeStorage = mas.MultiplyByFloat(gm.cost_UpgradeStorage, 1.8f);
                break;
            case 4:
                gm.maxStorage = mas.MultiplyByFloat(gm.maxStorage, 1.9f);//рюкзак
                gm.cost_UpgradeStorage = mas.MultiplyByFloat(gm.cost_UpgradeStorage, 2.3f);
                break;
            case 5:
                gm.maxStorage = mas.MultiplyByFloat(gm.maxStorage, 1.5f);//сверххранилище
                gm.cost_UpgradeStorage = mas.MultiplyByFloat(gm.cost_UpgradeStorage, 3.5f);
                break;
            // ...
            default:
                return; // оружие закончилось
        }

        // Потом счётчик
        gm.strStage--;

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
        string upgrade = "хранилище   ";
        switch (gm.strNum)
        {
            case 0:
                if(gm.strStage > 0)
                {
                    name = "Широкий карман";
                    inf = "Больше места в карманах";
                    upgrade += mas.Texting(gm.maxStorage) + " ->  " + mas.Texting(mas.Plus(gm.maxStorage, new int[] { 1 }));
                }
                else
                {
                    name = "Носить в подоле";
                    inf = "Завернуть накопанное в края тюремной робы";
                    upgrade += mas.Texting(gm.maxStorage) + " -> " +  mas.Texting(mas.Plus(gm.maxStorage, new int[] { 1 }));
                }
                break;
            case 1:
                if(gm.strStage > 0)
                {
                    name = "Широкий подол";
                    inf = "Больше места в подоле";
                    upgrade += mas.Texting(gm.maxStorage) + " ->  " + mas.Texting(mas.Plus(gm.maxStorage, new int[] { 2 }));
                }
                else
                {
                    name = "Получить сумку";
                    inf = "Распаковку лучше не устраивать";
                    upgrade += mas.Texting(gm.maxStorage) + " -> " +  mas.Texting(mas.Plus(gm.maxStorage, new int[] { 2 }));
                }
                break;
            case 2:
                if(gm.strStage > 0)
                {
                    name = "Глубокая сумка";
                    inf = "Больше места в сумке";
                    upgrade += mas.Texting(gm.maxStorage) + " ->  " + mas.Texting(mas.MultiplyByFloat(gm.maxStorage, 1.5f));
                }
                else
                {
                    name = "Получить ведро";
                    inf = "Коромысла не жди";
                    upgrade += mas.Texting(gm.maxStorage) + " -> " +  mas.Texting(mas.MultiplyByFloat(gm.maxStorage, 1.5f));
                }
                break;
            case 3:
                if(gm.strStage > 0)
                {
                    name = "Глубокое ведро";
                    inf = "Больше места в ведре";
                    upgrade += mas.Texting(gm.maxStorage) + " ->  " + mas.Texting(mas.MultiplyByFloat(gm.maxStorage, 1.7f));
                }
                else
                {
                    name = "Получить рюкзак";
                    inf = "Явно не для походов";
                    upgrade += mas.Texting(gm.maxStorage) + " -> " +  mas.Texting(mas.MultiplyByFloat(gm.maxStorage, 1.7f));
                }
                break;
            case 4:
                if(gm.strStage > 0)
                {
                    name = "Глубокий рюкзак";
                    inf = "Больше места в рюкзаке";
                    upgrade += mas.Texting(gm.maxStorage) + " ->  " + mas.Texting(mas.MultiplyByFloat(gm.maxStorage, 1.9f));
                }
                else
                {
                    name = "Получить карманную вселенную";
                    inf = "Поместится все";
                    upgrade += mas.Texting(gm.maxStorage) + " -> " +  mas.Texting(mas.MultiplyByFloat(gm.maxStorage, 1.9f));
                }
                break;
            case 5:
                if(gm.strStage > 0)
                {
                    name = "Бездонная вселенная";
                    inf = "Значительно больше места";
                    upgrade += mas.Texting(gm.maxStorage) + " ->  " + mas.Texting(mas.MultiplyByFloat(gm.maxStorage, 1.5f));
                }
                else
                {
                    name = "Бездонная вселенная";
                    inf = "Значительно больше места";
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
        Texting(name, inf, upgrade, gm.cost_UpgradeStorage);
        podsvet();
    }

    [Header("weapon")]
    [SerializeField]private GameObject[] storage;
    private void PlayerWeapon()
    {
        for (int i = 0; i < storage.Length; i++)
        {
            if(storage[i] != null) storage[i].SetActive(false);
        }

        if(storage[gm.strNum] != null) storage[gm.strNum].SetActive(true);
    }





    private void podsvet()
    {
        if(mas.Compare(gm.money, gm.cost_UpgradeStorage) >= 0)
        {
            gameObject.GetComponent<Image>().color = canBuy;
        }
        else gameObject.GetComponent<Image>().color = notCanBuy;
    }
}
