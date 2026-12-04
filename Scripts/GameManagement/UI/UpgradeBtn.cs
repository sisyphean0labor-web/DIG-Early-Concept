using UnityEngine;
using UnityEngine.UI;

public class UpgradeBtn : MonoBehaviour
{
    [Header("Usings")]
    [SerializeField] private GameManager gm;
    [SerializeField] private Massives mas;

    [Header("UI")]
    [SerializeField] private Text infText;
    [SerializeField] private Text costText;
    [SerializeField] private Text upgradeText;




    public void _UpgradeDamageScale()
    {
        gm.damageScale++;
        gm.cost_UpgradeDamageScale = mas.MultiplyByFloat(gm.cost_UpgradeDamageScale, 1.5f);
    }



    private void Texting(string inf, int[] cost, string upgrade)
    {
        upgradeText.text = upgrade;
        infText.text = inf;
        costText.text = mas.Texting(cost, "#");
    }
}
