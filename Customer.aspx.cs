using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace WebApplication1
{
    public partial class Customer : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string customerDetails = GetCustomerDetails("123");
            Response.Write(customerDetails);
        }

        public string GetCustomerDetails(string customerId)
        {
            if (string.IsNullOrEmpty(customerId))
            {
                return "Invalid Customer ID";
            }

            switch (customerId)
            {
                case "1":
                    return "Test Customer 1";
                case "2":
                    return "Test Customer 2";
                case "3":
                    return "Test Customer 3";
                case "4":
                    return "Test Customer 4";
                case "5":
                    return "Test Customer 5";
                default:
                    return "Test Customer";
            }
        }
    }
}