using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using ArtHaus_Website.ServiceReference1;

namespace ArtHaus_Website
{
    public partial class deleteProduct : System.Web.UI.Page
    {
        Service1Client client = new Service1Client();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Request.QueryString["ArtworkId"] != null)
            {
                int aId = Convert.ToInt32(Request.QueryString["ArtworkId"]);
                bool deleted = client.DeleteArt(aId);

                if (deleted)
                {
                    Response.Write("<script>alert('Product deleted successfully!');window.location='Category.aspx';</script>");
                }
                else
                {
                    Response.Write("<script>alert('Product not deleted!');window.location='Category.aspx';</script>");
                }
            }
        }


    }
}