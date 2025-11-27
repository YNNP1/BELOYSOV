using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;

public class PurchaseButton : MonoBehaviour
{
    [SerializeField] private Button _purchaseButton;
    [SerializeField] private TMP_Text _purchaseText;
    [SerializeField] private Cart _cart;

    [Header("UI Messages")]
    [SerializeField] private GameObject _purchaseMessagePanel;
    [SerializeField] private TMP_Text _purchaseMessageText;
    [SerializeField] private float _messageDisplayTime = 3f;

    [Header("Cart UI")]
    [SerializeField] private Transform _cartContent; // Родительский объект для элементов корзины

    private void Start()
    {
        // Находим компоненты, если они не назначены в инспекторе
        if (_purchaseButton == null)
            _purchaseButton = GetComponent<Button>();

        if (_purchaseText == null)
            _purchaseText = GetComponentInChildren<TMP_Text>();

        if (_cart == null)
            _cart = FindObjectOfType<Cart>();

        // Находим контент корзины если не назначен
        if (_cartContent == null)
            _cartContent = GameObject.Find("Content")?.transform;

        // Создаем панель сообщения, если она не назначена
        if (_purchaseMessagePanel == null)
            CreateMessagePanel();

        // Добавляем обработчик клика
        _purchaseButton.onClick.AddListener(OnPurchaseClick);

        // Обновляем текст кнопки при старте
        UpdatePurchaseText();
    }

    private void OnPurchaseClick()
    {
        if (_cart == null)
        {
            Debug.LogError("Cart reference is missing!");
            return;
        }

        // Получаем общую сумму корзины
        int totalAmount = _cart.Sum();

        if (totalAmount > 0)
        {
            // Оформляем заказ
            ProcessPurchase(totalAmount);

            // Очищаем корзину и UI
            ClearCartAndUI();

            // Обновляем текст кнопки
            UpdatePurchaseText();

            // Показываем сообщение об успешном оформлении
            ShowPurchaseMessage($"Заказ оформлен! Сумма: {totalAmount} руб.");
        }
        else
        {
            ShowPurchaseMessage("Корзина пуста! Добавьте товары перед оформлением.", true);
        }
    }

    private void ProcessPurchase(int totalAmount)
    {
        // Здесь должна быть логика обработки покупки:
        // - Отправка данных на сервер
        // - Сохранение в базе данных
        // - Интеграция с платежной системой

        Debug.Log($"Обработка заказа на сумму: {totalAmount}");
    }

    // Метод для полной очистки корзины и UI
    private void ClearCartAndUI()
    {
        // Очищаем данные корзины
        _cart.ClearCart();

        // Очищаем UI корзины
        ClearCartUI();

        // Обновляем отображение во всех связанных компонентах
        UpdateAllCartDisplays();
    }

    // Очистка визуальных элементов корзины
    private void ClearCartUI()
    {
        if (_cartContent != null)
        {
            // Удаляем все дочерние объекты (элементы корзины)
            foreach (Transform child in _cartContent)
            {
                Destroy(child.gameObject);
            }
            Debug.Log("UI корзины очищен");
        }
        else
        {
            Debug.LogWarning("Cart Content не найден для очистки UI");
        }
    }

    // Обновление всех отображений корзины
    private void UpdateAllCartDisplays()
    {
        // Обновляем текст кнопки оформления
        UpdatePurchaseText();

        // Ищем и обновляем все связанные компоненты
        ProductCartView[] cartViews = FindObjectsOfType<ProductCartView>();
        foreach (var cartView in cartViews)
        {
            Destroy(cartView.gameObject);
        }
        // Обновляем DescriptionView если он активен
        DescriptionView descriptionView = FindObjectOfType<DescriptionView>();
        if (descriptionView != null)
        {
            // Закрываем описание товара
            descriptionView.gameObject.SetActive(false);
        }

        Debug.Log("Все отображения корзины обновлены");
    }

    public void UpdatePurchaseText()
    {
        if (_purchaseText != null && _cart != null)
        {
            int totalAmount = _cart.Sum();
            _purchaseText.text = totalAmount > 0 ?
                $"Оформить ({totalAmount} руб.)" :
                "Оформить (0 руб.)";
        }
    }

    // Метод для показа сообщения
    private void ShowPurchaseMessage(string message, bool isError = false)
    {
        if (_purchaseMessagePanel != null && _purchaseMessageText != null)
        {
            _purchaseMessageText.text = message;

            // Меняем цвет текста в зависимости от типа сообщения
            _purchaseMessageText.color = isError ? Color.red : Color.green;

            _purchaseMessagePanel.SetActive(true);

            // Автоматически скрываем сообщение через заданное время
            StartCoroutine(HideMessageAfterDelay(_messageDisplayTime));
        }
        else
        {
            Debug.Log(message);
        }
    }

    private IEnumerator HideMessageAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        HidePurchaseMessage();
    }

    private void HidePurchaseMessage()
    {
        if (_purchaseMessagePanel != null)
        {
            _purchaseMessagePanel.SetActive(false);
        }
    }

    // Создание панели сообщения
    private void CreateMessagePanel()
    {
        GameObject existingPanel = GameObject.Find("PurchaseMessagePanel");
        if (existingPanel != null)
        {
            _purchaseMessagePanel = existingPanel;
            _purchaseMessageText = existingPanel.GetComponentInChildren<TMP_Text>();
            return;
        }

        Canvas canvas = FindObjectOfType<Canvas>();
        if (canvas == null) return;

        _purchaseMessagePanel = new GameObject("PurchaseMessagePanel");
        _purchaseMessagePanel.transform.SetParent(canvas.transform);

        RectTransform rectTransform = _purchaseMessagePanel.AddComponent<RectTransform>();
        rectTransform.anchorMin = new Vector2(0.5f, 0.7f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.7f);
        rectTransform.pivot = new Vector2(0.5f, 0.5f);
        rectTransform.sizeDelta = new Vector2(400, 100);
        rectTransform.anchoredPosition = Vector2.zero;

        Image background = _purchaseMessagePanel.AddComponent<Image>();
        background.color = new Color(0, 0, 0, 0.8f);

        GameObject textObject = new GameObject("MessageText");
        textObject.transform.SetParent(_purchaseMessagePanel.transform);

        RectTransform textRect = textObject.AddComponent<RectTransform>();
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.sizeDelta = Vector2.zero;
        textRect.anchoredPosition = Vector2.zero;

        _purchaseMessageText = textObject.AddComponent<TextMeshProUGUI>();
        _purchaseMessageText.text = "Заказ оформлен!";
        _purchaseMessageText.color = Color.green;
        _purchaseMessageText.fontSize = 24;
        _purchaseMessageText.alignment = TextAlignmentOptions.Center;
        _purchaseMessageText.verticalAlignment = VerticalAlignmentOptions.Middle;

        _purchaseMessagePanel.SetActive(false);
    }

    // Метод для обновления текста из других скриптов
    public void RefreshPurchaseButton()
    {
        UpdatePurchaseText();
    }
}