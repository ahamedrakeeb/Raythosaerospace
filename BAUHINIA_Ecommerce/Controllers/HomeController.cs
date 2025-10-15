using BAUHINIA_Ecommerce.Models;
using Ecommerce.IBL;
using Ecommerce.Model;
using Ecommerce.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Build.Evaluation;
using Microsoft.CodeAnalysis;
using Microsoft.Extensions.Caching.Memory;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace BAUHINIA_Ecommerce.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private List<ShoppingCartVM> listOfShoppingCartModels;
        IMemoryCache memoryCache;
        private readonly IProductRepository iProductRepository;
        private readonly ICategoryRepository iCategoryRepository;
        public HomeController(ILogger<HomeController> logger, IMemoryCache memoryCache, IProductRepository iProductRepository, ICategoryRepository iCategoryRepository)
        {
            _logger = logger;
            listOfShoppingCartModels = new List<ShoppingCartVM>();
            this.memoryCache = memoryCache;
            this.iProductRepository = iProductRepository;
            this.iCategoryRepository = iCategoryRepository;
        }

        public IActionResult Index()
        {
            var products = iProductRepository.GetProductTop(4);

            return View(products);
        }
        public async Task<IActionResult> Shop()
        {
            //IEnumerable<CategoryM> categories = iCategoryRepository.GetAllCategories();
            //ViewBag.Categories = categories;

            var products = await iProductRepository.GetAllProducts();

            return View(products);

        }
        public async Task<IActionResult> Product(int? id)
        {
            var Prdoduct = await iProductRepository.GetProductByProductId(id);

            return View(Prdoduct);
        }

        // Customize Cart Product Page -----------------------
        public async Task<IActionResult> CustomizeCartItem(Guid? id)
        {

            listOfShoppingCartModels = memoryCache.Get("CartItem") as List<ShoppingCartVM>;

            ShoppingCartVM? shoppingcart = listOfShoppingCartModels.Where(i => i.ID.ToString() == id.ToString()).FirstOrDefault();

            if(shoppingcart == null)
            {
                RedirectToAction("Login", "Customer");
            }

            Console.WriteLine("Received Id " + id);

            Console.WriteLine("Total items in Cart "+ listOfShoppingCartModels.Count);

            Console.WriteLine(shoppingcart.ToString());

     

            var Product = await iProductRepository.GetProductByProductId(shoppingcart.ProductId);

            ProductVM ProductForVM = new ProductVM();
            
            ProductForVM.ProductId = Product.ProductId; 
            ProductForVM.ProductName = Product.ProductName;
            ProductForVM.ProductDescription = Product.ProductDescription;
            ProductForVM.ProductPrice = Product.ProductPrice;
            ProductForVM.ProductPicUrl = Product.ProductPicUrl;
            ProductForVM.Quantity = Product.Quantity;
            ProductForVM.ProductCode = Product.ProductCode;


    
            var viewModel = new ProductAndCartViewModel
            {
                Product = ProductForVM,
                ShoppingCartItem = shoppingcart
            };

            return View(viewModel);
        }

        [HttpPost]
        public JsonResult ShopAddCart(string ProductId, string Count)
        {
            ShoppingCartVM shoppingCartModel = new ShoppingCartVM();

            ProductM objProduct = iProductRepository.GetSingleProductByProductId(ProductId);

            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("CartCounter")))
            {
                //var cartItem = memoryCache.Get("CartItem");
                listOfShoppingCartModels = memoryCache.Get("CartItem") as List<ShoppingCartVM>;

            }


            //if (listOfShoppingCartModels.Any(model => model.ProductId.ToString() == ProductId))
            //{
            //    shoppingCartModel = listOfShoppingCartModels.Single(model => model.ProductId.ToString() == ProductId);
            //    shoppingCartModel.Quantity = shoppingCartModel.Quantity + 1;
            //    shoppingCartModel.Total = shoppingCartModel.Quantity * shoppingCartModel.UnitPrice;


            //}
            //else
            //{
            //    shoppingCartModel.ProductId = Convert.ToInt32(ProductId);
            //    shoppingCartModel.ImagePath = objProduct.ProductPicUrl;
            //    shoppingCartModel.ProductName = objProduct.ProductName;
            //    shoppingCartModel.Quantity = 1;
            //    shoppingCartModel.UnitPrice = objProduct.ProductPrice;
            //    shoppingCartModel.Total = objProduct.ProductPrice;

            //    listOfShoppingCartModels.Add(shoppingCartModel);

            //}


            shoppingCartModel.ProductId = Convert.ToInt32(ProductId);
            shoppingCartModel.ImagePath = objProduct.ProductPicUrl;
            shoppingCartModel.ProductName = objProduct.ProductName;
            shoppingCartModel.Quantity = 1;
            shoppingCartModel.UnitPrice = objProduct.ProductPrice;
            shoppingCartModel.Total = objProduct.ProductPrice;

            listOfShoppingCartModels.Add(shoppingCartModel);


            HttpContext.Session.SetString("CartCounter", listOfShoppingCartModels.Count.ToString());
            memoryCache.Set("CartItem", listOfShoppingCartModels);

            string count_ = listOfShoppingCartModels.Count.ToString();

            ShoppingCart();


            var result = new { ProductId = ProductId, Count = count_ };


            return Json(result);
        }

        [HttpPost]
        public JsonResult RemoveFromCart(string CartItemID, string Count)
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("CartCounter")))
            {
                //var cartItem = memoryCache.Get("CartItem");
                listOfShoppingCartModels = memoryCache.Get("CartItem") as List<ShoppingCartVM>;

            }

            listOfShoppingCartModels.RemoveAll(item => item.ID.ToString() == CartItemID.ToString());

            HttpContext.Session.SetString("CartCounter", listOfShoppingCartModels.Count.ToString());
            memoryCache.Set("CartItem", listOfShoppingCartModels);

            string count_ = listOfShoppingCartModels.Count.ToString();
            decimal total = listOfShoppingCartModels.Select(s=> s.UnitPrice).Sum();
            decimal addonTotal = listOfShoppingCartModels.Select(s => s.addonsTotal).Sum();

            var result = new { Count = count_, subtotal = total + addonTotal };


            return Json(result);

        }


        //Controller for Update Proct in the cary
        [HttpPost]
        public JsonResult UpdateProductInCart(IFormCollection formCollection)
        {
            string cartItemId = formCollection["CartItemId"];
            string productId = formCollection["ProductId"];
            int pQuantity = int.Parse(formCollection["P_quantity"]);
         
            string jsonString = formCollection["selectedAddons"];


            listOfShoppingCartModels = memoryCache.Get("CartItem") as List<ShoppingCartVM>;

            ShoppingCartVM? shoppingcart = listOfShoppingCartModels.Where(i => i.ID.ToString() == cartItemId).FirstOrDefault();

            string message;

            if (shoppingcart != null)
            {
                message = "Success";

                // change product quantity

                shoppingcart.Quantity = pQuantity;

                // Prepare Addons data ---------

                //clear addons and update with new data
                shoppingcart.addOns.Clear();

            
                if (!string.IsNullOrEmpty(jsonString))
                {
           
                    var selectedValuesArray = JsonConvert.DeserializeObject<List<SelectedAddonsClass>>(jsonString);

                    foreach (var item in selectedValuesArray)
                    {
                        
                        AddonOptions addonOptions = new AddonOptions();

                        Addon addon = null;

                        String subtext = "";

                        if (item.Id == "paint-addon")
                        {
                            Console.WriteLine("Selected Paint Addon");
                             addon = AddonOptions.GetPaintOptions().Find(option => option.Code == item.Value);
                            subtext = "Custom Paint";
                        
                        }
                        else if (item.Id == "seat-brand-addon")
                        {
                            Console.WriteLine("Selected Seat Brand Addon");
                             addon = AddonOptions.GetSeatBrandOptions().Find(option => option.Code == item.Value);
                            subtext = "Seating Brand";
                      
                        }
                        else if (item.Id == "seat-config-addon")
                        {
                            Console.WriteLine("Selected Seat Config Addon");
                             addon = AddonOptions.GetSeatConfigOptions().Find(option => option.Code == item.Value);
                            subtext = "Seating Configuration";
                         
                        }
                        else if (item.Id == "interior-design-addon")
                        {
                            Console.WriteLine("Selected Interior Design Addon");
                             addon = AddonOptions.GetInteriorDesignOptions().Find(option => option.Code == item.Value);
                            subtext = "Interior Design";

                        }
                        else
                        {
                            Console.WriteLine("Invalid addon selection");
                        }


                        if (addon != null)
                        {
                            AddOnVM addOnVM = new AddOnVM();
                            addOnVM.Name = addon.Name;
                            addOnVM.SubText = subtext;
                            addOnVM.Quentity = 1;
                            addOnVM.Price = addon.Price;
                            addOnVM.Code = addon.Code;
                            addOnVM.ItemID = item.Id;

                            shoppingcart.addOns.Add(addOnVM);
                        }
                        else Console.WriteLine("Addon Could Not be Found");


                    }

      
                }


                decimal totalToAdd = 0;
                foreach(AddOnVM ad in shoppingcart.addOns)
                {
                    totalToAdd += ad.Price * ad.Quentity;
                }

                shoppingcart.addonsTotal = totalToAdd;

                memoryCache.Set("CartItem", listOfShoppingCartModels);
            }
            else
            {
                 message = "Failiure";
              
            }

            return Json(new { productId, message });
        }


        public IActionResult CustomerViewComponent()
        {
            return ViewComponent("Customer");
        }

        public void GetShoppingCarts()
        {
            if (!string.IsNullOrEmpty(HttpContext.Session.GetString("CartCounter")))
            {
                listOfShoppingCartModels = memoryCache.Get("CartItem") as List<ShoppingCartVM>;

            }

            ViewBag.shoppingCarts = listOfShoppingCartModels;
        }
        public async Task<IActionResult> ShoppingCart()
        {

            GetShoppingCarts();

            return View();
        }
        [HttpPost]
        public JsonResult ManageProductCartQty(string ProductId, int Qty)
        {
            listOfShoppingCartModels = memoryCache.Get("CartItem") as List<ShoppingCartVM>;

            ShoppingCartVM? shoppingcart = listOfShoppingCartModels.Where(i => i.ProductId.ToString() == ProductId).FirstOrDefault();

            if (shoppingcart != null)
            {
                shoppingcart.Quantity = Qty;

                memoryCache.Set("CartItem", listOfShoppingCartModels);
            }

            return Json(new { ProductId, Qty });
        }
        public async Task<IActionResult> Checkout()
        {

            CustomerM customer = memoryCache.Get("LoggedCustomer") as CustomerM;

            if (customer == null || customer.CustomerId == 0)
            {
                return RedirectToAction("Login", "Customer");
            }
            else
            {
                GetShoppingCarts();
                return View(customer);
            }
            //return View();
        }
        public IActionResult About()
        {
            return View();
        }
        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }


}