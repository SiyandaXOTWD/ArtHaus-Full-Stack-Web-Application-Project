using System;
using System.Web;
using ArtHaus_Website.ServiceReference1;

namespace ArtHaus_Website
{
    public partial class Logout : System.Web.UI.Page
    {
        Service1Client client = new Service1Client();

        protected void Page_Load(object sender, EventArgs e)
        {
            try
            {
                // Get user info before clearing session
                int userId = Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : 0;
                string userType = Session["Type"] != null ? Convert.ToString(Session["Type"]) : "";

                // Perform any service-related cleanup if needed
                PerformServiceCleanup(userId, userType);
            }
            catch (Exception ex)
            {
                // Log any errors but don't prevent logout
                System.Diagnostics.Debug.WriteLine("Logout cleanup error: " + ex.Message);
            }
            finally
            {
                // Always clear session regardless of service errors
                PerformSessionCleanup();

                // Clear cart session data
                ClearCartSession();

                // Redirect to home page
                Response.Redirect("index.aspx");
            }
        }

        private void PerformServiceCleanup(int userId, string userType)
        {
            if (userId > 0)
            {
                try
                {
                    // If user has a cart, you might want to preserve it or clear it
                    if (userType.ToUpper() == "CUSTOMER")
                    {
                        // Optional: Clear user's cart on logout
                        var userCart = client.getCart(userId);
                        if (userCart != null)
                        {
                            // Clear cart items from database
                            client.ClearCart(userCart.CartId);
                        }
                    }

                    // You could add logging of logout activity here
                    // client.LogUserActivity(userId, "Logout");
                }
                catch (Exception ex)
                {
                    // Log service errors but continue with logout
                    System.Diagnostics.Debug.WriteLine("Service cleanup error during logout: " + ex.Message);
                }
            }
        }

        private void PerformSessionCleanup()
        {
            // Clear all session variables
            Session.Clear();

            // Abandon the session
            Session.Abandon();

            // Clear authentication cookies
            ClearAuthenticationCookies();
        }

        private void ClearCartSession()
        {
            // Clear cart-related session data
            Session["CartList"] = null;
            Session["CartItemCount"] = null;
        }

        private void ClearAuthenticationCookies()
        {
            // Clear ASP.NET session cookie
            if (Request.Cookies["ASP.NET_SessionId"] != null)
            {
                Response.Cookies["ASP.NET_SessionId"].Value = string.Empty;
                Response.Cookies["ASP.NET_SessionId"].Expires = DateTime.Now.AddMonths(-20);
            }

            // Clear any custom authentication cookies
            if (Request.Cookies["AuthToken"] != null)
            {
                Response.Cookies["AuthToken"].Value = string.Empty;
                Response.Cookies["AuthToken"].Expires = DateTime.Now.AddMonths(-20);
            }

            // Clear forms authentication ticket if using forms auth
            System.Web.Security.FormsAuthentication.SignOut();
        }
    }
}