using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace ComicBookGallery.Controllers
{
    public class ComicBooksController : Controller
    {
        public ActionResult Detail()
        {
            /*//Redirect Result = Action Content Type
            // Cloud-ready: replaced DateTime.Today with DateTimeOffset.UtcNow.
            // Convert to local time only at the presentation layer using TimeZoneInfo.ConvertTimeFromUtc.
            // Store user/tenant timezone preferences in Azure SQL Database or Cosmos DB.
            if (TimeZoneInfo.ConvertTimeFromUtc(DateTimeOffset.UtcNow.UtcDateTime, TimeZoneInfo.Utc).DayOfWeek == DayOfWeek.Wednesday) {

                return Redirect("/");
            }

            //Content Result = Action Content Type
            return Content("Hello from the Comic Book Controller!");*/

            ViewBag.SeriesTitle = "The Amazing Spider-Man";
            ViewBag.IssueNumber = 700;
            ViewBag.Description = "<p>Final issue! Witness the final hours of Doctor Octopus' life and his one, last, great act of revenge! Even if Spider-Man survives... <strong>will Peter Parker?</strong></p>";
            ViewBag.Artists = new string[]
            {
                "Script: Dan Slott",
                "Pencils: Humberto Ramos",
                "Inks: Victor Olazaba",
                "Colors: Edgar Delgado",
                "Letters: Chris Eliopoulos"
            };


            return View();
        }
    }
}
