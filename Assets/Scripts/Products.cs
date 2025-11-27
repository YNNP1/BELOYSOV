using System.Collections.Generic;
using UnityEngine;

public class ProductsExample : MonoBehaviour
{
    [SerializeField] private Transform _content;
    [SerializeField] private ProductView _prefab;
    [SerializeField] private DescriptionView _descriptionView;

    private List<Product> _products = new List<Product>();

    private void Awake()
    {
        InitProducts();
        AddProductsToView();
    }

    private void InitProducts()
    {
        Product potato = new Product();
        potato.Name = "Картофель";
        potato.Description = "Свежий картофель, идеален для жарки, варки и запеканки.";
        potato.Icon = Resources.Load<Sprite>("Potato");
        potato.Price = 150;

        Product tomato = new Product();
        tomato.Name = "Помидор";
        tomato.Description = "Сочные и ароматные, подходят для салатов, соусов и свежих закусок.";
        tomato.Icon = Resources.Load<Sprite>("Tomato");
        tomato.Price = 130;

        Product cucumber = new Product();
        cucumber.Name = "Огурец";
        cucumber.Description = "Свежий, хрустящий, слегка сладковатый и водянистый, с едва заметной горчинкой.";
        cucumber.Icon = Resources.Load<Sprite>("Cucumber");
        cucumber.Price = 120;

        Product cabbage = new Product();
        cabbage.Name = "Капуста";
        cabbage.Description = " Является хорошим источником клетчатки.";
        cabbage.Icon = Resources.Load<Sprite>("Cabbage");
        cabbage.Price = 140;

        Product apple = new Product();
        apple.Name = "Яблоки";
        apple.Description = " Сладкие или кисло-сладкие,отличный перекус и ингредиент для десертов";
        apple.Icon = Resources.Load<Sprite>("Apple");
        apple.Price = 120;

        Product banana = new Product();
        banana.Name = "Бананы";
        banana.Description = " Спелые и сладкие, богаты калием – идеальный энергетический перекус.";
        banana.Icon = Resources.Load<Sprite>("Banana");
        banana.Price = 120;

        Product lemon = new Product();
        lemon.Name = "Лимон";
        lemon.Description = " Ароматные цитрусы с кислинкой,подходят для чая, выпечки и соусов.";
        lemon.Icon = Resources.Load<Sprite>("Lemon");
        lemon.Price = 60;

        Product tea = new Product();
        tea.Name = "Чай";
        tea.Description = " Ароматный черный/зеленый чай – бодрящий напиток для любого времени дня";
        tea.Icon = Resources.Load<Sprite>("Tea");
        tea.Price = 300;

        _products.Add(potato);
        _products.Add(tomato);
        _products.Add(cucumber);
        _products.Add(cabbage);
        _products.Add(apple);
        _products.Add(lemon);
        _products.Add(banana);
        _products.Add(tea);
    }

    private void AddProductsToView()
    {
        foreach (Product product in _products)
        {
            ProductView productView = Instantiate(_prefab, _content);
            productView.Set(product, _descriptionView);
        }
    }
}