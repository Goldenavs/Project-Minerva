using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Dynamic;

namespace ASI.Basecode.WebApp.Components
{
    public class ReviewListViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(int bookId, string bookTitle, dynamic reviews, int totalReviewCount, dynamic userReview = null)
        {
            dynamic model = new ExpandoObject();
            model.bookId = bookId;
            model.bookTitle = bookTitle;
            model.reviews = reviews;
            model.totalReviewCount = totalReviewCount;
            model.userReview = userReview;
            
            return View(model);
        }
    }
}
