using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Shop : MonoBehaviour
{

    [System.Serializable]
    class ShopItem
    {
        public Sprite Image;
        public int Price;
        public bool IsPurchased;
    }

    [SerializeField] List<ShopItem> ShopItemsList;
    GameObject ItemTemplate;
    GameObject g;
    [SerializeField] Transform ShopScrollView;
    UnityEngine.UI.Button buyButton;
    [SerializeField] private Text coinText;
    [SerializeField] GameObject notEnoughCoinsPanel;
    [SerializeField] private ScrollRect shopScrollRect; // Scroll View của Shop
    [SerializeField] private float scrollSpeed = 0.1f;  // Tốc độ cuộn

    void Start()
    {
        ItemTemplate = ShopScrollView.GetChild(0).gameObject;
        int len = ShopItemsList.Count;

        for (int i = 0; i < len; i++)
        {
            g = Instantiate(ItemTemplate, ShopScrollView);
            g.transform.GetChild(0).GetComponent<UnityEngine.UI.Image>().sprite = ShopItemsList[i].Image;
            g.transform.GetChild(1).GetChild(0).GetComponent<Text>().text = ShopItemsList[i].Price.ToString();

            UnityEngine.UI.Button itemButton = g.transform.GetChild(2).GetComponent<UnityEngine.UI.Button>();
            itemButton.interactable = !ShopItemsList[i].IsPurchased;
            itemButton.AddEventListener(i, OnShopItemBtnClicked); // Đảm bảo từng Button có sự kiện riêng
        }

        Destroy(ItemTemplate);
        SetCoinUI();
    }

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel"); // Lấy giá trị cuộn chuột
        if (Mathf.Abs(scroll) > 0.01f)
        {
            shopScrollRect.verticalNormalizedPosition += scroll * scrollSpeed;
            shopScrollRect.verticalNormalizedPosition = Mathf.Clamp01(shopScrollRect.verticalNormalizedPosition); // Giữ trong phạm vi 0-1
        }
    }



    void OnShopItemBtnClicked(int itemIndex)
    {
        // Debug.Log(itemIndex);
        if (Game.Instance.HasEnoughCoins(ShopItemsList[itemIndex].Price))
        {
            Game.Instance.UseCoins(ShopItemsList[itemIndex].Price);
            ShopItemsList[itemIndex].IsPurchased = true;
            buyButton = ShopScrollView.GetChild(itemIndex).GetChild(2).GetComponent<UnityEngine.UI.Button>();
            buyButton.interactable = false;
            buyButton.transform.GetChild(0).GetComponent<Text>().text = "PURCHASED";

            SetCoinUI();
        }
        else
        {
            StartCoroutine(ShowAndBlinkPanel(notEnoughCoinsPanel));
        }

    }

    private IEnumerator ShowAndBlinkPanel(GameObject panel)
    {
        panel.SetActive(true);

        float elapsedTime = 0f;
        float blinkInterval = 0.3f; // Tốc độ nhấp nháy

        while (elapsedTime < 2f) // Nhấp nháy trong 2 giây
        {
            panel.SetActive(!panel.activeSelf); // Đổi trạng thái hiển thị
            yield return new WaitForSeconds(blinkInterval);
            elapsedTime += blinkInterval;
        }

        panel.SetActive(false); // Tắt panel sau 2s
    }


    void SetCoinUI()
    {
        coinText.text = Game.Instance.totalCoins.ToString();
    }
}