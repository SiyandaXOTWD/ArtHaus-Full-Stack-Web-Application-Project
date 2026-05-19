using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.HtmlControls;
using System.Web.UI.WebControls;

namespace ArtHaus_Website
{
    public partial class Main : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            string type = Convert.ToString(Session["Type"]);
            if (type.ToUpper().Equals("CUSTOMER"))
            {
                this.getLoginID.Visible = false;
                this.getRegisterID.Visible = false;
                this.getProductsID.Visible = false;
                this.getArtistID.Visible = false;
                this.getArtworkID.Visible = false;
                this.profileId.Visible = true;
                this.logoutId.Visible = true;
                this.invId.Visible = true;
                this.cartId.Visible = true;

            }
            else if (type.ToUpper().Equals("ARTIST"))
            {

                this.getLoginID.Visible = false;
                this.getRegisterID.Visible = false;
                this.getProductsID.Visible = true;
                this.getArtistID.Visible = false;
                this.getArtworkID.Visible = false;
                this.profileId.Visible = false;
                this.applicatonId.Visible = false;
                this.logoutId.Visible = true;
                this.invId.Visible = true;
                this.cartId.Visible = true;
            }
            else if (type.ToUpper().Equals("MANAGER"))
            {
                this.getLoginID.Visible = false;
                this.getRegisterID.Visible = false;
                this.applicatonId.Visible = false;
                this.getProductsID.Visible = true;
                this.getArtistID.Visible = true;
                this.getArtworkID.Visible = true;
                this.pendingId.Visible = true;
                this.logoutId.Visible = true;
            }
            else
            {
                this.getLoginID.Visible = true;
                this.getRegisterID.Visible = true;
                this.getProductsID.Visible = false;
                this.getArtistID.Visible = false;
                this.getArtworkID.Visible = false;
                this.logoutId.Visible = false;
            }
        }

        public HtmlControl getLoginID
        {
            get { return LoginId; }
        }

        public HtmlControl getRegisterID
        {
            get { return RegisterId; }
        }
        public HtmlControl getProductsID
        {
            get { return AddProductsId; }
        }
        public HtmlControl getArtistID
        {
            get { return PendingArtistId; }
        }

        public HtmlControl getArtworkID
        {
            get { return PendingArtworkId; }
        }
    }
}