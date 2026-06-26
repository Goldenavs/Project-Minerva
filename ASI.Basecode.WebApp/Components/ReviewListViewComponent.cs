using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Dynamic;

namespace ASI.Basecode.WebApp.Components
{
    public class ReviewListViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int bookId, string bookTitle, dynamic reviews)
        {
            dynamic model = new ExpandoObject();
            model.bookId = bookId;
            model.bookTitle = bookTitle;
            model.reviews = reviews;
            
            return View(model);
        }
    }
}
