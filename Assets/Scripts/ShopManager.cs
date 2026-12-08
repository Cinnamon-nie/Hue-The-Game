using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject mainMenuPanel;
    public GameObject shopPage1;
    public GameObject shopPage2;
    public Button shopNextBtn;
    public Button shopBackBtn;
    public TextMeshProUGUI prismsBalanceText;
    public RectTransform prismIcon;

    private int currentPage = 1;

    public void openShop()
    {
        if(mainMenuPanel != null) mainMenuPanel.SetActive(false);
        gameObject.SetActive(true);
    }

    void OnEnable()
    {
        EconomyManager.initDefaultIfNeeded();
        showPage(1);
        refreshUI();        
    }

    public void onNextPage()
    {
        if(currentPage == 1) showPage(2);
    }

    public void onPrevPage()
    {
        if(currentPage == 2) showPage(1);
        else
        {
            gameObject.SetActive(false);
            if(mainMenuPanel != null) mainMenuPanel.SetActive(true);
        }
    }

    private void showPage(int page)
    {
        currentPage = page;
        if(shopPage1 != null) shopPage1.SetActive(page == 1);
        if(shopPage2 != null) shopPage2.SetActive(page == 2);
        if(shopNextBtn != null) shopNextBtn.gameObject.SetActive(page == 1);
    }

    public void buyUndoPack(int packIndex)
    {
        int amount = packIndex == 1 ? 1 : (packIndex == 2 ? 3 : 5);
        int price = packIndex == 1 ? 50 : (packIndex == 2 ? 135 : 210);

        if (EconomyManager.spendPrism(price))
        {
            EconomyManager.addUndo(amount);
            if (AudioManager.Instance != null) AudioManager.Instance.playPurchaseSuccess();
            refreshUI();
            popPrismUI();
        }
        else
        {
            Debug.Log("not enough prisms!");
            showPage(2);
        }
    }

    public void buyStepsPack(int packIndex)
    {
        int amount = packIndex == 1 ? 1 : (packIndex == 2 ? 3 : 5);
        int price = packIndex == 1 ? 50 : (packIndex == 2 ? 135 : 210);

        if (EconomyManager.spendPrism(price))
        {
            EconomyManager.addStepsBooster(amount);
            if (AudioManager.Instance != null) AudioManager.Instance.playPurchaseSuccess();
            refreshUI();
            popPrismUI();
        }
        else
        {
            Debug.Log("not enough prisms!");
            showPage(2);
        }
    }

    public void buyPrismPack(int packIndex)
    {
        int reward = packIndex == 1 ? 150 : (packIndex == 2 ? 450 : 1000);
        EconomyManager.addPrism(reward);
        if (AudioManager.Instance != null) AudioManager.Instance.playPurchaseSuccess();
        refreshUI();
        popPrismUI();
    }

    public void refreshUI()
    {
        if(prismsBalanceText != null) prismsBalanceText.text = EconomyManager.getPrism().ToString();
    }

    public void popPrismUI()
    {
        if(prismIcon == null) return;
        StopAllCoroutines();
        StartCoroutine(popScaleAnim(prismIcon));
    }

    private IEnumerator popScaleAnim(RectTransform target)
    {   
        target.localScale = Vector3.one * 1.25f;
        yield return new WaitForSecondsRealtime(0.12f);
        target.localScale = Vector3.one;
    }
}