using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using LittleSteamer.Models;
using System.Net.Mail;
using System.Net;
using Microsoft.Extensions.Configuration;

namespace LittleSteamer.Controllers
{
    public class HomeController : Controller
    {
        private readonly IConfiguration _configuration;

        public HomeController(IConfiguration configuration)
        {
            this._configuration = configuration;
        }
        public IActionResult Index()
        {
            ViewBag.CurrentYear = DateTime.Now.Year;
            return View();
        }

        [HttpPost]
        public IActionResult BookTable(Book book)
        {
            string body = "Name:" +book.Name + "<br />" +"Email:"+book.Email +"<br/>" +"Phone:"+book.Phone+"<br/>" +"Date"+book.Date +"<br/>" +"Time:"+book.Time+"<br/>" +"People:" +book.People.ToString() +"<br/>" +"Message: "+book.Message;
            if (SendEmail(_configuration, body))
            {
                return Ok("OK");
            }
            return BadRequest("Something went wrong, please try again latter!");
        }
        [HttpPost]
        public IActionResult Contact(ContactModel model)
        {
            string body = "Name:" + model.Name + "<br />" + "Email:" + model.Email + "<br/>" + "Subject:" + model.Subject + "<br/>"  + "Message: " + model.Message;
           if(SendEmail(_configuration, body))
            {
                return Ok("OK");
            }
            return BadRequest("Something went wrong, please try again latter!");
        }

        private bool SendEmail(IConfiguration Config, string body)
        {
            string from = Config.GetSection("FromAddress").Value;
            string fromPassword = Config.GetSection("FromPassword").Value;
            string subject = Config.GetSection("Subject").Value;
            string to = Config.GetSection("ToAddress").Value;
            var fromAddress = new MailAddress(from, "Customer Booking table");
            var toAddress = new MailAddress(to);

            var smtp = new SmtpClient
            {
                Host = Config.GetSection("host").Value,
                Port =Convert.ToInt32(Config.GetSection("port").Value),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network,
                UseDefaultCredentials = false,
                Credentials = new NetworkCredential(fromAddress.Address, fromPassword)
            };
            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml=true
            })
            {
                try
                {
                    smtp.Send(message);
                    return true;
                }
                catch (Exception e)
                {

                    return false;
                }

            }
        }
    }
}
