using Microsoft.AspNet.Identity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Linq.Dynamic.Core;
using WebApplication3.Models.Domain.Dto;
using WebApplication3.Models.SellerModels;
using WebApplication3.Models.UserModel;

namespace WebApplication3.Controllers
{
    [Authorize(Roles ="user")]
   
    public class DashboardController : Controller
    {
        private readonly SellerContext _context;
        private readonly DatabaseContext _dbContext;
        private readonly SqlHelper _sqlhelper;
        private readonly SqlHelperSeller _sqlhelperseller;
        public DashboardController(SellerContext context, DatabaseContext dbcontext,SqlHelper sqlhelper,SqlHelperSeller sqlhelperseller)
        {
            this._context = context;
            this._dbContext = dbcontext;
          
            this._sqlhelper= sqlhelper;
            this._sqlhelperseller= sqlhelperseller;
        }
     
        public IActionResult Display()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            var cartItems = (from cart in _context.CartsItems
                             join product in _context.ProductMasterData
                             on cart.ProductId equals product.ProductId.ToString()
                             where cart.UserId == userId
                             select new
                             {
                                 cart.CartId,
                                 cart.ProductId,
                                 product.ProductName,
                                 product.Price,
                                 product.picture
                             }).ToList();



            ViewBag.CartItems = cartItems;

            return View();
        }
        [HttpPost]
        public IActionResult productmania()
        {
            var draw = Request.Query["draw"].FirstOrDefault();
            var start = Request.Query["start"].FirstOrDefault();
            var length = Request.Query["length"].FirstOrDefault();
            var sortColumnIndex = Request.Query["order[0][column]"];
            var sortColumn = Request.Query[$"columns[{sortColumnIndex}][data]"];
            var sortDirection = Request.Query["order[0][dir]"].FirstOrDefault();
            var searchValue = Request.Query["search[value]"].FirstOrDefault();

            int pageSize = length != null ? Convert.ToInt32(length) : 10;
            int skip = start != null ? Convert.ToInt32(start) : 0;

            // Removed user-specific filter to get all products
            var productQuery = _context.ProductMasterData.AsQueryable();

            if (!string.IsNullOrEmpty(searchValue))
            {
                productQuery = productQuery.Where(p =>
                    p.ProductName.Contains(searchValue) ||
                    p.Description.Contains(searchValue) ||
                    p.Category.Contains(searchValue) ||
                    p.Brand.Contains(searchValue)
                );
            }

            int recordsTotal = productQuery.Count();

            if (!string.IsNullOrEmpty(sortColumn) && !string.IsNullOrEmpty(sortDirection))
            {
                try
                {
                    productQuery = productQuery.OrderBy($"{sortColumn} {sortDirection}");
                }
                catch
                {
                    productQuery = productQuery.OrderBy(p => p.CreatedAt);
                }
            }
            else
            {
                productQuery = productQuery.OrderBy(p => p.CreatedAt);
            }

            var data = productQuery.Skip(skip).Take(pageSize).ToList();

            return Json(new
            {
                draw = draw,
                recordsFiltered = recordsTotal,
                recordsTotal = recordsTotal,
                data = data.Select(p => new {
                    p.ProductId,
                    p.ProductName,
                    p.Description,
                    p.Category,
                    p.Brand,
                    Price = p.Price.ToString("F2"),
                    p.QuantityAvailable,
                    IsActive = p.IsActive ? "Active" : "Inactive",
                    p.CreatedAt,
                    UpdatedAt = p.UpdatedAt?.ToString("dd-MM-yyyy") ?? "-",
                    Picture = p.picture
                })
            });
        }
        public IActionResult ProductInfodata(int Productid)
        {
            var userId= _context.ProductMasterData.Where(p => p.ProductId == Productid).Select(p => p.UserId).FirstOrDefault();
            var users = _dbContext.Users.Select(u => new { u.Id, u.name, u.Email }).Where(u=>u.Id==userId).ToList();
            ViewBag.username = users[0].name;
            

            var data = _context.ProductMasterData
                .Where(p => p.ProductId == Productid)
                .Select(p => new
                {
                    p.ProductId,
                    p.ProductName,
                    p.Description,
                    p.Category,
                    p.Brand,
                    Price = p.Price.ToString("F2"),
                    p.QuantityAvailable,
                    IsActive = p.IsActive ? "Active" : "Inactive",
                    p.CreatedAt,
                    p.UpdatedAt,
                    Picture = p.picture
                }).FirstOrDefault();

            if (data == null)
            {
                return NotFound();
            }

            ViewBag.ProductData = data;
            return View("productInfo");
        }

        public IActionResult productInfo()
        {
            return View();
        }

        public IActionResult AddDataShopingCart(int productId)
        {
            var product = _context.ProductMasterData.FirstOrDefault(p => p.ProductId == productId);
            if (product == null)
            {
                return NotFound("Product not found.");
            }

            var cartsItems = new cartsitems
            {
                cartid = Guid.NewGuid().ToString(),
                ProductId= productId.ToString(),
                UserId = User.Identity.GetUserId() // Ensure your Identity setup provides User ID
            };

            _context.Set<cartsitems>().Add(cartsItems);
            _context.SaveChanges();

            return RedirectToAction("Display");
        }
        [HttpPost]
        public IActionResult DeleteCart(string cartId)
        {
            var cartItem = _context.CartsItems.FirstOrDefault(c => c.CartId == cartId);
            if (cartItem != null)
            {
                _context.CartsItems.Remove(cartItem);
                _context.SaveChanges();
            }

            // Redirect back to Display action
            return RedirectToAction("Display", "Dashboard");
        }


        public IActionResult UserCart()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (string.IsNullOrEmpty(userId))
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> billinginfo(BillingInfo bill)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login", "Account");

            // Step 1: Save Billing Info
            bill.infoid = Guid.NewGuid().ToString();
            bill.UserId = userId;
            _context.BillingInfo.Add(bill);

            // Step 2: Fetch Cart Items
            var cartItems = await _context.CartsItems
                .Where(c => c.UserId == userId)
                .ToListAsync();

            if (!cartItems.Any())
            {
                TempData["Error"] = "Cart is empty. Cannot place order.";
                return RedirectToAction("UserCart");
            }

            // Step 3: Group products and create ProductItem list
            var orderId = Guid.NewGuid().ToString();

            var productItems = cartItems
                .GroupBy(c => c.ProductId)
                .Select(g => new ProductItem
                {
                    ProductId = g.Key,
                    Count = g.Count(),         // Number of times the same product appears
                    OrderId = orderId,
                    shippingstatus="delivered",
                    Order = new OrderDetail
                    {
                        OrderId = orderId,
                        UserId = userId,
                        PaymentStatus = "Pending" // Initial status before payment
                    }
                   
                })
                .ToList();

            // Step 4: Create order
            var order = new OrderDetail
            {
                OrderId = orderId,
                UserId = userId,
                PaymentStatus = "Done",
                Products = productItems
            };
           
            // Step 5: Save order and product items
            _context.OrderDetails.Add(order);
            _context.ProductItems.AddRange(productItems);

            // Step 6: Clear user's cart
            _context.CartsItems.RemoveRange(cartItems);

            // Step 7: Commit to database
            await _context.SaveChangesAsync();
            ViewBag.OrderId = orderId;
            TempData["Success"] = "Billing & Order Saved Successfully!";
            return RedirectToAction("Display");
        }

        public IActionResult profile()
        {
            // Get the user ID (assuming you already have it)
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;

            var result = _context.Set<profiledetail>()
      .FromSqlRaw(@"
        SELECT 
            od.OrderId,
            pi.ProductId,
            pi.Count,
            pi.shippingstatus,
            pm.ProductName,
            pm.Picture
        FROM 
            dbo.OrderDetails od
        JOIN 
            ProductItems pi ON od.OrderId = pi.OrderId
        JOIN 
            ProductMasterData pm ON pi.ProductId = pm.ProductId
        WHERE 
            od.UserId = {0}", userId)
      .ToList();



            return View(result);


        }
        public IActionResult Help()
        {
            return View();
        }
        [HttpPost]

        public IActionResult Help(Help model)
        {
            string userid = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var help = new Help
            {
                HelpId = Guid.NewGuid().ToString(),
                Message = model.Message,
                UserId = userid
            };

            _context.Help.Add(help);
            _context.SaveChanges();

            TempData["Success"] = "Your message has been submitted!";
            return RedirectToAction("Help");
        }


        public override void OnActionExecuting(ActionExecutingContext context)
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                ViewBag.CartCount = _context.CartsItems.Count(c => c.UserId == userId);
            }
            else
            {
                ViewBag.CartCount = 0;
            }
            base.OnActionExecuting(context);
        }

    }
}
